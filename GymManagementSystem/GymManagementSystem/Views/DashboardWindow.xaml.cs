using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Threading.Tasks;
using GymManagementSystem.Utilities;
using GymManagementSystem.Services;
using GymManagementSystem.FaceRecognition.Core;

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

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                RootBorder.CornerRadius = new CornerRadius(0);
                BtnMaximize.Content = "▣"; // restore icon
                BtnMaximize.ToolTip = "Restore";
            }
            else
            {
                RootBorder.CornerRadius = new CornerRadius(16);
                BtnMaximize.Content = "▢"; // maximize icon
                BtnMaximize.ToolTip = "Maximize";
            }
        }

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
            manageWindow.Closed += async (s, args) =>
            {
                this.Show();
                await RefreshDataAsync();
            };
            manageWindow.Show();
            this.Hide();
        }

        private void BtnExerciseLibrary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var exerciseWindow = new ManageExercisesWindow();
                exerciseWindow.Owner = this;
                exerciseWindow.Closed += async (s, args) =>
                {
                    this.Show();
                    await RefreshDataAsync();
                };
                exerciseWindow.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show($"Failed to open Exercise Library:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}", 
                                "Launch Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnAddMember_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddMemberWindow();
            addWindow.Owner = this;
            addWindow.Closed += async (s, args) =>
            {
                this.Show();
                await RefreshDataAsync();
            };
            addWindow.Show();
            this.Hide();
        }

        private async void BtnManageMembers_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageMembersWindow();
            manageWindow.Owner = this;
            manageWindow.Closed += async (s, args) =>
            {
                this.Show();
                await RefreshDataAsync();
            };
            manageWindow.Show();
            this.Hide();
        }

        private async void BtnSearchMember_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageMembersWindow();
            manageWindow.Owner = this;
            manageWindow.Closed += async (s, args) =>
            {
                this.Show();
                await RefreshDataAsync();
            };
            manageWindow.Loaded += (s, args) => manageWindow.FocusSearch();
            manageWindow.Show();
            this.Hide();
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await RefreshDataAsync();
        }

        // ═══════════════════════════════════════════════════════════════
        //  FACE RECOGNITION ENTRY CHECK (isolated — FaceRecognition/)
        //  Scans webcam, matches against all enrolled members in DB.
        //  Phase 2: swap FaceService for a deep-learning model.
        // ═══════════════════════════════════════════════════════════════

        private async void BtnFaceCheck_Click(object sender, RoutedEventArgs e)
        {
            BtnFaceCheck.IsEnabled = false;
            BtnFaceCheck.Content = "📷 Scanning...";

            try
            {
                // Load all active members with face encodings from DB
                var members = await MemberService.GetMembersWithFaceEncodingAsync();

                if (members.Count == 0)
                {
                    MessageBox.Show(
                        "No members have a face enrolled yet.\n\nEnroll a member's face via Add/Edit Member.",
                        "No Face Data", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Open live camera window to capture face for matching
                string cascadePath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "haarcascade_frontalface_default.xml");

                var captureWindow = new GymManagementSystem.FaceRecognition.OpenCV.FaceCaptureWindow(cascadePath);
                captureWindow.Owner = this;
                captureWindow.Title = "Member Entry — Face Scan";

                bool? captured = captureWindow.ShowDialog();

                if (captured != true || captureWindow.FaceEncodingBytes == null)
                {
                    // User cancelled
                    return;
                }

                // Match captured encoding against DB
                var encodings = members
                    .Where(m => m.FaceEncoding != null)
                    .Select(m => (m.MemberID, m.Name, m.FaceEncoding!));

                IFaceService faceService = new GymManagementSystem.FaceRecognition.OpenCV.FaceService();

                // Use the captured bytes directly for matching
                var result = await faceService.MatchFromBytesAsync(captureWindow.FaceEncodingBytes, encodings);

                if (result.IsMatched)
                {
                    var matched = members.FirstOrDefault(m => m.MemberID == result.MemberID);
                    string status = matched?.Status ?? "Active";

                    if (status == "Active")
                    {
                        MessageBox.Show(
                            $"✅  Welcome, {result.MemberName}!\n\nEntry granted.",
                            "Member Recognized", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            $"⚠️  {result.MemberName} recognized but membership is {status}.\n\nEntry denied.",
                            "Membership Inactive", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show(
                        $"❌  {result.Message}",
                        "Entry Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Face recognition error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                BtnFaceCheck.IsEnabled = true;
                BtnFaceCheck.Content = "📷 Member Entry Check";
            }
        }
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
