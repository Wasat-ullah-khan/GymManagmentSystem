using GymManagementSystem.FaceRecognition.Core;
using OpenCvSharp;
using OpenCvSharp.Dnn;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagementSystem.FaceRecognition.OpenCV
{
    /// <summary>
    /// OpenCV DNN-based face recognition service.
    /// Uses a pre-trained deep neural network (ResNet SSD) for detection —
    /// significantly more accurate than Haar cascade, works at various angles and lighting.
    ///
    /// Required files (copied to output dir automatically):
    ///   opencv_face_detector.pbtxt
    ///   opencv_face_detector_uint8.pb
    ///
    /// Phase 2 upgrade: swap pixel-based matching with ArcFace ONNX embeddings
    /// by replacing ComputeSimilarity() — interface and structure stay the same.
    /// </summary>
    public class FaceService : IFaceService
    {
        // Match threshold — 0.0 to 1.0. Raise to be stricter.
        private const double MatchThreshold = 0.70;

        // DNN detection confidence threshold — ignore detections below this
        private const float DetectionConfidence = 0.7f;

        private static readonly Size FaceSize = new Size(128, 128);

        private readonly string _prototxt;
        private readonly string _caffeModel;

        public FaceService()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _prototxt   = Path.Combine(baseDir, "opencv_face_detector.pbtxt");
            _caffeModel = Path.Combine(baseDir, "opencv_face_detector_uint8.pb");
        }

        public async Task<FaceResult> EnrollFaceAsync()
        {
            // Enrollment is handled by FaceCaptureWindow — this method is a fallback
            return await Task.FromResult(FaceResult.Failed("Use FaceCaptureWindow for enrollment."));
        }

        public async Task<FaceResult> MatchFromBytesAsync(
            byte[] capturedEncoding,
            IEnumerable<(int MemberID, string MemberName, byte[] Encoding)> storedEncodings)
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

        public async Task<FaceResult> MatchFaceAsync(
            IEnumerable<(int MemberID, string MemberName, byte[] Encoding)> storedEncodings)
        {
            return await Task.FromResult(FaceResult.Failed("Use FaceCaptureWindow for capture, then MatchFromBytesAsync."));
        }

        /// <summary>
        /// Detects faces in a frame using OpenCV DNN (ResNet SSD).
        /// Returns cropped, resized, encoded bytes of the largest detected face.
        /// Returns null if no face detected or model files missing.
        /// </summary>
        public byte[]? ExtractFaceEncodingDNN(Mat frame)
        {
            if (!File.Exists(_prototxt) || !File.Exists(_caffeModel))
                throw new FileNotFoundException("DNN model files not found. Ensure opencv_face_detector.pbtxt and opencv_face_detector_uint8.pb are in the output directory.");

            using var net = CvDnn.ReadNetFromTensorflow(_caffeModel, _prototxt);
            using var gray = new Mat();

            int h = frame.Height;
            int w = frame.Width;

            // Prepare input blob — DNN expects 300x300 BGR image
            using var blob = CvDnn.BlobFromImage(frame, 1.0, new Size(300, 300),
                new Scalar(104, 117, 123), swapRB: false, crop: false);

            net.SetInput(blob);
            using var detections = net.Forward();

            // detections shape: [1, 1, N, 7]
            Rect bestFace = default;
            float bestConf = 0;
            bool faceFound = false;

            for (int i = 0; i < detections.Size(2); i++)
            {
                float confidence = detections.At<float>(0, 0, i, 2);

                if (confidence < DetectionConfidence)
                    continue;

                int x1 = (int)(detections.At<float>(0, 0, i, 3) * w);
                int y1 = (int)(detections.At<float>(0, 0, i, 4) * h);
                int x2 = (int)(detections.At<float>(0, 0, i, 5) * w);
                int y2 = (int)(detections.At<float>(0, 0, i, 6) * h);

                x1 = Math.Max(0, x1); y1 = Math.Max(0, y1);
                x2 = Math.Min(w - 1, x2); y2 = Math.Min(h - 1, y2);

                if (x2 <= x1 || y2 <= y1) continue;

                if (confidence > bestConf)
                {
                    bestConf = confidence;
                    bestFace = new Rect(x1, y1, x2 - x1, y2 - y1);
                    faceFound = true;
                }
            }

            if (!faceFound)
                return null;

            using var faceRegion = new Mat(frame, bestFace);
            using var resized = new Mat();
            Cv2.Resize(faceRegion, resized, FaceSize);

            return resized.ToBytes(".png");
        }

        /// <summary>
        /// Returns all face detections in a frame with their bounding boxes.
        /// Used by FaceCaptureWindow to draw rectangles on the live feed.
        /// </summary>
        public List<Rect> DetectFacesDNN(Mat frame)
        {
            var result = new List<Rect>();

            if (!File.Exists(_prototxt) || !File.Exists(_caffeModel))
                return result;

            using var net = CvDnn.ReadNetFromTensorflow(_caffeModel, _prototxt);

            int h = frame.Height;
            int w = frame.Width;

            using var blob = CvDnn.BlobFromImage(frame, 1.0, new Size(300, 300),
                new Scalar(104, 117, 123), swapRB: false, crop: false);

            net.SetInput(blob);
            using var detections = net.Forward();

            for (int i = 0; i < detections.Size(2); i++)
            {
                float confidence = detections.At<float>(0, 0, i, 2);
                if (confidence < DetectionConfidence) continue;

                int x1 = Math.Max(0, (int)(detections.At<float>(0, 0, i, 3) * w));
                int y1 = Math.Max(0, (int)(detections.At<float>(0, 0, i, 4) * h));
                int x2 = Math.Min(w - 1, (int)(detections.At<float>(0, 0, i, 5) * w));
                int y2 = Math.Min(h - 1, (int)(detections.At<float>(0, 0, i, 6) * h));

                if (x2 > x1 && y2 > y1)
                    result.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
            }

            return result;
        }

        // ── Similarity ─────────────────────────────────────────────────

        private double ComputeSimilarity(byte[] encoding1, byte[] encoding2)
        {
            try
            {
                using var mat1 = Mat.FromImageData(encoding1);
                using var mat2 = Mat.FromImageData(encoding2);

                if (mat1.Empty() || mat2.Empty()) return 0;

                using var result = new Mat();
                Cv2.MatchTemplate(mat1, mat2, result, TemplateMatchModes.CCoeffNormed);
                result.MinMaxLoc(out _, out double maxVal);
                return maxVal;
            }
            catch { return 0; }
        }
    }
}
