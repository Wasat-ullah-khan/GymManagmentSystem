using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GymManagementSystem.Models;
using GymManagementSystem.Services;

namespace GymManagementSystem.Views
{
    public partial class AddExerciseWindow : Window
    {
        private bool _isEditMode = false;
        private int _exerciseId = 0;
        private DateTime _createdAt = DateTime.Now;

        public AddExerciseWindow() : this(null)
        {
        }

        public AddExerciseWindow(ExerciseModel? exerciseToEdit)
        {
            InitializeComponent();

            if (exerciseToEdit != null)
            {
                _isEditMode = true;
                _exerciseId = exerciseToEdit.ExerciseID;
                _createdAt = exerciseToEdit.CreatedAt;

                // Adjust UI titles and labels
                TxtHeaderTitle.Text = "Edit Exercise Details";
                BtnSave.Content = "Update Exercise";

                // Populate Fields
                TxtExerciseName.Text = exerciseToEdit.ExerciseName;
                TxtVideoURL.Text = exerciseToEdit.VideoURL ?? "";
                TxtInstructions.Text = exerciseToEdit.Instructions;

                // Select Muscle Group
                foreach (ComboBoxItem item in CbMuscle.Items)
                {
                    if (item.Content.ToString() == exerciseToEdit.MuscleGroup)
                    {
                        CbMuscle.SelectedItem = item;
                        break;
                    }
                }

                // Select Difficulty
                foreach (ComboBoxItem item in CbDifficulty.Items)
                {
                    if (item.Content.ToString() == exerciseToEdit.Difficulty)
                    {
                        CbDifficulty.SelectedItem = item;
                        break;
                    }
                }

                // Select Equipment
                foreach (ComboBoxItem item in CbEquipment.Items)
                {
                    if (item.Content.ToString() == exerciseToEdit.Equipment)
                    {
                        CbEquipment.SelectedItem = item;
                        break;
                    }
                }

                // Select Status
                string statusString = exerciseToEdit.IsActive ? "Active" : "Inactive";
                foreach (ComboBoxItem item in CbStatus.Items)
                {
                    if (item.Content.ToString() == statusString)
                    {
                        CbStatus.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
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
                BtnMaximize.Content = "▣";
                BtnMaximize.ToolTip = "Restore";
            }
            else
            {
                RootBorder.CornerRadius = new CornerRadius(16);
                BtnMaximize.Content = "▢";
                BtnMaximize.ToolTip = "Maximize";
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            ClearErrorMessages();

            bool isValid = true;

            // Validate Name
            string name = TxtExerciseName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError(TxtExerciseNameError, "Exercise name is required.");
                isValid = false;
            }
            else if (name.Length < 3 || name.Length > 100)
            {
                ShowError(TxtExerciseNameError, "Exercise name must be between 3 and 100 characters.");
                isValid = false;
            }
            else
            {
                // Unique check
                try
                {
                    bool isUnique = await ExerciseService.IsExerciseNameUniqueAsync(name, _exerciseId);
                    if (!isUnique)
                    {
                        ShowError(TxtExerciseNameError, "Exercise name must be unique. An exercise with this name already exists.");
                        isValid = false;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Unable to check name uniqueness. Check database connection.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            // Validate Muscle Group Selection
            var muscleItem = CbMuscle.SelectedItem as ComboBoxItem;
            string muscleGroup = muscleItem != null ? muscleItem.Content.ToString() ?? "" : "";
            if (string.IsNullOrWhiteSpace(muscleGroup))
            {
                ShowError(TxtMuscleError, "Muscle group selection is required.");
                isValid = false;
            }

            // Validate Difficulty Selection
            var diffItem = CbDifficulty.SelectedItem as ComboBoxItem;
            string difficulty = diffItem != null ? diffItem.Content.ToString() ?? "" : "";
            if (string.IsNullOrWhiteSpace(difficulty))
            {
                ShowError(TxtDifficultyError, "Difficulty selection is required.");
                isValid = false;
            }

            // Validate Equipment Selection
            var equipItem = CbEquipment.SelectedItem as ComboBoxItem;
            string equipment = equipItem != null ? equipItem.Content.ToString() ?? "" : "";
            if (string.IsNullOrWhiteSpace(equipment))
            {
                ShowError(TxtEquipmentError, "Equipment selection is required.");
                isValid = false;
            }

            // Validate Instructions
            string instructions = TxtInstructions.Text.Trim();
            if (string.IsNullOrWhiteSpace(instructions))
            {
                ShowError(TxtInstructionsError, "Instructions are required.");
                isValid = false;
            }
            else if (instructions.Length < 20)
            {
                ShowError(TxtInstructionsError, "Instructions must be at least 20 characters.");
                isValid = false;
            }

            // Optional Video URL format (basic check)
            string videoUrl = TxtVideoURL.Text.Trim();
            if (!string.IsNullOrEmpty(videoUrl) && !videoUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !videoUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                ShowError(TxtVideoURLError, "Please enter a valid URL starting with http:// or https://");
                isValid = false;
            }

            if (!isValid)
            {
                return;
            }

            // Parse status selection
            var statusItem = CbStatus.SelectedItem as ComboBoxItem;
            bool isActive = statusItem != null && (statusItem.Content.ToString() == "Active");

            // Construct Model
            var exercise = new ExerciseModel
            {
                ExerciseID = _exerciseId,
                ExerciseName = name,
                MuscleGroup = muscleGroup,
                Difficulty = difficulty,
                Equipment = equipment,
                Instructions = instructions,
                VideoURL = string.IsNullOrWhiteSpace(videoUrl) ? null : videoUrl,
                IsActive = isActive,
                CreatedAt = _createdAt
            };

            // Database Persistence
            try
            {
                BtnSave.IsEnabled = false;
                bool success;
                if (_isEditMode)
                {
                    success = await ExerciseService.UpdateExerciseAsync(exercise);
                }
                else
                {
                    success = await ExerciseService.AddExerciseAsync(exercise);
                }

                if (success)
                {
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to save exercise. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    BtnSave.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                BtnSave.IsEnabled = true;
            }
        }

        private void ShowError(TextBlock textBlock, string message)
        {
            textBlock.Text = message;
            textBlock.Visibility = Visibility.Visible;
        }

        private void ClearErrorMessages()
        {
            TxtExerciseNameError.Visibility = Visibility.Collapsed;
            TxtMuscleError.Visibility = Visibility.Collapsed;
            TxtDifficultyError.Visibility = Visibility.Collapsed;
            TxtEquipmentError.Visibility = Visibility.Collapsed;
            TxtVideoURLError.Visibility = Visibility.Collapsed;
            TxtStatusError.Visibility = Visibility.Collapsed;
            TxtInstructionsError.Visibility = Visibility.Collapsed;
        }
    }
}
