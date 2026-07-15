using System.Windows;
using System.Windows.Media.Animation;
using GymManagementSystem.Views;

namespace GymManagementSystem.Views
{
    /// <summary>
    /// Code-behind for the Splash Screen.
    /// Animates a progress bar over ~2.5 seconds, updating the loading
    /// status text, then navigates to the Login Window.
    /// </summary>
    public partial class SplashScreen : Window
    {
        // Total display duration in milliseconds
        private const int TotalDurationMs = 2500;
        private const int Steps           = 4;
        private const int StepDelayMs     = TotalDurationMs / Steps;   // ~625 ms each step
        private const double TrackWidth   = 320.0;

        // Messages shown during each loading step
        private static readonly string[] LoadingMessages =
        {
            "Initializing application...",
            "Connecting to database...",
            "Loading resources...",
            "Ready!"
        };

        public SplashScreen()
        {
            InitializeComponent();
            Loaded += SplashScreen_Loaded;
        }

        // ---------------------------------------------------------------
        // Window Loaded — start the animation sequence
        // ---------------------------------------------------------------
        private async void SplashScreen_Loaded(object sender, RoutedEventArgs e)
        {
            await RunProgressAnimationAsync();
        }

        // ---------------------------------------------------------------
        // Progress Animation
        // ---------------------------------------------------------------
        private async Task RunProgressAnimationAsync()
        {
            for (int step = 1; step <= Steps; step++)
            {
                // Update status text
                LoadingText.Text = LoadingMessages[step - 1];

                // Animate the progress fill to the next width target
                double targetWidth = TrackWidth * ((double)step / Steps);
                AnimateProgressBar(targetWidth, durationMs: StepDelayMs - 80);

                await Task.Delay(StepDelayMs);
            }

            // Small pause so "Ready!" is visible briefly
            await Task.Delay(250);

            // Navigate to Login Window on the UI thread
            OpenLoginWindow();
        }

        // ---------------------------------------------------------------
        // Smooth width animation for the progress fill
        // ---------------------------------------------------------------
        private void AnimateProgressBar(double targetWidth, int durationMs)
        {
            var animation = new DoubleAnimation
            {
                To             = targetWidth,
                Duration       = TimeSpan.FromMilliseconds(durationMs),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            ProgressFill.BeginAnimation(WidthProperty, animation);
        }

        // ---------------------------------------------------------------
        // Open Login Window and close Splash
        // ---------------------------------------------------------------
        private void OpenLoginWindow()
        {
            var loginWindow = new LoginWindow();
            if (Application.Current != null)
            {
                Application.Current.MainWindow = loginWindow;
            }
            loginWindow.Show();
            loginWindow.Activate();
            loginWindow.Focus();
            Close();
        }
    }
}
