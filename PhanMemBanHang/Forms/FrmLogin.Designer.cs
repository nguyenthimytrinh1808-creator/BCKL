namespace PhanMemBanHang.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlIconOuter = new System.Windows.Forms.Panel();
            this.pnlIconInner = new System.Windows.Forms.Panel();
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUserIcon = new System.Windows.Forms.Label();
            this.lblUserLabel = new System.Windows.Forms.Label();
            this.pnlPass = new System.Windows.Forms.Panel();
            this.lblEyeIcon = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassIcon = new System.Windows.Forms.Label();
            this.lblPassLabel = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlError = new System.Windows.Forms.Panel();
            this.lblErrorMessage = new System.Windows.Forms.Label();
            this.lblErrorIcon = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.pnlIconOuter.SuspendLayout();
            this.pnlIconInner.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.pnlPass.SuspendLayout();
            this.pnlError.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(39)))), ((int)(((byte)(59)))));
            this.pnlMain.Controls.Add(this.pnlIconOuter);
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.pnlError);
            this.pnlMain.Controls.Add(this.pnlUser);
            this.pnlMain.Controls.Add(this.pnlPass);
            this.pnlMain.Controls.Add(this.btnLogin);
            this.pnlMain.Location = new System.Drawing.Point(67, 49);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(533, 640);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlIconOuter
            // 
            this.pnlIconOuter.BackColor = System.Drawing.Color.Transparent;
            this.pnlIconOuter.Controls.Add(this.pnlIconInner);
            this.pnlIconOuter.Location = new System.Drawing.Point(213, 25);
            this.pnlIconOuter.Margin = new System.Windows.Forms.Padding(4);
            this.pnlIconOuter.Name = "pnlIconOuter";
            this.pnlIconOuter.Size = new System.Drawing.Size(107, 98);
            this.pnlIconOuter.TabIndex = 0;
            this.pnlIconOuter.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlIconOuter_Paint);
            // 
            // pnlIconInner
            // 
            this.pnlIconInner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(181)))), ((int)(((byte)(246)))));
            this.pnlIconInner.Controls.Add(this.lblIcon);
            this.pnlIconInner.Location = new System.Drawing.Point(7, 6);
            this.pnlIconInner.Margin = new System.Windows.Forms.Padding(4);
            this.pnlIconInner.Name = "pnlIconInner";
            this.pnlIconInner.Size = new System.Drawing.Size(93, 86);
            this.pnlIconInner.TabIndex = 0;
            this.pnlIconInner.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlIconInner_Paint);
            // 
            // lblIcon
            // 
            this.lblIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcon.Font = new System.Drawing.Font("Segoe UI", 24F);
            this.lblIcon.ForeColor = System.Drawing.Color.White;
            this.lblIcon.Location = new System.Drawing.Point(0, 0);
            this.lblIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(93, 86);
            this.lblIcon.TabIndex = 0;
            this.lblIcon.Text = "→]";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 135);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(533, 55);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "ĐĂNG NHẬP";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(161)))), ((int)(((byte)(176)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 191);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(533, 31);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Hệ thống Quản lý Cửa hàng";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlError
            // 
            this.pnlError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.pnlError.Controls.Add(this.lblErrorMessage);
            this.pnlError.Controls.Add(this.lblErrorIcon);
            this.pnlError.Location = new System.Drawing.Point(40, 240);
            this.pnlError.Name = "pnlError";
            this.pnlError.Size = new System.Drawing.Size(453, 55);
            this.pnlError.TabIndex = 3;
            this.pnlError.Visible = false;
            this.pnlError.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlError_Paint);
            // 
            // lblErrorIcon
            // 
            this.lblErrorIcon.AutoSize = true;
            this.lblErrorIcon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblErrorIcon.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblErrorIcon.Location = new System.Drawing.Point(15, 14);
            this.lblErrorIcon.Name = "lblErrorIcon";
            this.lblErrorIcon.Size = new System.Drawing.Size(26, 21);
            this.lblErrorIcon.Text = "①";
            // 
            // lblErrorMessage
            // 
            this.lblErrorMessage.AutoSize = true;
            this.lblErrorMessage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblErrorMessage.ForeColor = System.Drawing.Color.Salmon;
            this.lblErrorMessage.Location = new System.Drawing.Point(45, 15);
            this.lblErrorMessage.Name = "lblErrorMessage";
            this.lblErrorMessage.Size = new System.Drawing.Size(89, 19);
            this.lblErrorMessage.Text = "Lỗi đăng nhập";
            // 
            // pnlUser
            // 
            this.pnlUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.pnlUser.Controls.Add(this.txtUsername);
            this.pnlUser.Controls.Add(this.lblUserIcon);
            this.pnlUser.Controls.Add(this.lblUserLabel);
            this.pnlUser.Location = new System.Drawing.Point(40, 320);
            this.pnlUser.Margin = new System.Windows.Forms.Padding(4);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(453, 68);
            this.pnlUser.TabIndex = 4;
            this.pnlUser.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInput_Paint);
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(60, 22);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(373, 27);
            this.txtUsername.TabIndex = 2;
            // 
            // lblUserIcon
            // 
            this.lblUserIcon.AutoSize = true;
            this.lblUserIcon.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblUserIcon.ForeColor = System.Drawing.Color.Gray;
            this.lblUserIcon.Location = new System.Drawing.Point(13, 22);
            this.lblUserIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserIcon.Name = "lblUserIcon";
            this.lblUserIcon.Size = new System.Drawing.Size(39, 28);
            this.lblUserIcon.TabIndex = 1;
            this.lblUserIcon.Text = "👤";
            // 
            // lblUserLabel
            // 
            this.lblUserLabel.AutoSize = true;
            this.lblUserLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(39)))), ((int)(((byte)(59)))));
            this.lblUserLabel.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUserLabel.ForeColor = System.Drawing.Color.Gray;
            this.lblUserLabel.Location = new System.Drawing.Point(20, -1);
            this.lblUserLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserLabel.Name = "lblUserLabel";
            this.lblUserLabel.Size = new System.Drawing.Size(100, 19);
            this.lblUserLabel.TabIndex = 0;
            this.lblUserLabel.Text = "Tên đăng nhập";
            // 
            // pnlPass
            // 
            this.pnlPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.pnlPass.Controls.Add(this.lblEyeIcon);
            this.pnlPass.Controls.Add(this.txtPassword);
            this.pnlPass.Controls.Add(this.lblPassIcon);
            this.pnlPass.Controls.Add(this.lblPassLabel);
            this.pnlPass.Location = new System.Drawing.Point(40, 412);
            this.pnlPass.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPass.Name = "pnlPass";
            this.pnlPass.Size = new System.Drawing.Size(453, 68);
            this.pnlPass.TabIndex = 5;
            this.pnlPass.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInput_Paint);
            // 
            // lblEyeIcon
            // 
            this.lblEyeIcon.AutoSize = true;
            this.lblEyeIcon.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblEyeIcon.ForeColor = System.Drawing.Color.Gray;
            this.lblEyeIcon.Location = new System.Drawing.Point(407, 22);
            this.lblEyeIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEyeIcon.Name = "lblEyeIcon";
            this.lblEyeIcon.Size = new System.Drawing.Size(39, 28);
            this.lblEyeIcon.TabIndex = 3;
            this.lblEyeIcon.Text = "👁";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(50)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(60, 22);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(333, 27);
            this.txtPassword.TabIndex = 2;
            // 
            // lblPassIcon
            // 
            this.lblPassIcon.AutoSize = true;
            this.lblPassIcon.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPassIcon.ForeColor = System.Drawing.Color.Gray;
            this.lblPassIcon.Location = new System.Drawing.Point(13, 22);
            this.lblPassIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassIcon.Name = "lblPassIcon";
            this.lblPassIcon.Size = new System.Drawing.Size(39, 28);
            this.lblPassIcon.TabIndex = 1;
            this.lblPassIcon.Text = "🔒";
            // 
            // lblPassLabel
            // 
            this.lblPassLabel.AutoSize = true;
            this.lblPassLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(39)))), ((int)(((byte)(59)))));
            this.lblPassLabel.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPassLabel.ForeColor = System.Drawing.Color.Gray;
            this.lblPassLabel.Location = new System.Drawing.Point(20, -1);
            this.lblPassLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassLabel.Name = "lblPassLabel";
            this.lblPassLabel.Size = new System.Drawing.Size(68, 19);
            this.lblPassLabel.TabIndex = 0;
            this.lblPassLabel.Text = "Mật khẩu";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.Silver;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(30)))));
            this.btnLogin.Location = new System.Drawing.Point(40, 529);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(453, 68);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "ĐĂNG NHẬP";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Paint += new System.Windows.Forms.PaintEventHandler(this.btnLogin_Paint);
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(667, 738);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Nhập";
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlIconOuter.ResumeLayout(false);
            this.pnlIconInner.ResumeLayout(false);
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.pnlPass.ResumeLayout(false);
            this.pnlPass.PerformLayout();
            this.pnlError.ResumeLayout(false);
            this.pnlError.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlIconOuter;
        private System.Windows.Forms.Panel pnlIconInner;
        private System.Windows.Forms.Label lblIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Label lblUserLabel;
        private System.Windows.Forms.Label lblUserIcon;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Panel pnlPass;
        private System.Windows.Forms.Label lblPassLabel;
        private System.Windows.Forms.Label lblPassIcon;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblEyeIcon;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Panel pnlError;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.Label lblErrorIcon;
    }
}
