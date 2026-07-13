namespace GymManagement.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.Panel pnlCenter;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlCardHeader;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardSubtitle;
        private System.Windows.Forms.Panel pnlCardBody;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnFillCredentials;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooterLeft;
        private System.Windows.Forms.Label lblFooterRight;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader      = new System.Windows.Forms.Panel();
            this.lblAppTitle    = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.pnlCenter      = new System.Windows.Forms.Panel();
            this.pnlCard        = new System.Windows.Forms.Panel();
            this.pnlCardHeader  = new System.Windows.Forms.Panel();
            this.lblCardTitle   = new System.Windows.Forms.Label();
            this.lblCardSubtitle= new System.Windows.Forms.Label();
            this.pnlCardBody    = new System.Windows.Forms.Panel();
            this.lblUsername    = new System.Windows.Forms.Label();
            this.txtUsername    = new System.Windows.Forms.TextBox();
            this.lblPassword    = new System.Windows.Forms.Label();
            this.txtPassword    = new System.Windows.Forms.TextBox();
            this.btnLogin           = new System.Windows.Forms.Button();
            this.btnFillCredentials = new System.Windows.Forms.Button();
            this.pnlFooter      = new System.Windows.Forms.Panel();
            this.lblFooterLeft  = new System.Windows.Forms.Label();
            this.lblFooterRight = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlCenter.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlCardHeader.SuspendLayout();
            this.pnlCardBody.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // ── pnlHeader (white top bar, same as dashboard)
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pnlHeader.Controls.Add(this.lblAppSubtitle);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(480, 50);
            this.pnlHeader.TabIndex = 0;
            // lblAppTitle
            this.lblAppTitle.AutoSize = false;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblAppTitle.Location = new System.Drawing.Point(12, 0);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(260, 50);
            this.lblAppTitle.Text = "Gym Management System";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblAppSubtitle
            this.lblAppSubtitle.AutoSize = false;
            this.lblAppSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAppSubtitle.Location = new System.Drawing.Point(280, 0);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.Size = new System.Drawing.Size(188, 50);
            this.lblAppSubtitle.Text = "v1.0.0  |  Single Location";
            this.lblAppSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // ── pnlCenter (gray background, fills middle)
            this.pnlCenter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.pnlCenter.Controls.Add(this.pnlCard);
            this.pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenter.Location = new System.Drawing.Point(0, 50);
            this.pnlCenter.Name = "pnlCenter";
            this.pnlCenter.Size = new System.Drawing.Size(480, 346);
            this.pnlCenter.TabIndex = 1;
            // ── pnlCard (white card centered)
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.pnlCardBody);
            this.pnlCard.Controls.Add(this.pnlCardHeader);
            this.pnlCard.Location = new System.Drawing.Point(60, 40);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(360, 280);
            this.pnlCard.TabIndex = 0;
            // ── pnlCardHeader (emerald green top of card)
            this.pnlCardHeader.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.pnlCardHeader.Controls.Add(this.lblCardSubtitle);
            this.pnlCardHeader.Controls.Add(this.lblCardTitle);
            this.pnlCardHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCardHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlCardHeader.Name = "pnlCardHeader";
            this.pnlCardHeader.Size = new System.Drawing.Size(358, 60);
            this.pnlCardHeader.TabIndex = 0;
            // lblCardTitle
            this.lblCardTitle.AutoSize = false;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.White;
            this.lblCardTitle.Location = new System.Drawing.Point(14, 8);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Size = new System.Drawing.Size(330, 22);
            this.lblCardTitle.Text = "Sign In";
            // lblCardSubtitle
            this.lblCardSubtitle.AutoSize = false;
            this.lblCardSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblCardSubtitle.ForeColor = System.Drawing.Color.FromArgb(200, 255, 230);
            this.lblCardSubtitle.Location = new System.Drawing.Point(14, 32);
            this.lblCardSubtitle.Name = "lblCardSubtitle";
            this.lblCardSubtitle.Size = new System.Drawing.Size(330, 18);
            this.lblCardSubtitle.Text = "Enter your credentials to continue";
            // ── pnlCardBody
            this.pnlCardBody.BackColor = System.Drawing.Color.White;
            this.pnlCardBody.Controls.Add(this.btnFillCredentials);
            this.pnlCardBody.Controls.Add(this.btnLogin);
            this.pnlCardBody.Controls.Add(this.txtPassword);
            this.pnlCardBody.Controls.Add(this.lblPassword);
            this.pnlCardBody.Controls.Add(this.txtUsername);
            this.pnlCardBody.Controls.Add(this.lblUsername);
            this.pnlCardBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardBody.Location = new System.Drawing.Point(0, 60);
            this.pnlCardBody.Name = "pnlCardBody";
            this.pnlCardBody.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlCardBody.Size = new System.Drawing.Size(358, 218);
            this.pnlCardBody.TabIndex = 1;
            // lblUsername
            this.lblUsername.AutoSize = false;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUsername.Location = new System.Drawing.Point(18, 12);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(320, 16);
            this.lblUsername.Text = "USERNAME";
            // txtUsername
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtUsername.Location = new System.Drawing.Point(18, 30);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(320, 23);
            this.txtUsername.TabIndex = 0;
            // lblPassword
            this.lblPassword.AutoSize = false;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPassword.Location = new System.Drawing.Point(18, 68);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(320, 16);
            this.lblPassword.Text = "PASSWORD";
            // txtPassword
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtPassword.Location = new System.Drawing.Point(18, 86);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(320, 23);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPassword_KeyPress);
            // btnLogin
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.btnLogin.FlatAppearance.BorderSize = 1;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(188, 148);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(150, 30);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Sign In";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // btnFillCredentials
            this.btnFillCredentials.BackColor = System.Drawing.Color.FromArgb(251, 251, 251);
            this.btnFillCredentials.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 209, 209);
            this.btnFillCredentials.FlatAppearance.BorderSize = 1;
            this.btnFillCredentials.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 241, 251);
            this.btnFillCredentials.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFillCredentials.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnFillCredentials.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnFillCredentials.Location = new System.Drawing.Point(18, 148);
            this.btnFillCredentials.Name = "btnFillCredentials";
            this.btnFillCredentials.Size = new System.Drawing.Size(150, 30);
            this.btnFillCredentials.TabIndex = 3;
            this.btnFillCredentials.Text = "Fill Credentials";
            this.btnFillCredentials.UseVisualStyleBackColor = false;
            this.btnFillCredentials.Click += new System.EventHandler(this.btnFillCredentials_Click);
            // ── pnlFooter (blue bottom bar, same as dashboard)
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(0, 120, 212);
            this.pnlFooter.Controls.Add(this.lblFooterRight);
            this.pnlFooter.Controls.Add(this.lblFooterLeft);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 372);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(480, 24);
            this.pnlFooter.TabIndex = 2;
            // lblFooterLeft
            this.lblFooterLeft.AutoSize = false;
            this.lblFooterLeft.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblFooterLeft.ForeColor = System.Drawing.Color.White;
            this.lblFooterLeft.Location = new System.Drawing.Point(8, 0);
            this.lblFooterLeft.Name = "lblFooterLeft";
            this.lblFooterLeft.Size = new System.Drawing.Size(200, 24);
            this.lblFooterLeft.Text = "✔  System Ready    v1.0.0";
            this.lblFooterLeft.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblFooterRight
            this.lblFooterRight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFooterRight.AutoSize = false;
            this.lblFooterRight.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblFooterRight.ForeColor = System.Drawing.Color.White;
            this.lblFooterRight.Location = new System.Drawing.Point(230, 0);
            this.lblFooterRight.Name = "lblFooterRight";
            this.lblFooterRight.Size = new System.Drawing.Size(242, 24);
            this.lblFooterRight.Text = "GymManagementDB  |  WIN-V8QTVHJSO2F";
            this.lblFooterRight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // ── LoginForm
            this.pnlHeader.ResumeLayout(false);
            this.pnlCenter.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCardHeader.ResumeLayout(false);
            this.pnlCardBody.ResumeLayout(false);
            this.pnlCardBody.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(480, 396);
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login - Gym Management System";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
        }
    }
}
