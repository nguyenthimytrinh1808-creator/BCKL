using System;
using System.Drawing;
using System.Windows.Forms;
using PhanMemBanHang.Models;
using PhanMemBanHang.Services;

namespace PhanMemBanHang.Forms
{
    public partial class FrmAddEditUser : Form
    {
        private readonly UserService _userService = new UserService();
        public User UserResult { get; private set; }
        private bool _isEdit = false;

        public FrmAddEditUser(User user = null)
        {
            InitializeComponent();
            if (user != null)
            {
                _isEdit = true;
                UserResult = user;
                lblTitle.Text = "Sửa Tài Khoản";
                txtUsername.Text = user.TenDangNhap;
                txtPassword.Text = user.MatKhau;
                cboRole.SelectedItem = user.VaiTro == "QuanLy" ? "Quản lý" : "Nhân viên";
                txtUsername.Enabled = false; // Không cho sửa tên đăng nhập để tránh rắc rối
            }
            else
            {
                lblTitle.Text = "Thêm Tài Khoản";
                cboRole.SelectedIndex = 1; // Default to NhanVien
                UserResult = new User();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_isEdit && _userService.IsUsernameExists(txtUsername.Text))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserResult.TenDangNhap = txtUsername.Text.Trim();
            UserResult.MatKhau = txtPassword.Text.Trim();
            UserResult.VaiTro = cboRole.SelectedItem.ToString() == "Quản lý" ? "QuanLy" : "NhanVien";

            bool success;
            if (_isEdit)
                success = _userService.UpdateUser(UserResult);
            else
                success = _userService.AddUser(UserResult);

            if (success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi lưu dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
