using System.Windows;

namespace GymManagementSystem
{
    /// <summary>
    /// MainWindow exists only to satisfy WPF tooling requirements.
    /// The application never shows this window — all navigation is
    /// driven from App.OnStartup via the Splash → Login → Dashboard flow.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}