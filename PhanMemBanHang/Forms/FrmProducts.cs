using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using PhanMemBanHang.Helpers;

namespace PhanMemBanHang.Forms
{
    public partial class FrmProducts : Form
    {
        public FrmProducts()
        {
            InitializeComponent();
            SetupGrid();
            SetupEvents();
            LoadProducts();
        }

        private void SetupGrid()
        {
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add("MaVach", "Mã Vạch");
            dgvProducts.Columns.Add("TenSanPham", "Tên Sản Phẩm");
            dgvProducts.Columns.Add("GiaBan", "Giá Bán");
            dgvProducts.Columns.Add("SoLuongTon", "Tồn Kho");
            dgvProducts.Columns.Add("TrangThai", "Trạng Thái");

            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 250);
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvProducts.RowTemplate.Height = 45;

            // Clear existing columns if any, before LoadProducts sets DataSource
            // If LoadProducts sets DataSource, these manual columns will be replaced.
            // So, this part might become less critical or need adjustment if columns are always defined by DataSource.
            // For now, keeping it as it sets up initial grid appearance before data is loaded.
            dgvProducts.Columns.Clear();
            // The columns added here will be replaced when dgvProducts.DataSource is set in LoadProducts.
            // The column headers and buttons are then re-added/adjusted in LoadProducts.
            // So, these specific column additions are effectively redundant if LoadProducts always sets DataSource.
            // However, keeping them for initial setup if LoadProducts might not always run immediately or if there's a scenario where DataSource isn't set.
            // For this specific change, the new LoadProducts will handle column definitions.
            // So, I'll remove the specific column additions here as they are superseded.
            // dgvProducts.Columns.Add("MaVach", "Mã Vạch");
            // dgvProducts.Columns.Add("TenSanPham", "Tên Sản Phẩm");
            // dgvProducts.Columns.Add("GiaBan", "Giá Bán");
            // dgvProducts.Columns.Add("SoLuongTon", "Tồn Kho");
            // dgvProducts.Columns.Add("TrangThai", "Trạng Thái");
        }

        private void SetupEvents()
        {
            txtSearch.TextChanged += (s, e) => {
                string text = txtSearch.Text;
                if (text == "Tìm kiếm theo tên, mã vạch hoặc danh mục...")
                    LoadProducts();
                else
                    LoadProducts(text);
            };

            txtSearch.Enter += (s, e) => {
                if (txtSearch.Text == "Tìm kiếm theo tên, mã vạch hoặc danh mục...") {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };

            btnAddProduct.Click += (s, e) => {
                FrmAddEditProduct frm = new FrmAddEditProduct();
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadProducts();
            };

            dgvProducts.CellClick += (s, e) => {
                if (e.RowIndex < 0) return;

                // Ensure the column exists before trying to access its value
                if (dgvProducts.Columns.Contains("MaVach") && dgvProducts.Rows[e.RowIndex].Cells["MaVach"].Value != null)
                {
                    string barcode = dgvProducts.Rows[e.RowIndex].Cells["MaVach"].Value.ToString();

                    if (dgvProducts.Columns[e.ColumnIndex].Name == "btnEdit")
                    {
                        DataTable dt = DbHelper.ExecuteQuery("SELECT * FROM SanPham WHERE MaVach = @vach", 
                            new System.Data.SqlClient.SqlParameter[] { new System.Data.SqlClient.SqlParameter("@vach", barcode) });
                        if (dt.Rows.Count > 0)
                        {
                            FrmAddEditProduct frm = new FrmAddEditProduct(dt.Rows[0]);
                            if (frm.ShowDialog() == DialogResult.OK)
                                LoadProducts();
                        }
                    }
                    else if (dgvProducts.Columns[e.ColumnIndex].Name == "btnDelete")
                    {
                        if (MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm {barcode}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            DbHelper.ExecuteNonQuery("DELETE FROM SanPham WHERE MaVach = @vach", 
                                new System.Data.SqlClient.SqlParameter[] { new System.Data.SqlClient.SqlParameter("@vach", barcode) });
                            LoadProducts();
                        }
                    }
                }
            };
        }

        private void LoadProducts(string search = "")
        {
            try
            {
                string query = "SELECT MaVach, TenSanPham, DonVi, GiaBan, SoLuongTon FROM SanPham";
                SqlParameter[] pars = null;

                if (!string.IsNullOrEmpty(search))
                {
                    query += " WHERE TenSanPham LIKE @search OR MaVach LIKE @search";
                    pars = new SqlParameter[] { new SqlParameter("@search", "%" + search + "%") };
                }

                DataTable dt = DbHelper.ExecuteQuery(query, pars);
                dgvProducts.DataSource = dt;

                // Adjust grid appearance
                if (dgvProducts.Columns.Contains("MaVach"))
                    dgvProducts.Columns["MaVach"].HeaderText = "Mã vạch";
                if (dgvProducts.Columns.Contains("TenSanPham"))
                    dgvProducts.Columns["TenSanPham"].HeaderText = "Tên sản phẩm";
                if (dgvProducts.Columns.Contains("DonVi"))
                    dgvProducts.Columns["DonVi"].HeaderText = "Đơn vị";
                if (dgvProducts.Columns.Contains("GiaBan"))
                {
                    dgvProducts.Columns["GiaBan"].HeaderText = "Giá bán";
                    dgvProducts.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                }
                if (dgvProducts.Columns.Contains("SoLuongTon"))
                    dgvProducts.Columns["SoLuongTon"].HeaderText = "Số lượng";

                // Add "Trạng Thái" column manually if needed, as it's derived
                if (!dgvProducts.Columns.Contains("TrangThai"))
                {
                    DataGridViewTextBoxColumn statusCol = new DataGridViewTextBoxColumn();
                    statusCol.Name = "TrangThai";
                    statusCol.HeaderText = "Trạng Thái";
                    dgvProducts.Columns.Add(statusCol);
                }

                // Populate "Trạng Thái" column
                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    if (row.Cells["SoLuongTon"].Value != null)
                    {
                        int ton = Convert.ToInt32(row.Cells["SoLuongTon"].Value);
                        row.Cells["TrangThai"].Value = ton > 0 ? "Còn hàng" : "Hết hàng";
                    }
                }

                if (!dgvProducts.Columns.Contains("btnEdit"))
                {
                    DataGridViewButtonColumn editCol = new DataGridViewButtonColumn();
                    editCol.Name = "btnEdit";
                    editCol.HeaderText = "Sửa";
                    editCol.Text = "Sửa";
                    editCol.UseColumnTextForButtonValue = true;
                    dgvProducts.Columns.Add(editCol);
                }

                if (!dgvProducts.Columns.Contains("btnDelete"))
                {
                    DataGridViewButtonColumn deleteCol = new DataGridViewButtonColumn();
                    deleteCol.Name = "btnDelete";
                    deleteCol.HeaderText = "Xóa";
                    deleteCol.Text = "Xóa";
                    deleteCol.UseColumnTextForButtonValue = true;
                    dgvProducts.Columns.Add(deleteCol);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sản phẩm: " + ex.Message);
            }
        }

        private void pnlSearch_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, pnlSearch.ClientRectangle, Color.FromArgb(230, 230, 230), ButtonBorderStyle.Solid);
        }

        private void dgvProducts_Paint(object sender, PaintEventArgs e)
        {
            // Simple border or custom drawing if needed
            ControlPaint.DrawBorder(e.Graphics, dgvProducts.ClientRectangle, Color.FromArgb(230, 230, 230), ButtonBorderStyle.Solid);
        }
    }
}
