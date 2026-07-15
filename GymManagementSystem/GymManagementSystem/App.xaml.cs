using System.Windows;
using GymManagementSystem.Views;

namespace GymManagementSystem
{
    /// <summary>
    /// Application entry point.
    /// Overrides OnStartup to launch the Splash Screen first,
    /// then the Login window — keeping MainWindow out of the flow.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Prevent app shutdown when splash screen or temporary windows are closed
            Current.ShutdownMode = ShutdownMode.OnLastWindowClose;

            // Show Splash Screen — it will open LoginWindow on completion.
            var splash = new GymManagementSystem.Views.SplashScreen();
            splash.Show();
        }
    }
}
