using GymManagementSystem.FaceRecognition.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace GymManagementSystem.FaceRecognition.OpenCV
{
    /// <summary>
    /// OpenCV-based face recognition service.
    /// 
    /// Enrollment:  webcam → detect face → extract pixels as encoding bytes → save to DB
    /// Matching:    webcam → detect face → compare pixel similarity against all stored encodings
    /// 
    /// Phase 2 upgrade path:
    ///   Replace pixel-based comparison with deep learning embeddings (e.g. dlib face_recognition)
    ///   by swapping this class while keeping the same IFaceService interface.
    /// 
    /// Required NuGet packages:
    ///   OpenCvSharp4
    ///   OpenCvSharp4.runtime.win
    ///   OpenCvSharp4.Extensions
    /// 
    /// Required file (copy to output dir):
    ///   haarcascade_frontalface_default.xml  (included in OpenCvSharp4 package)
    /// </summary>
    public class FaceService : IFaceService
    {
        // Similarity threshold — lower = stricter matching (0.0 to 1.0)
        private const double MatchThreshold = 0.75;

        // Size to normalize face images for comparison
        private static readonly Size FaceSize = new Size(128, 128);

        private readonly string _cascadePath;

        public FaceService()
        {
            // Look for cascade file next to the executable
            _cascadePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");
        }

        /// <summary>
        /// Opens webcam, captures a frame, detects face, returns encoding bytes.
        /// </summary>
        public async Task<FaceResult> EnrollFaceAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    byte[]? encodingBytes = CaptureAndEncodeFromWebcam();

                    if (encodingBytes == null)
                        return FaceResult.NoFaceDetected();

                    return FaceResult.Enrolled(encodingBytes);
                }
                catch (Exception ex)
                {
                    return FaceResult.Failed($"Enrollment error: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// Matches already-captured encoding bytes against stored encodings.
        /// </summary>
        public async Task<FaceResult> MatchFromBytesAsync(byte[] capturedEncoding, IEnumerable<(int MemberID, string MemberName, byte[] Encoding)> storedEncodings)
        {
            return await Task.Run(() =>
            {
                try
                {
                    double bestScore = 0;
                    int bestMemberID = 0;
                    string bestMemberName = string.Empty;

                    foreach (var (memberID, memberName, storedEncoding) in storedEncodings)
                    {
                        double score = ComputeSimilarity(capturedEncoding, storedEncoding);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestMemberID = memberID;
                            bestMemberName = memberName;
                        }
                    }

                    return bestScore >= MatchThreshold
                        ? FaceResult.Matched(bestMemberID, bestMemberName)
                        : FaceResult.NoMatch();
                }
                catch (Exception ex)
                {
                    return FaceResult.Failed($"Matching error: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// Opens webcam, captures face, compares against stored encodings.
        /// </summary>
        public async Task<FaceResult> MatchFaceAsync(IEnumerable<(int MemberID, string MemberName, byte[] Encoding)> storedEncodings)
        {
            return await Task.Run(() =>
            {
                try
                {
                    byte[]? capturedEncoding = CaptureAndEncodeFromWebcam();

                    if (capturedEncoding == null)
                        return FaceResult.NoFaceDetected();

                    // Compare against all stored encodings
                    double bestScore = 0;
                    int bestMemberID = 0;
                    string bestMemberName = string.Empty;

                    foreach (var (memberID, memberName, storedEncoding) in storedEncodings)
                    {
                        double score = ComputeSimilarity(capturedEncoding, storedEncoding);

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestMemberID = memberID;
                            bestMemberName = memberName;
                        }
                    }

                    if (bestScore >= MatchThreshold)
                        return FaceResult.Matched(bestMemberID, bestMemberName);

                    return FaceResult.NoMatch();
                }
                catch (Exception ex)
                {
                    return FaceResult.Failed($"Matching error: {ex.Message}");
                }
            });
        }

        // ── Private Helpers ────────────────────────────────────────────

        /// <summary>
        /// Opens webcam, captures one frame, detects face region,
        /// resizes to standard size, returns as byte array.
        /// Returns null if no face detected or camera unavailable.
        /// </summary>
        private byte[]? CaptureAndEncodeFromWebcam()
        {
            using var capture = new VideoCapture(0);

            if (!capture.IsOpened())
                return null;

            // Allow camera to warm up
            for (int i = 0; i < 10; i++)
                capture.Grab();

            using var frame = new Mat();
            capture.Read(frame);

            if (frame.Empty())
                return null;

            return ExtractFaceEncoding(frame);
        }

        /// <summary>
        /// Detects the largest face in a frame, crops it, resizes it,
        /// and returns the raw pixel bytes as encoding.
        /// </summary>
        private byte[]? ExtractFaceEncoding(Mat frame)
        {
            if (!File.Exists(_cascadePath))
                throw new FileNotFoundException($"Haar cascade file not found at: {_cascadePath}");

            using var cascade = new CascadeClassifier(_cascadePath);
            using var gray = new Mat();

            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            var faces = cascade.DetectMultiScale(
                gray,
                scaleFactor: 1.1,
                minNeighbors: 5,
                minSize: new Size(60, 60));

            if (faces.Length == 0)
                return null;

            // Use the largest detected face
            var face = LargestRect(faces);

            // Crop and resize to standard encoding size
            using var faceRegion = new Mat(gray, face);
            using var resized = new Mat();
            Cv2.Resize(faceRegion, resized, FaceSize);

            // Return raw pixel bytes
            return resized.ToBytes(".png");
        }

        /// <summary>
        /// Computes similarity between two face encodings (0.0 = different, 1.0 = identical).
        /// Uses normalized cross-correlation on pixel data.
        /// </summary>
        private double ComputeSimilarity(byte[] encoding1, byte[] encoding2)
        {
            try
            {
                using var mat1 = Mat.FromImageData(encoding1);
                using var mat2 = Mat.FromImageData(encoding2);

                if (mat1.Empty() || mat2.Empty())
                    return 0;

                using var result = new Mat();
                Cv2.MatchTemplate(mat1, mat2, result, TemplateMatchModes.CCoeffNormed);
                result.MinMaxLoc(out _, out double maxVal);

                return maxVal;
            }
            catch
            {
                return 0;
            }
        }

        private static Rect LargestRect(Rect[] rects)
        {
            Rect largest = rects[0];
            foreach (var r in rects)
                if (r.Width * r.Height > largest.Width * largest.Height)
                    largest = r;
            return largest;
        }
    }
}
