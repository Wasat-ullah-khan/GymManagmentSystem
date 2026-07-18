namespace GymManagementSystem.FaceRecognition.Core
{
    /// <summary>
    /// Returned by every face recognition operation.
    /// UI code only depends on this — never on implementation classes.
    /// </summary>
    public class FaceResult
    {
        public bool IsMatched { get; set; }
        public string Message { get; set; } = string.Empty;
        public FaceStatus Status { get; set; }

        /// <summary>Matched member ID, 0 if no match.</summary>
        public int MemberID { get; set; }

        /// <summary>Matched member full name, empty if no match.</summary>
        public string MemberName { get; set; } = string.Empty;

        /// <summary>Raw encoding bytes captured — stored in DB on enroll.</summary>
        public byte[]? EncodingBytes { get; set; }

        // ── Factory helpers ────────────────────────────────────────────

        public static FaceResult Matched(int memberID, string memberName)
            => new() { IsMatched = true, Status = FaceStatus.Matched, MemberID = memberID, MemberName = memberName, Message = $"Welcome, {memberName}!" };

        public static FaceResult NoMatch()
            => new() { IsMatched = false, Status = FaceStatus.NoMatch, Message = "Face not recognized. Member not found." };

        public static FaceResult Enrolled(byte[] encodingBytes)
            => new() { IsMatched = true, Status = FaceStatus.Enrolled, EncodingBytes = encodingBytes, Message = "Face enrolled successfully." };

        public static FaceResult NoFaceDetected()
            => new() { IsMatched = false, Status = FaceStatus.NoFaceDetected, Message = "No face detected. Please face the camera." };

        public static FaceResult CameraUnavailable()
            => new() { IsMatched = false, Status = FaceStatus.CameraUnavailable, Message = "Camera not available or access denied." };

        public static FaceResult Failed(string message)
            => new() { IsMatched = false, Status = FaceStatus.Failed, Message = message };
    }

    public enum FaceStatus
    {
        Matched,
        NoMatch,
        Enrolled,
        NoFaceDetected,
        CameraUnavailable,
        Failed
    }
}
