using System.Diagnostics;

namespace GymManagementSystem.Biometrics.WindowsHello
{
    /// <summary>
    /// Handles fingerprint enrollment for Windows Hello.
    /// Windows does not allow apps to enroll fingerprints programmatically.
    /// This class redirects the user to the correct Windows Settings page.
    /// 
    /// No interface needed — enrollment is a one-way action with no return value.
    /// </summary>
    public static class WindowsHelloEnrollment
    {
        /// <summary>
        /// Opens Windows Settings → Sign-in options so the user can enroll their fingerprint.
        /// </summary>
        public static void OpenEnrollmentSettings()
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "ms-settings:signinoptions",
                UseShellExecute = true
            });
        }

        /// <summary>
        /// Returns true if Windows Hello is set up and a fingerprint is already enrolled.
        /// Useful for showing/hiding the "Enroll" button.
        /// </summary>
        public static async Task<bool> IsFingerprintEnrolledAsync()
        {
            try
            {
                var availability = await Windows.Security.Credentials.UI.UserConsentVerifier
                    .CheckAvailabilityAsync();

                return availability == Windows.Security.Credentials.UI.UserConsentVerifierAvailability.Available;
            }
            catch
            {
                return false;
            }
        }
    }
}
