using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Threading.Tasks;
using GymManagementSystem.Utilities;
using GymManagementSystem.Services;

namespace GymManagementSystem.Views
{
    /// <summary>
    /// Code-behind for DashboardWindow.
    /// </summary>
    public partial class DashboardWindow : Window
    {
        private DispatcherTimer? _clockTimer;

        public DashboardWindow()
        {
            InitializeComponent();
            Loaded += DashboardWindow_Loaded;
            Unloaded += DashboardWindow_Unloaded;
        }

        private async void DashboardWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PopulateUserInfo();
            StartClock();
            await RefreshDataAsync();
        }

        private void DashboardWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            StopClock();
        }

        // ═══════════════════════════════════════════════════════════════
        //  REAL-TIME CLOCK
        // ═══════════════════════════════════════════════════════════════

        private void StartClock()
        {
            UpdateClockText();
            _clockTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _clockTimer.Tick += ClockTimer_Tick;
            _clockTimer.Start();
        }

        private void StopClock()
        {
            if (_clockTimer != null)
            {
                _clockTimer.Stop();
                _clockTimer.Tick -= ClockTimer_Tick;
                _clockTimer = null;
            }
        }

        private void ClockTimer_Tick(object? sender, EventArgs e)
        {
            UpdateClockText();
        }

        private void UpdateClockText()
        {
            TxtDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy  ·  hh:mm:ss tt");
        }

        // ═══════════════════════════════════════════════════════════════
        //  POPULATE USER INFO FROM SESSION
        // ═══════════════════════════════════════════════════════════════

        private void PopulateUserInfo()
        {
            var user = SessionManager.CurrentUser;

            if (user == null)
            {
                var login = new LoginWindow();
                if (Application.Current != null)
                {
                    Application.Current.MainWindow = login;
                }
                login.Show();
                Close();
                return;
            }

            string firstName = user.FullName.Split(' ')[0];
            TxtWelcomeUser.Text = user.FullName;
            TxtAvatarInit.Text = firstName.Substring(0, 1).ToUpper();
        }

        // ═══════════════════════════════════════════════════════════════
        //  DATA REFRESH & BINDING
        // ═══════════════════════════════════════════════════════════════

        private async Task RefreshDataAsync()
        {
            try
            {
                // Fetch stats concurrently/asynchronously
                var totalTask = MemberService.GetTotalMembersCountAsync();
                var activeTask = MemberService.GetActiveMembersCountAsync();
                var inactiveTask = MemberService.GetInactiveMembersCountAsync();
                var newTask = MemberService.GetNewMembersThisMonthCountAsync();
                var recentTask = MemberService.GetRecentMembersAsync(5);

                await Task.WhenAll(totalTask, activeTask, inactiveTask, newTask, recentTask);

                // Populate labels
                TxtTotalMembers.Text = totalTask.Result.ToString();
                TxtActiveMembers.Text = activeTask.Result.ToString();
                TxtInactiveMembers.Text = inactiveTask.Result.ToString();
                TxtNewMembers.Text = newTask.Result.ToString();

                // Bind to DataGrid
                DgRecentMembers.ItemsSource = recentTask.Result.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  WINDOW CHROME
        // ═══════════════════════════════════════════════════════════════

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void BtnClose_Click(object sender, RoutedEventArgs e)
            => Application.Current.Shutdown();

        // ═══════════════════════════════════════════════════════════════
        //  LOGOUT & ACTIONS
        // ═══════════════════════════════════════════════════════════════

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            // Clear session and navigate to Login
            SessionManager.Logout();

            var login = new LoginWindow();
            if (Application.Current != null)
            {
                Application.Current.MainWindow = login;
            }
            login.Show();
            Close();
        }

        private async void BtnMembers_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageMembersWindow();
            manageWindow.Owner = this;
            manageWindow.ShowDialog();
            await RefreshDataAsync();
        }

        private async void BtnAddMember_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddMemberWindow();
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                await RefreshDataAsync();
            }
        }

        private async void BtnManageMembers_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageMembersWindow();
            manageWindow.Owner = this;
            manageWindow.ShowDialog();
            await RefreshDataAsync();
        }

        private async void BtnSearchMember_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageMembersWindow();
            manageWindow.Owner = this;
            manageWindow.Loaded += (s, args) => manageWindow.FocusSearch();
            manageWindow.ShowDialog();
            await RefreshDataAsync();
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await RefreshDataAsync();
        }

        // ═══════════════════════════════════════════════════════════════
        //  FINGERPRINT USER LOGIN ATTEMPT (Biometrics — isolated)
        //  Uses: GymManagementSystem.Biometrics.WindowsHello
        //  Phase 2: swap WindowsHelloService for ExternalScannerService
        // ═══════════════════════════════════════════════════════════════

        private async void BtnFingerprintLogin_Click(object sender, RoutedEventArgs e)
        {
            BtnFingerprintLogin.IsEnabled = false;
            BtnFingerprintLogin.Content = "Scanning...";

            var service = new GymManagementSystem.Biometrics.WindowsHello.WindowsHelloService();

            bool available = await service.IsAvailableAsync();

            if (!available)
            {
                var answer = MessageBox.Show(
                    "No fingerprint sensor or enrollment found on this device.\n\n" +
                    "Would you like to open Windows Settings to enroll?",
                    "Fingerprint Unavailable",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (answer == MessageBoxResult.Yes)
                    GymManagementSystem.Biometrics.WindowsHello.WindowsHelloEnrollment.OpenEnrollmentSettings();

                BtnFingerprintLogin.IsEnabled = true;
                BtnFingerprintLogin.Content = "🔒 User Login Attempt";
                return;
            }

            var result = await service.VerifyAsync("Verify your identity to access Gym Management System");

            BtnFingerprintLogin.IsEnabled = true;
            BtnFingerprintLogin.Content = "🔒 User Login Attempt";

            if (result.IsVerified)
            {
                MessageBox.Show(
                    "Identity verified successfully.\nAccess granted.",
                    "Login Verified",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    $"Verification failed.\n{result.Message}",
                    "Login Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}
