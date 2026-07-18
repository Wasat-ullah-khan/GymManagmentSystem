using System.Windows;
using System.Windows.Input;
using GymManagementSystem.Services;
using GymManagementSystem.Utilities;
using GymManagementSystem.Models;

namespace GymManagementSystem.Views
{
    /// <summary>
    /// Code-behind for LoginWindow.
    /// Handles:
    ///   – Input validation (email + password)
    ///   – Show / Hide password toggle
    ///   – Async login via <see cref="AuthService"/>
    ///   – Navigation to Dashboard (Admin or Member)
    ///   – Navigation to SignUp and ForgotPassword
    ///   – Window dragging and chrome buttons
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // ═══════════════════════════════════════════════════════════════
        //  WINDOW CHROME  (drag, minimize, close)
        // ═══════════════════════════════════════════════════════════════

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                MainBorder.CornerRadius = new CornerRadius(0);
                BtnMaximize.Content = "▣"; // restore icon
                BtnMaximize.ToolTip = "Restore";
            }
            else
            {
                MainBorder.CornerRadius = new CornerRadius(18);
                BtnMaximize.Content = "▢"; // maximize icon
                BtnMaximize.ToolTip = "Maximize";
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
            => Application.Current.Shutdown();

        private void BtnExit_Click(object sender, RoutedEventArgs e)
            => Application.Current.Shutdown();

        // ═══════════════════════════════════════════════════════════════
        //  SHOW / HIDE PASSWORD
        // ═══════════════════════════════════════════════════════════════

        private void ChkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            // Copy masked text to visible TextBox, swap visibility
            TxtPasswordVisible.Text = PbPassword.Password;
            TxtPasswordVisible.Visibility = Visibility.Visible;
            PbPassword.Visibility         = Visibility.Collapsed;
            TxtPasswordVisible.Focus();
            TxtPasswordVisible.CaretIndex = TxtPasswordVisible.Text.Length;
        }

        private void ChkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            // Copy plain text back to PasswordBox, swap visibility
            PbPassword.Password   = TxtPasswordVisible.Text;
            PbPassword.Visibility = Visibility.Visible;
            TxtPasswordVisible.Visibility = Visibility.Collapsed;
            PbPassword.Focus();
        }

        // ═══════════════════════════════════════════════════════════════
        //  ENTER KEY → trigger login
        // ═══════════════════════════════════════════════════════════════

        private async void InputField_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
                await PerformLoginAsync();
        }

        // ═══════════════════════════════════════════════════════════════
        //  LOGIN BUTTON
        // ═══════════════════════════════════════════════════════════════

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
            => await PerformLoginAsync();

        private async Task PerformLoginAsync()
        {
            // Clear previous errors
            ClearErrors();

            string username = TxtUsername.Text.Trim();
            string password = ChkShowPassword.IsChecked == true
                                  ? TxtPasswordVisible.Text
                                  : PbPassword.Password;

            // ── 1. Client-side validation ─────────────────────────────
            bool isValid = true;

            var usernameResult = InputValidator.ValidateUsername(username);
            if (!usernameResult.IsValid)
            {
                ShowFieldError(TxtUsernameError, usernameResult.ErrorMessage);
                isValid = false;
            }

            var passwordResult = InputValidator.ValidateLoginPassword(password);
            if (!passwordResult.IsValid)
            {
                ShowFieldError(TxtPasswordError, passwordResult.ErrorMessage);
                isValid = false;
            }

            if (!isValid) return;

            // ── 2. Async login ────────────────────────────────────────
            SetBusy(true);

            var (user, error) = await AuthService.LoginAsync(username, password);

            SetBusy(false);

            // ── 3. Handle result ──────────────────────────────────────
            if (user == null)
            {
                ShowGeneralError(error);
                return;
            }

            // ── 4. Store session ──────────────────────────────────────
            SessionManager.Login(user);

            // ── 5. Navigate to Dashboard ──────────────────────────────
            var dashboard = new DashboardWindow();
            if (Application.Current != null)
            {
                Application.Current.MainWindow = dashboard;
            }
            dashboard.Show();
            Close();
        }

        // ═══════════════════════════════════════════════════════════════
        //  FORGOT PASSWORD
        // ═══════════════════════════════════════════════════════════════

        private void BtnForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "To reset your password, please contact the system administrator.\n\n" +
                "Email: admin@gympro.com\nPhone: 0300-1234567",
                "Forgot Password",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void BtnFillCredentials_Click(object sender, RoutedEventArgs e)
        {
            TxtUsername.Text = "admin";
            PbPassword.Password = "Admin123";
            TxtPasswordVisible.Text = "Admin123";
            ClearErrors();
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Shows a field-level inline error message.</summary>
        private void ShowFieldError(System.Windows.Controls.TextBlock errorBlock, string message)
        {
            errorBlock.Text       = message;
            errorBlock.Visibility = Visibility.Visible;
        }

        /// <summary>Shows the red error banner beneath the form fields.</summary>
        private void ShowGeneralError(string message)
        {
            TxtGeneralError.Text  = message;
            BorderError.Visibility = Visibility.Visible;
        }

        /// <summary>Clears all visible error messages.</summary>
        private void ClearErrors()
        {
            TxtUsernameError.Visibility = Visibility.Collapsed;
            TxtPasswordError.Visibility = Visibility.Collapsed;
            BorderError.Visibility      = Visibility.Collapsed;
        }

        /// <summary>Disables the login button while the async call is in flight.</summary>
        private void SetBusy(bool isBusy)
        {
            BtnLogin.IsEnabled = !isBusy;
            BtnLogin.Content   = isBusy ? "Signing in..." : "SIGN IN";
        }
    }
}
