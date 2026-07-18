namespace GymManagementSystem.Biometrics.Core
{
    /// <summary>
    /// Contract for all fingerprint service implementations.
    /// Forms and other consumers ONLY reference this interface — never concrete classes.
    /// 
    /// Phase 1: WindowsHelloService implements this.
    /// Phase 2: ExternalScannerService will implement this.
    /// Swapping phases = changing one line in the consuming class.
    /// </summary>
    public interface IFingerprintService
    {
        /// <summary>
        /// Returns true if a fingerprint sensor is available and enrolled on this device.
        /// </summary>
        Task<bool> IsAvailableAsync();

        /// <summary>
        /// Prompts the user to verify their identity via fingerprint.
        /// </summary>
        /// <param name="reason">Message shown to the user in the verification dialog.</param>
        Task<FingerprintResult> VerifyAsync(string reason);
    }
}
