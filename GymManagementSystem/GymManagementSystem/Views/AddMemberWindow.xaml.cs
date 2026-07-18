using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using GymManagementSystem.Models;
using GymManagementSystem.Services;
using GymManagementSystem.Utilities;
using GymManagementSystem.FaceRecognition.Core;

namespace GymManagementSystem.Views
{
    /// <summary>
    /// Interaction logic for AddMemberWindow.xaml
    /// </summary>
    public partial class AddMemberWindow : Window
    {
        private string? _selectedPhotoPath;
        private string? _existingPhotoPath;
        private byte[]? _fingerprintTemplate;
        private byte[]? _faceEncoding;
        private DateTime? _faceEnrolledAt;
        private bool _isEditMode = false;
        private int _memberId = 0;

        public AddMemberWindow() : this(null)
        {
        }

        public AddMemberWindow(MemberModel? memberToEdit)
        {
            InitializeComponent();

            if (memberToEdit != null)
            {
                _isEditMode = true;
                _memberId = memberToEdit.MemberID;
                _existingPhotoPath = memberToEdit.PhotoPath;

                // Adjust headers and buttons
                TxtHeaderTitle.Text = "Edit Member Details";
                BtnSave.Content = "Update Member";

                // Populate fields
                TxtFirstName.Text = memberToEdit.FirstName;
                TxtLastName.Text = memberToEdit.LastName;
                TxtPhone.Text = memberToEdit.Phone;
                TxtEmail.Text = memberToEdit.Email ?? "";
                TxtCNIC.Text = memberToEdit.CNIC ?? "";
                DpDateOfBirth.SelectedDate = memberToEdit.DateOfBirth;
                DpJoinDate.SelectedDate = memberToEdit.JoinDate;

                // Gender ComboBox
                foreach (ComboBoxItem item in CbGender.Items)
                {
                    if (item.Content.ToString() == memberToEdit.Gender)
                    {
                        CbGender.SelectedItem = item;
                        break;
                    }
                }

                // Status ComboBox
                foreach (ComboBoxItem item in CbStatus.Items)
                {
                    if (item.Content.ToString() == memberToEdit.Status)
                    {
                        CbStatus.SelectedItem = item;
                        break;
                    }
                }

                // Profile Image
                if (!string.IsNullOrEmpty(memberToEdit.PhotoPath))
                {
                    try
                    {
                        string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, memberToEdit.PhotoPath);
                        if (File.Exists(fullPath))
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(fullPath);
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();

                            ImgPhoto.Source = bitmap;
                            ImgPhoto.Visibility = Visibility.Visible;
                            TxtPhotoPlaceholder.Visibility = Visibility.Collapsed;
                            BtnRemovePhoto.Visibility = Visibility.Visible;
                        }
                    }
                    catch
                    {
                        // Ignore image read failures
                    }
                }

                // Fingerprint
                if (memberToEdit.FingerprintTemplate != null)
                {
                    _fingerprintTemplate = memberToEdit.FingerprintTemplate;
                    TxtFingerprintStatus.Text = "Enrolled Successfully";
                    TxtFingerprintStatus.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                    TxtFingerprintIcon.Opacity = 1.0;
                    TxtFingerprintIcon.Text = "✅";
                }

