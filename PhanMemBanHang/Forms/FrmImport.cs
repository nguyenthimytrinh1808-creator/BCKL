using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PhanMemBanHang.Helpers;
using System.Data.SqlClient;

namespace PhanMemBanHang.Forms
{
    public partial class FrmImport : Form
    {
        private DataTable importTable;

        public FrmImport()
        {
            InitializeComponent();
            SetupImportTable();
            SetupEvents();
        }

        private void SetupImportTable()
        {
            importTable = new DataTable();
            importTable.Columns.Add("MaVach");
            importTable.Columns.Add("TenSanPham");
            importTable.Columns.Add("DonVi");
            importTable.Columns.Add("GiaNhap", typeof(decimal));
            importTable.Columns.Add("SoLuong", typeof(int));
            importTable.Columns.Add("ThanhTien", typeof(decimal), "GiaNhap * SoLuong");

            dgvImport.DataSource = importTable;
            
            dgvImport.Columns["MaVach"].HeaderText = "Mã Vạch";
            dgvImport.Columns["TenSanPham"].HeaderText = "Tên Sản Phẩm";
            dgvImport.Columns["DonVi"].HeaderText = "Đơn Vị";
            dgvImport.Columns["GiaNhap"].HeaderText = "Giá Nhập";
            dgvImport.Columns["SoLuong"].HeaderText = "Số Lượng";
            dgvImport.Columns["ThanhTien"].HeaderText = "Thành Tiền";

            dgvImport.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            dgvImport.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvImport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupEvents()
        {
            txtBarcode.KeyDown += TxtBarcode_KeyDown;
            btnConfirm.Click += BtnConfirm_Click;
            btnCancel.Click += (s, e) => {
                importTable.Clear();
                UpdateSummary();
            };
        }

        private void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                string barcode = txtBarcode.Text.Trim();
                DataTable dt = DbHelper.ExecuteQuery("SELECT * FROM SanPham WHERE MaVach = @vach", 
                    new SqlParameter[] { new SqlParameter("@vach", barcode) });

                if (dt.Rows.Count > 0)
                {
                    DataRow product = dt.Rows[0];
                    DataRow[] existing = importTable.Select($"MaVach = '{barcode}'");
                    
                    if (existing.Length > 0)
                    {
                        existing[0]["SoLuong"] = (int)existing[0]["SoLuong"] + 1;
                    }
                    else
                    {
                        importTable.Rows.Add(barcode, product["TenSanPham"], product["DonVi"], product["GiaBan"], 1);
                    }
                    
                    txtBarcode.Clear();
                    UpdateSummary();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!");
                }
            }
        }

        private void UpdateSummary()
        {
            int totalQty = 0;
            decimal totalCost = 0;

            foreach (DataRow row in importTable.Rows)
            {
                totalQty += Convert.ToInt32(row["SoLuong"]);
                totalCost += Convert.ToDecimal(row["ThanhTien"]);
            }

            lblSummary.Text = $"Tổng số lượng: {totalQty} | Tổng tiền: {totalCost:N0} đ";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (importTable.Rows.Count == 0) return;

            try
            {
                foreach (DataRow row in importTable.Rows)
                {
                    DbHelper.ExecuteNonQuery(
                        "UPDATE SanPham SET SoLuongTon = SoLuongTon + @qty WHERE MaVach = @vach",
                        new SqlParameter[] {
                            new SqlParameter("@qty", row["SoLuong"]),
                            new SqlParameter("@vach", row["MaVach"])
                        });
                }

                MessageBox.Show("Nhập kho thành công!");
                importTable.Clear();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nhập kho: " + ex.Message);
            }
        }

        private void pnlFilters_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, pnlFilters.ClientRectangle, Color.FromArgb(230, 230, 230), ButtonBorderStyle.Solid);
        }
    }
}
