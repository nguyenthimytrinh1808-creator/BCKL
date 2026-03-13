using System;
using System.Drawing;
using System.Windows.Forms;
using PhanMemBanHang.Services;
using PhanMemBanHang.Models;

namespace PhanMemBanHang.Forms
{
    public partial class FrmAccounts : Form
    {
        private readonly UserService _userService = new UserService();

        public FrmAccounts()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadData();
            SetupEvents();
        }

        private void SetupDataGridView()
        {
            dgvAccounts.AutoGenerateColumns = false;
            dgvAccounts.Columns.Clear();

            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDangNhap", HeaderText = "Tên đăng nhập", Name = "Username" });
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "VaiTro", HeaderText = "Vai trò", Name = "Role" });

            dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccounts.MultiSelect = false;
            dgvAccounts.ReadOnly = true;
            dgvAccounts.EnableHeadersVisualStyles = false;
            dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvAccounts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        private void LoadData()
        {
            dgvAccounts.DataSource = _userService.GetAllUsers();
        }

        private void SetupEvents()
        {
            btnAdd.Click += (s, e) => {
                FrmAddEditUser frm = new FrmAddEditUser();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            };

            btnEdit.Click += (s, e) => {
                if (dgvAccounts.SelectedRows.Count > 0)
                {
                    User selectedUser = (User)dgvAccounts.SelectedRows[0].DataBoundItem;
                    FrmAddEditUser frm = new FrmAddEditUser(selectedUser);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            btnDelete.Click += (s, e) => {
                if (dgvAccounts.SelectedRows.Count > 0)
                {
                    User selectedUser = (User)dgvAccounts.SelectedRows[0].DataBoundItem;
                    
                    // Không cho phép xóa chính mình (nếu đang quản lý tài khoản của mình)
                    if (selectedUser.TenDangNhap == Program.CurrentUser.TenDangNhap)
                    {
                        MessageBox.Show("Bạn không thể xóa chính tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản '{selectedUser.TenDangNhap}'?", 
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (_userService.DeleteUser(selectedUser.MaNguoiDung))
                        {
                            LoadData();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
        }
    }
}
