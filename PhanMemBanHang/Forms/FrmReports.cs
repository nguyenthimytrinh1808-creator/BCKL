using System;
using System.Data;
using System.Windows.Forms;
using PhanMemBanHang.Helpers;

namespace PhanMemBanHang.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
            SetupReports();
            LoadReportData("day");
        }

        private void SetupReports()
        {
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.ReadOnly = true;
        }

        public void LoadReportData(string period)
        {
            try
            {
                string dateFilter = "";
                string title = "";

                switch (period.ToLower())
                {
                    case "day":
                        dateFilter = "CAST(NgayBan AS DATE) = CAST(GETDATE() AS DATE)";
                        title = "DOANH THU HÔM NAY";
                        break;
                    case "week":
                        dateFilter = "NgayBan >= DATEADD(day, -7, GETDATE())";
                        title = "DOANH THU 7 NGÀY QUA";
                        break;
                    case "month":
                        dateFilter = "MONTH(NgayBan) = MONTH(GETDATE()) AND YEAR(NgayBan) = YEAR(GETDATE())";
                        title = "DOANH THU THÁNG NÀY";
                        break;
                    case "year":
                        dateFilter = "YEAR(NgayBan) = YEAR(GETDATE())";
                        title = "DOANH THU NĂM NAY";
                        break;
                }

                lblRevLabel.Text = title;

                object total = DbHelper.ExecuteScalar($"SELECT SUM(TongTien) FROM HoaDon WHERE {dateFilter}", null);
                lblRevValue.Text = (total != DBNull.Value && total != null) ? Convert.ToDecimal(total).ToString("N0") + " đ" : "0 đ";

                string queryHistory = $@"
                    SELECT 
                        h.MaHoaDon AS [Mã HĐ], 
                        h.NgayBan AS [Ngày bán], 
                        u.TenDangNhap AS [Người bán], 
                        h.TongTien AS [Tổng tiền]
                    FROM HoaDon h
                    JOIN NguoiDung u ON h.MaNguoiDung = u.MaNguoiDung
                    WHERE {dateFilter}
                    ORDER BY h.NgayBan DESC";
                
                dgvHistory.DataSource = DbHelper.ExecuteQuery(queryHistory, null);
                
                if (dgvHistory.Columns["Tổng tiền"] != null)
                    dgvHistory.Columns["Tổng tiền"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