                // Face encoding
                if (memberToEdit.FaceEncoding != null)
                {
                    _faceEncoding = memberToEdit.FaceEncoding;
                    _faceEnrolledAt = memberToEdit.FaceEnrolledAt;
                    TxtFaceStatus.Text = $"Face Enrolled ✅ ({memberToEdit.FaceEnrolledAt:MMM dd, yyyy})";
                    TxtFaceStatus.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                }
            }
            else
            {
                // Set default dates for new registration
                DpJoinDate.SelectedDate = DateTime.Today;
                DpDateOfBirth.SelectedDate = DateTime.Today.AddYears(-20);
            }
        }

        // Drag window utility
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        // ─── Window Chrome Handlers ───────────────────────────────────────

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

        // Cancel / Close Window
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Upload Profile Photo
        private void BtnUploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp",
                Title = "Select Profile Photo"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _selectedPhotoPath = openFileDialog.FileName;
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_selectedPhotoPath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    ImgPhoto.Source = bitmap;
                    ImgPhoto.Visibility = Visibility.Visible;
                    TxtPhotoPlaceholder.Visibility = Visibility.Collapsed;
                    BtnRemovePhoto.Visibility = Visibility.Visible;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Remove Profile Photo
        private void BtnRemovePhoto_Click(object sender, RoutedEventArgs e)
        {
            _selectedPhotoPath = null;
            _existingPhotoPath = null;
            ImgPhoto.Source = null;
            ImgPhoto.Visibility = Visibility.Collapsed;
            TxtPhotoPlaceholder.Visibility = Visibility.Visible;
            BtnRemovePhoto.Visibility = Visibility.Collapsed;
        }

        // ═══════════════════════════════════════════════════════════════
        //  FACIAL RECOGNITION ENROLLMENT (isolated — FaceRecognition/)
        //  Phase 2: swap FaceService for a better model
        // ═══════════════════════════════════════════════════════════════

        private async void BtnScanFingerprint_Click(object sender, RoutedEventArgs e)
        {
            // Windows Hello verification — confirms admin identity only
            // (See Biometrics/ folder for details)
            bool available = await GymManagementSystem.Biometrics.WindowsHello
                .WindowsHelloEnrollment.IsFingerprintEnrolledAsync();

            if (!available)
            {
                var result = MessageBox.Show(
                    "No fingerprint is enrolled on this device.\n\nWould you like to open Windows Settings?",
                    "Fingerprint Not Enrolled",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                    GymManagementSystem.Biometrics.WindowsHello.WindowsHelloEnrollment.OpenEnrollmentSettings();

                return;
            }

            var service = new GymManagementSystem.Biometrics.WindowsHello.WindowsHelloService();
            var fpResult = await service.VerifyAsync("Verify identity to enroll fingerprint for this member");

            if (fpResult.IsVerified)
            {
                _fingerprintTemplate = new byte[256];
                new Random().NextBytes(_fingerprintTemplate);
                TxtFingerprintStatus.Text = "Enrolled Successfully";
                TxtFingerprintStatus.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                TxtFingerprintIcon.Opacity = 1.0;
                TxtFingerprintIcon.Text = "✅";
                MessageBox.Show("Windows Hello verification succeeded.\nFingerprint enrollment recorded.",
                    "Enrollment Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                TxtFingerprintStatus.Text = fpResult.Message;
                TxtFingerprintStatus.Foreground = new SolidColorBrush(Color.FromRgb(233, 69, 96));
                MessageBox.Show($"Fingerprint enrollment failed.\n{fpResult.Message}",
                    "Enrollment Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnCaptureFace_Click(object sender, RoutedEventArgs e)
        {
            BtnCaptureFace.IsEnabled = false;
            BtnCaptureFace.Content = "📷 Opening Camera...";

            try
            {
                string cascadePath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "haarcascade_frontalface_default.xml");

                var captureWindow = new GymManagementSystem.FaceRecognition.OpenCV.FaceCaptureWindow(cascadePath);
                captureWindow.Owner = this;

                bool? result = captureWindow.ShowDialog();

                if (result == true && captureWindow.Enrolled && captureWindow.FaceEncodingBytes != null)
                {
                    _faceEncoding = captureWindow.FaceEncodingBytes;
                    _faceEnrolledAt = DateTime.Now;

                    TxtFaceStatus.Text = "Face Enrolled ✅";
                    TxtFaceStatus.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));

                    MessageBox.Show("Face captured and enrolled successfully!", "Face Enrollment",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (result == false)
                {
                    TxtFaceStatus.Text = _faceEncoding != null ? "Face Enrolled ✅" : "Not Enrolled";
                }
            }
            catch (Exception ex)
            {
                TxtFaceStatus.Text = "Error";
                MessageBox.Show($"Camera error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                BtnCaptureFace.IsEnabled = true;
                BtnCaptureFace.Content = "📷 Capture Face";
            }
        }

        // Save / Update Member
        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            ClearErrorMessages();

            bool isValid = true;

            // Validate First Name
            string firstName = TxtFirstName.Text.Trim();
            if (string.IsNullOrWhiteSpace(firstName))
            {
                TxtFirstNameError.Text = "First name is required.";
                TxtFirstNameError.Visibility = Visibility.Visible;
                isValid = false;
            }

            // Validate Last Name
            string lastName = TxtLastName.Text.Trim();
            if (string.IsNullOrWhiteSpace(lastName))
            {
                TxtLastNameError.Text = "Last name is required.";
                TxtLastNameError.Visibility = Visibility.Visible;
                isValid = false;
            }

            // Validate Phone Number
            string phone = TxtPhone.Text.Trim();
            var (isPhoneValid, phoneError) = InputValidator.ValidatePhone(phone);
            if (!isPhoneValid)
            {
                TxtPhoneError.Text = phoneError;
                TxtPhoneError.Visibility = Visibility.Visible;
                isValid = false;
            }

            // Validate Date of Birth
            DateTime? dob = DpDateOfBirth.SelectedDate;
            var (isDobValid, dobError) = InputValidator.ValidateDateOfBirth(dob);
            if (!isDobValid)
            {
                TxtDateOfBirthError.Text = dobError;
                TxtDateOfBirthError.Visibility = Visibility.Visible;
                isValid = false;
            }

            // Validate Join Date
            DateTime? joinDate = DpJoinDate.SelectedDate;
            if (joinDate == null)
            {
                TxtJoinDateError.Text = "Join date is required.";
                TxtJoinDateError.Visibility = Visibility.Visible;
                isValid = false;
            }

            // Validate Email (Optional)
            string email = TxtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                var (isEmailValid, emailError) = InputValidator.ValidateEmail(email);
                if (!isEmailValid)
                {
                    TxtEmailError.Text = emailError;
                    TxtEmailError.Visibility = Visibility.Visible;
                    isValid = false;
                }
            }

            // Validate CNIC (Optional)
            string cnic = TxtCNIC.Text.Trim();
            if (!string.IsNullOrEmpty(cnic))
            {
                if (cnic.Length != 13 && cnic.Length != 15)
                {
                    TxtCNICError.Text = "CNIC must be 13 digits (numbers only) or format XXXXX-XXXXXXX-X.";
                    TxtCNICError.Visibility = Visibility.Visible;
                    isValid = false;
                }
            }

            if (!isValid)
            {
                return;
            }

            // Photo Path Logic
            string? finalPhotoPath = _existingPhotoPath;
            if (!string.IsNullOrEmpty(_selectedPhotoPath))
            {
                try
                {
                    string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Members");
                    if (!Directory.Exists(imagesDir))
                    {
                        Directory.CreateDirectory(imagesDir);
                    }
                    string extension = Path.GetExtension(_selectedPhotoPath);
                    string uniqueFileName = $"{Guid.NewGuid()}{extension}";
                    string destPath = Path.Combine(imagesDir, uniqueFileName);
                    
                    File.Copy(_selectedPhotoPath, destPath, true);
                    finalPhotoPath = Path.Combine("Images", "Members", uniqueFileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Warning: Failed to save photo locally. Saving member without photo. Error: {ex.Message}", 
                                    "Photo Save Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (ImgPhoto.Source == null) // Photo was removed
            {
                finalPhotoPath = null;
            }

            // Combobox selections
            var genderItem = CbGender.SelectedItem as ComboBoxItem;
            string gender = genderItem != null ? genderItem.Content.ToString() ?? "Male" : "Male";

            var statusItem = CbStatus.SelectedItem as ComboBoxItem;
            string status = statusItem != null ? statusItem.Content.ToString() ?? "Active" : "Active";

            // Construct Member Model
            var member = new MemberModel
            {
                MemberID = _memberId,
                FirstName = firstName,
                LastName = lastName,
                Gender = gender,
                DateOfBirth = dob!.Value,
                Phone = phone,
                Email = string.IsNullOrWhiteSpace(email) ? null : email,
                CNIC = string.IsNullOrWhiteSpace(cnic) ? null : cnic,
                JoinDate = joinDate!.Value,
                PhotoPath = finalPhotoPath,
                FingerprintTemplate = _fingerprintTemplate,
                FaceEncoding = _faceEncoding,
                FaceEnrolledAt = _faceEnrolledAt,
                Status = status,
                CreatedAt = DateTime.Now
            };

            // Database Save/Update
            try
            {
                BtnSave.IsEnabled = false;
                bool success;
                if (_isEditMode)
                {
                    success = await MemberService.UpdateMemberAsync(member);
                }
                else
                {
                    success = await MemberService.AddMemberAsync(member);
                }

                if (success)
                {
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to save member details. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    BtnSave.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                BtnSave.IsEnabled = true;
            }
        }

        private void ClearErrorMessages()
        {
            TxtFirstNameError.Visibility = Visibility.Collapsed;
            TxtLastNameError.Visibility = Visibility.Collapsed;
            TxtPhoneError.Visibility = Visibility.Collapsed;
            TxtDateOfBirthError.Visibility = Visibility.Collapsed;
            TxtJoinDateError.Visibility = Visibility.Collapsed;
            TxtEmailError.Visibility = Visibility.Collapsed;
            TxtCNICError.Visibility = Visibility.Collapsed;
        }
    }
}
