using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;

namespace GymManagementSystem.FaceRecognition.OpenCV
{
    /// <summary>
    /// Live webcam preview window for face capture.
    /// Shows the actual camera feed so the user can position their face.
    /// Only enables the Capture button when a face is detected in the frame.
    /// </summary>
    public partial class FaceCaptureWindow : System.Windows.Window
    {
        private VideoCapture? _capture;
        private CascadeClassifier? _cascade;
        private CancellationTokenSource? _cts;
        private readonly string _cascadePath;

        public byte[]? FaceEncodingBytes { get; private set; }
        public bool Enrolled { get; private set; }

        public FaceCaptureWindow(string cascadePath)
        {
            InitializeComponent();
            _cascadePath = cascadePath;
            Loaded += FaceCaptureWindow_Loaded;
            Closing += FaceCaptureWindow_Closing;
        }

        private async void FaceCaptureWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await StartCameraAsync();
        }

        private void FaceCaptureWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            StopCamera();
        }

        private async Task StartCameraAsync()
        {
            TxtStatus.Text = "Opening camera...";

            bool opened = await Task.Run(() =>
            {
                _capture = new VideoCapture(0);
                return _capture.IsOpened();
            });

            if (!opened)
            {
                TxtStatus.Text = "❌ Camera not available. Check your webcam connection.";
                return;
            }

            if (!System.IO.File.Exists(_cascadePath))
            {
                TxtStatus.Text = "❌ Face detector file not found.";
                return;
            }

            _cascade = new CascadeClassifier(_cascadePath);
            _cts = new CancellationTokenSource();

            TxtStatus.Text = "✅ Camera ready — face the camera and click Capture";
            BtnCapture.IsEnabled = true;

            // Start live preview loop
            _ = Task.Run(() => PreviewLoop(_cts.Token));
        }

        private void PreviewLoop(CancellationToken token)
        {
            using var frame = new Mat();

            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (_capture == null || _capture.IsDisposed || !_capture.IsOpened()) break;

                    _capture.Read(frame);
                    if (frame.Empty()) continue;

                    // Detect faces
                    using var gray = new Mat();
                    Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
                    Cv2.EqualizeHist(gray, gray);

                    var faces = _cascade?.DetectMultiScale(gray, 1.1, 5, minSize: new OpenCvSharp.Size(60, 60)) ?? Array.Empty<OpenCvSharp.Rect>();

                    // Draw rectangle around detected faces
                    using var display = frame.Clone();
                    foreach (var face in faces)
                        Cv2.Rectangle(display, face, new Scalar(233, 69, 96), 2);

                    // Update UI on main thread
                    var bitmap = display.Clone();
                    Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            if (!token.IsCancellationRequested)
                            {
                                ImgPreview.Source = BitmapSourceConverter.ToBitmapSource(bitmap);
                                TxtStatus.Text = faces.Length > 0
                                    ? $"✅ Face detected ({faces.Length}) — click Capture"
                                    : "👤 No face detected — position your face in front of camera";
                            }
                        }
                        catch { }
                        finally { bitmap.Dispose(); }
                    });
                }
                catch
                {
                    // VideoCapture or other objects were disposed, exit loop
                    break;
                }

                Thread.Sleep(30); // ~30fps
            }
        }

        private void BtnCapture_Click(object sender, RoutedEventArgs e)
        {
            if (_capture == null || !_capture.IsOpened())
            {
                MessageBox.Show("Camera not available.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using var frame = new Mat();
            try
            {
                _capture.Read(frame);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to read from camera: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (frame.Empty())
            {
                MessageBox.Show("Failed to capture frame.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Detect face in captured frame
            using var gray = new Mat();
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            var faces = _cascade?.DetectMultiScale(gray, 1.1, 5, minSize: new OpenCvSharp.Size(60, 60)) ?? Array.Empty<OpenCvSharp.Rect>();

            if (faces.Length == 0)
            {
                MessageBox.Show("No face detected in the captured frame.\nPlease face the camera directly.",
                    "No Face Detected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Crop the largest face, resize, encode to bytes
            var largestFace = LargestRect(faces);
            using var faceRegion = new Mat(gray, largestFace);
            using var resized = new Mat();
            Cv2.Resize(faceRegion, resized, new OpenCvSharp.Size(128, 128));

            FaceEncodingBytes = resized.ToBytes(".png");
            Enrolled = true;

            StopCamera();
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            StopCamera();
            DialogResult = false;
            Close();
        }

        private readonly object _cameraLock = new object();
        private bool _isCameraStopped = false;

        private void StopCamera()
        {
            lock (_cameraLock)
            {
                if (_isCameraStopped) return;
                _isCameraStopped = true;
            }

            _cts?.Cancel();
            try
            {
                if (_capture != null)
                {
                    if (!_capture.IsDisposed)
                    {
                        _capture.Release();
                        _capture.Dispose();
                    }
                    _capture = null;
                }
            }
            catch { }

            try
            {
                if (_cascade != null)
                {
                    if (!_cascade.IsDisposed)
                    {
                        _cascade.Dispose();
                    }
                    _cascade = null;
                }
            }
            catch { }
        }

        private static OpenCvSharp.Rect LargestRect(OpenCvSharp.Rect[] rects)
        {
            OpenCvSharp.Rect largest = rects[0];
            foreach (var r in rects)
                if (r.Width * r.Height > largest.Width * largest.Height)
                    largest = r;
            return largest;
        }
    }
}
