namespace GymManagement.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnFillCredentials;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooterLeft;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblCardSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnFillCredentials = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterLeft = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(460, 40);
            this.pnlHeader.TabIndex = 0;
            // lblAppTitle
            this.lblAppTitle.AutoSize = false;
            this.lblAppTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblAppTitle.Location = new System.Drawing.Point(0, 0);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblAppTitle.Size = new System.Drawing.Size(460, 40);
            this.lblAppTitle.Text = "Gym Management System";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // pnlContent
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.pnlContent.Controls.Add(this.pnlCard);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 40);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(460, 356);
            this.pnlContent.TabIndex = 1;
            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblCardTitle);
            this.pnlCard.Controls.Add(this.lblCardSubtitle);
            this.pnlCard.Controls.Add(this.lblUsername);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.btnFillCredentials);
            this.pnlCard.Location = new System.Drawing.Point(55, 40);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(350, 282);
            this.pnlCard.TabIndex = 0;
            // lblCardTitle
            this.lblCardTitle.AutoSize = false;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblCardTitle.Location = new System.Drawing.Point(20, 18);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Size = new System.Drawing.Size(310, 22);
            this.lblCardTitle.Text = "Sign In";
            // lblCardSubtitle
            this.lblCardSubtitle.AutoSize = false;
            this.lblCardSubtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCardSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCardSubtitle.Location = new System.Drawing.Point(20, 40);
            this.lblCardSubtitle.Name = "lblCardSubtitle";
            this.lblCardSubtitle.Size = new System.Drawing.Size(310, 16);
            this.lblCardSubtitle.Text = "Enter your credentials to access the system";
            // lblUsername
            this.lblUsername.AutoSize = false;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUsername.Location = new System.Drawing.Point(20, 72);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(310, 16);
            this.lblUsername.Text = "USERNAME";
            // txtUsername
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtUsername.Location = new System.Drawing.Point(20, 90);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(310, 23);
            this.txtUsername.TabIndex = 0;
            // lblPassword
            this.lblPassword.AutoSize = false;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPassword.Location = new System.Drawing.Point(20, 128);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(310, 16);
            this.lblPassword.Text = "PASSWORD";
            // txtPassword
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtPassword.Location = new System.Drawing.Point(20, 146);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(310, 23);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPassword_KeyPress);
            // btnLogin
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.btnLogin.FlatAppearance.BorderSize = 1;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(180, 200);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(150, 28);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Sign In";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // btnFillCredentials
            this.btnFillCredentials.BackColor = System.Drawing.Color.FromArgb(251, 251, 251);
            this.btnFillCredentials.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 209, 209);
            this.btnFillCredentials.FlatAppearance.BorderSize = 1;
            this.btnFillCredentials.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFillCredentials.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnFillCredentials.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnFillCredentials.Location = new System.Drawing.Point(20, 200);
            this.btnFillCredentials.Name = "btnFillCredentials";
            this.btnFillCredentials.Size = new System.Drawing.Size(150, 28);
            this.btnFillCredentials.TabIndex = 3;
            this.btnFillCredentials.Text = "Fill Dev Credentials";
            this.btnFillCredentials.UseVisualStyleBackColor = false;
            this.btnFillCredentials.Click += new System.EventHandler(this.btnFillCredentials_Click);
            // pnlFooter
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.pnlFooter.Controls.Add(this.lblFooterLeft);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 396);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(460, 24);
            this.pnlFooter.TabIndex = 2;
            // lblFooterLeft
            this.lblFooterLeft.AutoSize = false;
            this.lblFooterLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFooterLeft.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblFooterLeft.ForeColor = System.Drawing.Color.White;
            this.lblFooterLeft.Location = new System.Drawing.Point(0, 0);
            this.lblFooterLeft.Name = "lblFooterLeft";
            this.lblFooterLeft.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblFooterLeft.Size = new System.Drawing.Size(460, 24);
            this.lblFooterLeft.Text = "✔  System Ready    v1.0.0";
            this.lblFooterLeft.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // LoginForm
            this.pnlHeader.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(460, 420);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gym Management System";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
        }
    }
}
