using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GymManagementSystem.Services;

namespace GymManagementSystem.Views
{
    public partial class ManageExercisesWindow : Window
    {
        private bool _isInitialized = false;

        public ManageExercisesWindow()
        {
            InitializeComponent();
            _isInitialized = true;
            _ = LoadExercisesAsync();
        }

        private async Task LoadExercisesAsync()
        {
            if (!_isInitialized) return;

            try
            {
                string search = TxtSearch.Text.Trim();
                
                var muscleItem = CbMuscleFilter.SelectedItem as ComboBoxItem;
                string muscleGroup = muscleItem != null ? muscleItem.Content.ToString() ?? "All" : "All";
                
                var difficultyItem = CbDifficultyFilter.SelectedItem as ComboBoxItem;
                string difficulty = difficultyItem != null ? difficultyItem.Content.ToString() ?? "All" : "All";
                
                var equipmentItem = CbEquipmentFilter.SelectedItem as ComboBoxItem;
                string equipment = equipmentItem != null ? equipmentItem.Content.ToString() ?? "All" : "All";

                DataTable dt = await ExerciseService.SearchExercisesAsync(search, muscleGroup, difficulty, equipment);

                DgExercises.ItemsSource = dt.DefaultView;

                if (dt.Rows.Count == 0)
                {
                    PanelEmptyState.Visibility = Visibility.Visible;
                    DgExercises.Visibility = Visibility.Collapsed;
                }
                else
                {
                    PanelEmptyState.Visibility = Visibility.Collapsed;
                    DgExercises.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading exercise library: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void FilterChanged(object sender, RoutedEventArgs e) => await LoadExercisesAsync();
        private async void FilterChanged(object sender, SelectionChangedEventArgs e) => await LoadExercisesAsync();
        private async void FilterChanged(object sender, TextChangedEventArgs e) => await LoadExercisesAsync();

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

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnAddExercise_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddExerciseWindow();
            addWindow.Owner = this;
            addWindow.Closed += async (s, args) =>
            {
                this.Show();
                await LoadExercisesAsync();
            };
            addWindow.Show();
            this.Hide();
        }

        private async void BtnEditExercise_Click(object sender, RoutedEventArgs e)
        {
            await EditSelectedExerciseAsync();
        }

        private async void DgExercises_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            await EditSelectedExerciseAsync();
        }

        private async Task EditSelectedExerciseAsync()
        {
            var selectedRow = DgExercises.SelectedItem as DataRowView;
            if (selectedRow == null)
            {
                MessageBox.Show("Please select an exercise from the grid to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int exerciseId = Convert.ToInt32(selectedRow["ExerciseID"]);

            try
            {
                var exercise = await ExerciseService.GetExerciseByIdAsync(exerciseId);
                if (exercise == null)
                {
                    MessageBox.Show("Error loading exercise details.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var editWindow = new AddExerciseWindow(exercise);
                editWindow.Owner = this;
                editWindow.Closed += async (s, args) =>
                {
                    this.Show();
                    await LoadExercisesAsync();
                };
                editWindow.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open edit window: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnDeleteExercise_Click(object sender, RoutedEventArgs e)
        {
            var selectedRow = DgExercises.SelectedItem as DataRowView;
            if (selectedRow == null)
            {
                MessageBox.Show("Please select an exercise from the grid to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int exerciseId = Convert.ToInt32(selectedRow["ExerciseID"]);
            string name = selectedRow["ExerciseName"].ToString() ?? "Selected Exercise";

            var result = MessageBox.Show($"Are you sure you want to permanently delete exercise '{name}'?\nThis action cannot be undone.", 
                                         "Confirm Deletion", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = await ExerciseService.DeleteExerciseAsync(exerciseId);
                    if (success)
                    {
                        MessageBox.Show("Exercise deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadExercisesAsync();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete exercise.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Database error during deletion: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
