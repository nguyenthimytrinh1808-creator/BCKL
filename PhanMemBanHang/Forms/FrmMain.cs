using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhanMemBanHang.Forms
{
    public partial class FrmMain : Form
    {
        private Button currentBtn;
        private Form activeForm;

        public FrmMain()
        {
            InitializeComponent();
            
            // Setup logo circular effect once on Load
            this.Load += (s, e) => {
                System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddEllipse(0, 0, lblLogoIcon.Width, lblLogoIcon.Height);
                lblLogoIcon.Region = new Region(path);

                ApplyRBAC();
                UpdateDateTime(); // Initial update
                OpenChildForm(new FrmOverview(), btnOverview);
            };

            // Real-time clock update
            timerClock.Tick += (s, e) => UpdateDateTime();
            
            // Wire up event handlers
            btnOverview.Click += (s, e) => OpenChildForm(new FrmOverview(), s);
            btnOrders.Click += (s, e) => OpenChildForm(new FrmPOS(), s);
            btnProducts.Click += (s, e) => OpenChildForm(new FrmProducts(), s);
            btnImport.Click += (s, e) => OpenChildForm(new FrmImport(), s);
            btnReports.Click += (s, e) => OpenChildForm(new FrmReports(), s);
            btnAccounts.Click += (s, e) => OpenChildForm(new FrmAccounts(), s);
            
            btnLogout.Click += BtnLogout_Click;
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = "📅 " + DateTime.Now.ToString("HH:mm:ss | dd/MM/yyyy");
        }

        private void ApplyRBAC()
        {
            if (Program.CurrentUser != null)
            {
                lblUserRole.Text = Program.CurrentUser.VaiTro == "QuanLy" ? "Quản Lý" : "Nhân Viên";
                
                // Restricted features for Staff
                if (Program.CurrentUser.VaiTro == "NhanVien")
                {
                    btnAccounts.Visible = false;
                    btnReports.Visible = false;
                    btnImport.Visible = false; // Optional: depending on business rule
                }
            }
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentBtn != (Button)btnSender)
                {
                    DisableButton();
                    currentBtn = (Button)btnSender;
                    currentBtn.BackColor = Color.FromArgb(25, 35, 80);
                    currentBtn.ForeColor = Color.White;
                    currentBtn.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
                    lblPageTitle.Text = currentBtn.Text.Trim().Substring(3).Trim(); // Remove emoji
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control previousBtn in pnlSidebar.Controls)
            {
                if (previousBtn.GetType() == typeof(Button) && previousBtn.Name != "btnLogout")
                {
                    previousBtn.BackColor = Color.FromArgb(15, 18, 51);
                    previousBtn.ForeColor = Color.FromArgb(158, 161, 176);
                    previousBtn.Font = new System.Drawing.Font("Segoe UI", 11F);
                }
            }
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null) activeForm.Close();
            ActivateButton(btnSender);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.pnlContent.Controls.Add(childForm);
            this.pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                FrmLogin login = new FrmLogin();
                login.Show();
            }
        }
    }
}
