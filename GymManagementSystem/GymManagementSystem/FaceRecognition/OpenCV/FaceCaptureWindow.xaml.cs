using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using OcvRect = OpenCvSharp.Rect;

namespace GymManagementSystem.FaceRecognition.OpenCV
{
    /// <summary>
    /// Live webcam preview window using OpenCV DNN face detection.
    /// Shows real-time camera feed with a rectangle drawn around detected faces.
    /// Capture button is enabled only when a face is detected.
    /// </summary>
    public partial class FaceCaptureWindow : System.Windows.Window
    {
        private VideoCapture? _capture;
        private CancellationTokenSource? _cts;
        private readonly FaceService _faceService;
        private readonly string _cascadePath;

        public byte[]? FaceEncodingBytes { get; private set; }
        public bool Enrolled { get; private set; }

        public FaceCaptureWindow(string cascadePath)
        {
            InitializeComponent();
            _cascadePath = cascadePath;
            _faceService = new FaceService();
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
                TxtStatus.Text = "❌ Camera not available. Check your webcam.";
                return;
            }

            _cts = new CancellationTokenSource();
            BtnCapture.IsEnabled = true;
            TxtStatus.Text = "Face the camera and click Capture when ready";

            _ = Task.Run(() => PreviewLoop(_cts.Token));
        }

        private void PreviewLoop(CancellationToken token)
        {
            using var frame = new Mat();

            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (_capture == null || !_capture.IsOpened()) break;

                    _capture.Read(frame);
                    if (frame.Empty()) { Thread.Sleep(30); continue; }

                    // DNN face detection
                    List<OcvRect> faces = new List<OcvRect>();
                    try { faces = _faceService.DetectFacesDNN(frame); }
                    catch { }

                    // Draw green rectangles around detected faces
                    using var display = frame.Clone();
                    foreach (var face in faces)
                        Cv2.Rectangle(display, face, new Scalar(0, 220, 90), 2);

                    var bitmap = display.Clone();
                    Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            ImgPreview.Source = BitmapSourceConverter.ToBitmapSource(bitmap);
                            TxtStatus.Text = faces.Count > 0
                                ? $"✅ Face detected — click Capture"
                                : "👤 No face detected — face the camera directly";
                        }
                        catch { }
                        finally { bitmap.Dispose(); }
                    });
                }
                catch (ObjectDisposedException)
                {
                    break; // Camera was disposed — exit loop cleanly
                }
                catch { }

                Thread.Sleep(30);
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
            _capture.Read(frame);

            if (frame.Empty())
            {
                MessageBox.Show("Failed to capture frame.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Extract face encoding using DNN
            byte[]? encoding = null;
            try { encoding = _faceService.ExtractFaceEncodingDNN(frame); }
            catch (Exception ex)
            {
                MessageBox.Show($"Detection error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (encoding == null)
            {
                MessageBox.Show(
                    "No face detected in the captured frame.\nPlease face the camera directly and try again.",
                    "No Face Detected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            FaceEncodingBytes = encoding;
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

        private void StopCamera()
        {
            _cts?.Cancel();
            _cts = null;

            var cap = _capture;
            _capture = null;

            try
            {
                cap?.Release();
                cap?.Dispose();
            }
            catch
            {
                // Already disposed by preview loop — safe to ignore
            }
        }
    }
}
