namespace GymManagementSystem.Biometrics.Core
{
    /// <summary>
    /// Returned by every fingerprint service implementation.
    /// UI code only depends on this — never on implementation classes.
    /// </summary>
    public class FingerprintResult
    {
        public bool IsVerified { get; set; }
        public string Message { get; set; } = string.Empty;
        public FingerprintStatus Status { get; set; }

        // ── Static factory helpers ─────────────────────────────────────────

        public static FingerprintResult Verified(string message = "Identity verified.")
            => new() { IsVerified = true, Status = FingerprintStatus.Verified, Message = message };

        public static FingerprintResult Failed(string message = "Verification failed.")
            => new() { IsVerified = false, Status = FingerprintStatus.Failed, Message = message };

        public static FingerprintResult Unavailable(string message = "Fingerprint sensor not available.")
            => new() { IsVerified = false, Status = FingerprintStatus.Unavailable, Message = message };

        public static FingerprintResult NotEnrolled(string message = "No fingerprint enrolled on this device.")
            => new() { IsVerified = false, Status = FingerprintStatus.NotEnrolled, Message = message };

        public static FingerprintResult Cancelled(string message = "Verification cancelled by user.")
            => new() { IsVerified = false, Status = FingerprintStatus.Cancelled, Message = message };
    }

    public enum FingerprintStatus
    {
        Verified,
        Failed,
        Unavailable,
        NotEnrolled,
        Cancelled
    }
}
