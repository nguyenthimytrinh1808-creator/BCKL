using System;
using System.Drawing;
using System.Windows.Forms;
using PhanMemBanHang.Helpers;
using System.Data;

namespace PhanMemBanHang.Forms
{
    public partial class FrmAddEditProduct : Form
    {
        private string _originalBarcode = "";
        private bool _isEdit = false;

        public FrmAddEditProduct(DataRow row = null)
        {
            InitializeComponent();
            if (row != null)
            {
                _isEdit = true;
                _originalBarcode = row["MaVach"].ToString();
                txtBarcode.Text = _originalBarcode;
                txtBarcode.ReadOnly = true; // Barcode fixed on edit
                txtName.Text = row["TenSanPham"].ToString();
                txtUnit.Text = row["DonVi"].ToString();
                numPrice.Value = Convert.ToDecimal(row["GiaBan"]);
                numStock.Value = Convert.ToDecimal(row["SoLuongTon"]);
                this.Text = "Sửa sản phẩm";
            }
            else
            {
                this.Text = "Thêm sản phẩm mới";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã vạch và Tên sản phẩm!");
                return;
            }

            try
            {
                if (!_isEdit)
                {
                    // Check barcode uniqueness
                    object count = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM SanPham WHERE MaVach = @vach", 
                        new System.Data.SqlClient.SqlParameter[] { new System.Data.SqlClient.SqlParameter("@vach", txtBarcode.Text) });
                    
                    if (Convert.ToInt32(count) > 0)
                    {
                        MessageBox.Show("Mã vạch này đã tồn tại trong hệ thống!");
                        return;
                    }

                    string query = "INSERT INTO SanPham (MaVach, TenSanPham, DonVi, GiaBan, SoLuongTon) VALUES (@vach, @name, @unit, @price, @stock)";
                    DbHelper.ExecuteNonQuery(query, new System.Data.SqlClient.SqlParameter[] {
                        new System.Data.SqlClient.SqlParameter("@vach", txtBarcode.Text),
                        new System.Data.SqlClient.SqlParameter("@name", txtName.Text),
                        new System.Data.SqlClient.SqlParameter("@unit", txtUnit.Text),
                        new System.Data.SqlClient.SqlParameter("@price", numPrice.Value),
                        new System.Data.SqlClient.SqlParameter("@stock", numStock.Value) });
                }
                else
                {
                    string query = "UPDATE SanPham SET TenSanPham = @name, DonVi = @unit, GiaBan = @price, SoLuongTon = @stock WHERE MaVach = @vach";
                    DbHelper.ExecuteNonQuery(query, new System.Data.SqlClient.SqlParameter[] {
                        new System.Data.SqlClient.SqlParameter("@vach", _originalBarcode),
                        new System.Data.SqlClient.SqlParameter("@name", txtName.Text),
                        new System.Data.SqlClient.SqlParameter("@unit", txtUnit.Text),
                        new System.Data.SqlClient.SqlParameter("@price", numPrice.Value),
                        new System.Data.SqlClient.SqlParameter("@stock", numStock.Value) });
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }
    }
}
