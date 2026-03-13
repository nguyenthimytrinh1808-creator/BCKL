using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PhanMemBanHang.Helpers;

namespace PhanMemBanHang.Forms
{
    public partial class FrmOverview : Form
    {
        public FrmOverview()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Total revenue today
                object revenue = DbHelper.ExecuteScalar("SELECT SUM(TongTien) FROM HoaDon WHERE CAST(NgayBan AS DATE) = CAST(GETDATE() AS DATE)", null);
                lblCard1Value.Text = (revenue != DBNull.Value && revenue != null) ? Convert.ToDecimal(revenue).ToString("N0") + " đ" : "0 đ";

                // Count sales today
                object salesCount = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM HoaDon WHERE CAST(NgayBan AS DATE) = CAST(GETDATE() AS DATE)", null);
                lblCard2Value.Text = salesCount?.ToString() ?? "0";

                // Total items sold today
                object itemsSold = DbHelper.ExecuteScalar("SELECT SUM(SoLuong) FROM ChiTietHoaDon c JOIN HoaDon h ON c.MaHoaDon = h.MaHoaDon WHERE CAST(h.NgayBan AS DATE) = CAST(GETDATE() AS DATE)", null);
                lblCard3Value.Text = itemsSold?.ToString() ?? "0";

                // Low stock alert
                object lowStock = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM SanPham WHERE SoLuongTon < 10", null);
                lblCard4Value.Text = lowStock?.ToString() ?? "0";
            }
            catch { /* Silent fail for mock consistency */ }
        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle, Color.FromArgb(230, 230, 230), ButtonBorderStyle.Solid);
        }

        private void pnlCard1Chart_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Pen pen = new Pen(Color.FromArgb(0, 150, 255), 2);
            Point[] points = {
                new Point(0, 40), new Point(30, 35), new Point(60, 42),
                new Point(90, 20), new Point(120, 30), new Point(150, 10), new Point(190, 25)
            };
            e.Graphics.DrawCurve(pen, points);
        }

        private void pnlMainChart_Paint(object sender, PaintEventArgs e)
        {
            int margin = 40;
            int barWidth = 30;
            int spacing = 20;
            int maxHeight = pnlMainChart.Height - 100;
            int[] values = { 60, 80, 50, 40, 70, 95, 85 };
            string[] labels = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            for (int i = 0; i < values.Length; i++)
            {
                int h = (values[i] * maxHeight) / 100;
                Rectangle rect = new Rectangle(margin + i * (barWidth + spacing), pnlMainChart.Height - 60 - h, barWidth, h);
                
                System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(rect, Color.FromArgb(0, 204, 255), Color.FromArgb(102, 102, 255), 90F);
                e.Graphics.FillRectangle(brush, rect);
                
                TextRenderer.DrawText(e.Graphics, labels[i], this.Font, new Rectangle(rect.X, pnlMainChart.Height - 45, barWidth, 20), Color.Gray, TextFormatFlags.HorizontalCenter);
            }
        }

        private void FrmOverview_Load(object sender, EventArgs e)
        {

        }
    }
}
