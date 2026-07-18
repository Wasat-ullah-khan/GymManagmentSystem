using GymManagementSystem.Biometrics.Core;

namespace GymManagementSystem.Biometrics.ExternalScanner
{
    /// <summary>
    /// Phase 2 stub — external fingerprint scanner (ZKTeco, DigitalPersona, SecuGen, etc.)
    /// 
    /// When ready to implement:
    ///   1. Install the scanner's SDK/NuGet package.
    ///   2. Implement IsAvailableAsync() and VerifyAsync() below.
    ///   3. Replace WindowsHelloService with this class in consuming code.
    ///   4. Everything else in the project stays the same.
    /// 
    /// Key difference from Phase 1:
    ///   - You will be able to capture and store FingerprintTemplate in SQL Server.
    ///   - Matching will be against your own database, not Windows Hello.
    /// </summary>
    public class ExternalScannerService : IFingerprintService
    {
        public Task<bool> IsAvailableAsync()
        {
            // TODO: Check if external scanner device is connected
            throw new NotImplementedException("Phase 2: External scanner not yet implemented.");
        }

        public Task<FingerprintResult> VerifyAsync(string reason)
        {
            // TODO: Capture fingerprint from scanner and match against DB template
            throw new NotImplementedException("Phase 2: External scanner not yet implemented.");
        }
    }
}
