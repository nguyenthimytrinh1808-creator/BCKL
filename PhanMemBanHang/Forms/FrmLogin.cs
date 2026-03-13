using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhanMemBanHang.Models; // Assuming Models namespace for User class
using PhanMemBanHang.Helpers; // Assuming Helpers namespace for DbHelper

namespace PhanMemBanHang.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            SetupEvents();
            this.Load += (s, e) => {
                // Approximate rounded corners for pnlMain
                Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
                pnlMain.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlMain.Width, pnlMain.Height, 25, 25));
                pnlError.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlError.Width, pnlError.Height, 40, 40));
                pnlUser.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlUser.Width, pnlUser.Height, 15, 15));
                pnlPass.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlPass.Width, pnlPass.Height, 15, 15));
                btnLogin.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, btnLogin.Width, btnLogin.Height, 15, 15));
            };
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private void SetupEvents()
        {
            btnLogin.Click += btnLogin_Click;
            txtUsername.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtPassword.Focus(); };
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnLogin_Click(s, e); };
            
            // Placeholder text logic
            txtUsername.Enter += (s, e) => { if (txtUsername.Text == "Username") txtUsername.Text = ""; };
            txtPassword.Enter += (s, e) => { if (txtPassword.Text == "Password") txtPassword.Text = ""; };

            // Toggle password visibility when eye icon is clicked
            lblEyeIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            lblEyeIcon.Click += (s, e) =>
            {
                if (txtPassword.PasswordChar == '●')
                {
                    txtPassword.PasswordChar = '\0'; // Show password
                    lblEyeIcon.Text = "🙈";
                }
                else
                {
                    txtPassword.PasswordChar = '●'; // Hide password
                    lblEyeIcon.Text = "👁";
                }
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || username == "Username" || password == "Password")
            {
                lblErrorMessage.Text = "🚨 Vui lòng nhập đầy đủ thông tin!";
                pnlError.Visible = true;
                return;
            }

            try
            {
                string query = "SELECT * FROM NguoiDung WHERE TenDangNhap = @user AND MatKhau = @pass";
                SqlParameter[] pars = {
                    new SqlParameter("@user", username),
                    new SqlParameter("@pass", password)
                };

                DataTable dt = DbHelper.ExecuteQuery(query, pars);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    Program.CurrentUser = new User {
                        MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                        TenDangNhap = row["TenDangNhap"].ToString(),
                        VaiTro = row["VaiTro"].ToString()
                    };

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblErrorMessage.Text = "🚨 Sai tài khoản hoặc mật khẩu!";
                    pnlError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = "🚨 Lỗi CSDL: " + ex.Message;
                pnlError.Visible = true;
            }
        }

        private void btnLogin_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(btnLogin.ClientRectangle, Color.FromArgb(0, 204, 255), Color.FromArgb(102, 102, 255), 0F);
            e.Graphics.FillRectangle(brush, btnLogin.ClientRectangle);
            
            TextRenderer.DrawText(e.Graphics, btnLogin.Text, btnLogin.Font, btnLogin.ClientRectangle, btnLogin.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void pnlIconOuter_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(pnlIconOuter.ClientRectangle, Color.FromArgb(0, 204, 255, 100), Color.FromArgb(102, 102, 255, 30), 45F);
            e.Graphics.FillEllipse(brush, 0, 0, pnlIconOuter.Width - 1, pnlIconOuter.Height - 1);
        }

        private void pnlIconInner_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(pnlIconInner.ClientRectangle, Color.FromArgb(0, 204, 255), Color.FromArgb(102, 102, 255), 45F);
            e.Graphics.FillEllipse(brush, 0, 0, pnlIconInner.Width - 1, pnlIconInner.Height - 1);
        }

        private void pnlError_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, pnlError.ClientRectangle, Color.FromArgb(100, 50, 0, 0), ButtonBorderStyle.Solid);
        }

        private void pnlInput_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, ((Panel)sender).ClientRectangle, Color.FromArgb(50, 255, 255, 255), ButtonBorderStyle.Solid);
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
