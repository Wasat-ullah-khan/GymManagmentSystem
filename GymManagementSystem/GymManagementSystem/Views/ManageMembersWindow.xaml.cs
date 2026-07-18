using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GymManagementSystem.Services;

namespace GymManagementSystem.Views
{
    /// <summary>
    /// Interaction logic for ManageMembersWindow.xaml
    /// </summary>
    public partial class ManageMembersWindow : Window
    {
        private bool _isInitialized = false;

        public ManageMembersWindow()
        {
            InitializeComponent();
            _isInitialized = true;
            
            // Initial load of members
            _ = LoadMembersAsync();
        }

        // Focus search box externally (e.g. from Dashboard Search quick action)
        public void FocusSearch()
        {
            TxtSearch.Focus();
        }

        // Fetch and load members based on filters
        private async Task LoadMembersAsync()
        {
            if (!_isInitialized) return;

            try
            {
                // Gather filter inputs
                string search = TxtSearch.Text.Trim();
                
                var statusItem = CbStatusFilter.SelectedItem as ComboBoxItem;
                string status = statusItem != null ? statusItem.Content.ToString() ?? "All" : "All";
                
                var genderItem = CbGenderFilter.SelectedItem as ComboBoxItem;
                string gender = genderItem != null ? genderItem.Content.ToString() ?? "All" : "All";
                
                var sortItem = CbSortBy.SelectedItem as ComboBoxItem;
                string sortBy = sortItem != null ? sortItem.Content.ToString() ?? "Newest First" : "Newest First";

                // Retrieve filtered list
                DataTable dt = await MemberService.SearchMembersAsync(search, status, gender, sortBy);

                // Bind to DataGrid
                DgMembers.ItemsSource = dt.DefaultView;

                // Handle empty states
                if (dt.Rows.Count == 0)
                {
                    PanelEmptyState.Visibility = Visibility.Visible;
                    DgMembers.Visibility = Visibility.Collapsed;
                }
                else
                {
                    PanelEmptyState.Visibility = Visibility.Collapsed;
                    DgMembers.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading members list: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Trigger filters when search textbox or comboboxes change selection
        private async void FilterChanged(object sender, RoutedEventArgs e)
        {
            await LoadMembersAsync();
        }

        // Type event handler (combobox and textbox share the SelectionChanged/TextChanged)
        private async void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadMembersAsync();
        }

        private async void FilterChanged(object sender, TextChangedEventArgs e)
        {
            await LoadMembersAsync();
        }

        // Custom window dragging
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

        // Close window
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Launch Add Member
        private void BtnAddMember_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddMemberWindow();
            addWindow.Owner = this;
            this.Hide();
            addWindow.Closed += async (s, args) =>
            {
                this.Show();
                await LoadMembersAsync();
            };
            addWindow.Show();
        }

        // Launch Edit Screen
        private async void BtnEditMember_Click(object sender, RoutedEventArgs e)
        {
            await EditSelectedMemberAsync();
        }

        // Double-click row shortcut
        private async void DgMembers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            await EditSelectedMemberAsync();
        }

        // Common edit routine
        private async Task EditSelectedMemberAsync()
        {
            var selectedRow = DgMembers.SelectedItem as DataRowView;
            if (selectedRow == null)
            {
                MessageBox.Show("Please select a member from the grid to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int memberId = Convert.ToInt32(selectedRow["MemberID"]);

            try
            {
                // Fetch full model from database (including photo, biometrics)
                var member = await MemberService.GetMemberByIdAsync(memberId);
                if (member == null)
                {
                    MessageBox.Show("Error loading member details. It may have been deleted by another user.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Open edit window with hide/show navigation
                var editWindow = new AddMemberWindow(member);
                editWindow.Owner = this;
                this.Hide();
                editWindow.Closed += async (s, args) =>
                {
                    this.Show();
                    await LoadMembersAsync();
                };
                editWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open edit window: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Delete Member
        private async void BtnDeleteMember_Click(object sender, RoutedEventArgs e)
        {
            var selectedRow = DgMembers.SelectedItem as DataRowView;
            if (selectedRow == null)
            {
                MessageBox.Show("Please select a member from the grid to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int memberId = Convert.ToInt32(selectedRow["MemberID"]);
            string name = selectedRow["Name"].ToString() ?? "Selected Member";

            var result = MessageBox.Show($"Are you sure you want to permanently delete member '{name}' (ID: {memberId})?\nThis action cannot be undone.", 
                                         "Confirm Deletion", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = await MemberService.DeleteMemberAsync(memberId);
                    if (success)
                    {
                        MessageBox.Show("Member deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadMembersAsync();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete member. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
