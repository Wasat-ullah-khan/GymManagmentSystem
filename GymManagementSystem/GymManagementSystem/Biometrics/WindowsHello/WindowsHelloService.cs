using GymManagementSystem.Biometrics.Core;
using Windows.Security.Credentials.UI;

namespace GymManagementSystem.Biometrics.WindowsHello
{
    /// <summary>
    /// Phase 1 implementation of IFingerprintService using Windows Hello.
    /// Uses the built-in Windows biometric framework — no external SDK needed.
    /// 
    /// Limitations:
    ///   - Cannot store fingerprint templates in database.
    ///   - Only verifies the currently logged-in Windows user.
    ///   - Enrollment must be done through Windows Settings (see WindowsHelloEnrollment).
    /// 
    /// To switch to Phase 2 (external scanner), replace this class with ExternalScannerService.
    /// </summary>
    public class WindowsHelloService : IFingerprintService
    {
        public async Task<bool> IsAvailableAsync()
        {
            try
            {
                var availability = await UserConsentVerifier.CheckAvailabilityAsync();
                return availability == UserConsentVerifierAvailability.Available;
            }
            catch
            {
                return false;
            }
        }

        public async Task<FingerprintResult> VerifyAsync(string reason)
        {
            try
            {
                var availability = await UserConsentVerifier.CheckAvailabilityAsync();

                switch (availability)
                {
                    case UserConsentVerifierAvailability.Available:
                        break;

                    case UserConsentVerifierAvailability.DeviceNotPresent:
                        return FingerprintResult.Unavailable("No fingerprint sensor found on this device.");

                    case UserConsentVerifierAvailability.NotConfiguredForUser:
                        return FingerprintResult.NotEnrolled("No fingerprint enrolled. Please enroll in Windows Settings.");

                    case UserConsentVerifierAvailability.DisabledByPolicy:
                        return FingerprintResult.Unavailable("Fingerprint authentication is disabled by system policy.");

                    default:
                        return FingerprintResult.Unavailable("Fingerprint sensor is not available.");
                }

                var result = await UserConsentVerifier.RequestVerificationAsync(reason);

                return result switch
                {
                    UserConsentVerificationResult.Verified          => FingerprintResult.Verified(),
                    UserConsentVerificationResult.Canceled          => FingerprintResult.Cancelled(),
                    UserConsentVerificationResult.DeviceNotPresent  => FingerprintResult.Unavailable("Sensor not found."),
                    UserConsentVerificationResult.NotConfiguredForUser => FingerprintResult.NotEnrolled("No fingerprint enrolled."),
                    UserConsentVerificationResult.DisabledByPolicy  => FingerprintResult.Unavailable("Disabled by policy."),
                    UserConsentVerificationResult.DeviceBusy        => FingerprintResult.Unavailable("Sensor is busy. Try again."),
                    UserConsentVerificationResult.RetriesExhausted  => FingerprintResult.Failed("Too many failed attempts."),
                    _                                               => FingerprintResult.Failed()
                };
            }
            catch (Exception ex)
            {
                return FingerprintResult.Unavailable($"Unexpected error: {ex.Message}");
            }
        }
    }
}
