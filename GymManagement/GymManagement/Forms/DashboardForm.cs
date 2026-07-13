using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GymManagement.Data;

namespace GymManagement.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly MemberRepository _memberRepository;
        private System.Windows.Forms.Timer _clockTimer;

        public DashboardForm()
        {
            InitializeComponent();
            _memberRepository = new MemberRepository();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcomeUser.Text = "Welcome, Admin";
            UpdateDateTime();
            LoadStatistics();
            LoadRecentMembers();
            
            // Start clock timer
            _clockTimer = new System.Windows.Forms.Timer();
            _clockTimer.Interval = 1000; // Update every second
            _clockTimer.Tick += (s, ev) => UpdateDateTime();
            _clockTimer.Start();
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy  hh:mm:ss tt");
        }

        private void LoadStatistics()
        {
            try
            {
                int total = _memberRepository.GetTotalMembersCount();
                int active = _memberRepository.GetActiveMembersCount();
                int inactive = _memberRepository.GetInactiveMembersCount();
                int newThisMonth = _memberRepository.GetNewMembersThisMonthCount();

                lblTotalCount.Text = total.ToString();
                lblActiveCount.Text = active.ToString();
                lblInactiveCount.Text = inactive.ToString();
                lblNewCount.Text = newThisMonth.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading statistics: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecentMembers()
        {
            try
            {
                DataTable dt = _memberRepository.GetRecentMembers(5);
                dgvRecentMembers.DataSource = dt;

                if (dgvRecentMembers.Columns.Count > 0)
                {
                    dgvRecentMembers.Columns["MemberID"].Width = 80;
                    dgvRecentMembers.Columns["MemberID"].HeaderText = "ID";
                    dgvRecentMembers.Columns["Name"].Width = 180;
                    dgvRecentMembers.Columns["Phone"].Width = 120;
                    dgvRecentMembers.Columns["JoinDate"].Width = 100;
                    dgvRecentMembers.Columns["JoinDate"].HeaderText = "Join Date";
                    dgvRecentMembers.Columns["Status"].Width = 80;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading recent members: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            // Already on dashboard
        }

        private void btnNavMembers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Members module will be implemented next.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                _clockTimer?.Stop();
                LoginForm loginForm = new LoginForm();
                this.Hide();
                loginForm.ShowDialog();
                this.Close();
            }
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Add Member form will be implemented.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnManageMembers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Manage Members form will be implemented.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSearchMember_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Search Member form will be implemented.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStatistics();
            LoadRecentMembers();
            MessageBox.Show("Dashboard refreshed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _clockTimer?.Stop();
            base.OnFormClosing(e);
        }
    }
}
