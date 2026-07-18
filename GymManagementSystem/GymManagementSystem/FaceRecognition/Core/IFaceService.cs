namespace GymManagementSystem.FaceRecognition.Core
{
    /// <summary>
    /// Contract for all face recognition implementations.
    /// UI code only references this interface — never concrete classes.
    /// </summary>
    public interface IFaceService
    {
        /// <summary>
        /// Captures a face from the webcam and returns encoding bytes for storage.
        /// </summary>
        Task<FaceResult> EnrollFaceAsync();

        /// <summary>
        /// Compares already-captured encoding bytes against stored encodings.
        /// Used when FaceCaptureWindow handles the capture separately.
        /// </summary>
        Task<FaceResult> MatchFromBytesAsync(byte[] capturedEncoding, IEnumerable<(int MemberID, string MemberName, byte[] Encoding)> storedEncodings);

        /// <summary>
        /// Captures a face from the webcam and compares against stored encodings.
        /// </summary>
        Task<FaceResult> MatchFaceAsync(IEnumerable<(int MemberID, string MemberName, byte[] Encoding)> storedEncodings);
    }
}
