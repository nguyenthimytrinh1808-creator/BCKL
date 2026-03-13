namespace PhanMemBanHang.Forms
{
    partial class FrmOverview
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
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.pnlCard1Chart = new System.Windows.Forms.Panel();
            this.lblCard1Value = new System.Windows.Forms.Label();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblCard2Trend = new System.Windows.Forms.Label();
            this.lblCard2Icon = new System.Windows.Forms.Label();
            this.lblCard2Value = new System.Windows.Forms.Label();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblCard3Trend = new System.Windows.Forms.Label();
            this.lblCard3Icon = new System.Windows.Forms.Label();
            this.lblCard3Value = new System.Windows.Forms.Label();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblCard4Trend = new System.Windows.Forms.Label();
            this.lblCard4Icon = new System.Windows.Forms.Label();
            this.lblCard4Value = new System.Windows.Forms.Label();
            this.lblCard4Title = new System.Windows.Forms.Label();
            this.pnlMainChart = new System.Windows.Forms.Panel();
            this.lblMainChartTitle = new System.Windows.Forms.Label();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlMainChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Controls.Add(this.pnlCard1Chart);
            this.pnlCard1.Controls.Add(this.lblCard1Value);
            this.pnlCard1.Controls.Add(this.lblCard1Title);
            this.pnlCard1.Location = new System.Drawing.Point(40, 25);
            this.pnlCard1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(307, 222);
            this.pnlCard1.TabIndex = 0;
            this.pnlCard1.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // pnlCard1Chart
            // 
            this.pnlCard1Chart.Location = new System.Drawing.Point(27, 105);
            this.pnlCard1Chart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCard1Chart.Name = "pnlCard1Chart";
            this.pnlCard1Chart.Size = new System.Drawing.Size(253, 62);
            this.pnlCard1Chart.TabIndex = 3;
            this.pnlCard1Chart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard1Chart_Paint);
            // 
            // lblCard1Value
            // 
            this.lblCard1Value.AutoSize = true;
            this.lblCard1Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCard1Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(25)))), ((int)(((byte)(51)))));
            this.lblCard1Value.Location = new System.Drawing.Point(24, 55);
            this.lblCard1Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard1Value.Name = "lblCard1Value";
            this.lblCard1Value.Size = new System.Drawing.Size(0, 41);
            this.lblCard1Value.TabIndex = 1;
            // 
            // lblCard1Title
            // 
            this.lblCard1Title.AutoSize = true;
            this.lblCard1Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCard1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblCard1Title.Location = new System.Drawing.Point(27, 25);
            this.lblCard1Title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard1Title.Name = "lblCard1Title";
            this.lblCard1Title.Size = new System.Drawing.Size(147, 20);
            this.lblCard1Title.TabIndex = 0;
            this.lblCard1Title.Text = "TỔNG DOANH THU";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Controls.Add(this.lblCard2Trend);
            this.pnlCard2.Controls.Add(this.lblCard2Icon);
            this.pnlCard2.Controls.Add(this.lblCard2Value);
            this.pnlCard2.Controls.Add(this.lblCard2Title);
            this.pnlCard2.Location = new System.Drawing.Point(373, 25);
            this.pnlCard2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(187, 222);
            this.pnlCard2.TabIndex = 1;
            this.pnlCard2.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // lblCard2Trend
            // 
            this.lblCard2Trend.AutoSize = true;
            this.lblCard2Trend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCard2Trend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.lblCard2Trend.Location = new System.Drawing.Point(24, 178);
            this.lblCard2Trend.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard2Trend.Name = "lblCard2Trend";
            this.lblCard2Trend.Size = new System.Drawing.Size(0, 20);
            this.lblCard2Trend.TabIndex = 3;
            // 
            // lblCard2Icon
            // 
            this.lblCard2Icon.Font = new System.Drawing.Font("Segoe UI", 24F);
            this.lblCard2Icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.lblCard2Icon.Location = new System.Drawing.Point(20, 105);
            this.lblCard2Icon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard2Icon.Name = "lblCard2Icon";
            this.lblCard2Icon.Size = new System.Drawing.Size(67, 62);
            this.lblCard2Icon.TabIndex = 2;
            this.lblCard2Icon.Text = "🛒";
            // 
            // lblCard2Value
            // 
            this.lblCard2Value.AutoSize = true;
            this.lblCard2Value.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCard2Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(25)))), ((int)(((byte)(51)))));
            this.lblCard2Value.Location = new System.Drawing.Point(17, 49);
            this.lblCard2Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard2Value.Name = "lblCard2Value";
            this.lblCard2Value.Size = new System.Drawing.Size(0, 50);
            this.lblCard2Value.TabIndex = 1;
            // 
            // lblCard2Title
            // 
            this.lblCard2Title.AutoSize = true;
            this.lblCard2Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCard2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblCard2Title.Location = new System.Drawing.Point(24, 25);
            this.lblCard2Title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard2Title.Name = "lblCard2Title";
            this.lblCard2Title.Size = new System.Drawing.Size(140, 20);
            this.lblCard2Title.TabIndex = 0;
            this.lblCard2Title.Text = "TỔNG ĐƠN HÀNG";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Controls.Add(this.lblCard3Trend);
            this.pnlCard3.Controls.Add(this.lblCard3Icon);
            this.pnlCard3.Controls.Add(this.lblCard3Value);
            this.pnlCard3.Controls.Add(this.lblCard3Title);
            this.pnlCard3.Location = new System.Drawing.Point(587, 25);
            this.pnlCard3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(187, 222);
            this.pnlCard3.TabIndex = 2;
            this.pnlCard3.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // lblCard3Trend
            // 
            this.lblCard3Trend.AutoSize = true;
            this.lblCard3Trend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCard3Trend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblCard3Trend.Location = new System.Drawing.Point(24, 178);
            this.lblCard3Trend.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard3Trend.Name = "lblCard3Trend";
            this.lblCard3Trend.Size = new System.Drawing.Size(0, 20);
            this.lblCard3Trend.TabIndex = 3;
            // 
            // lblCard3Icon
            // 
            this.lblCard3Icon.Font = new System.Drawing.Font("Segoe UI", 24F);
            this.lblCard3Icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.lblCard3Icon.Location = new System.Drawing.Point(20, 105);
            this.lblCard3Icon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard3Icon.Name = "lblCard3Icon";
            this.lblCard3Icon.Size = new System.Drawing.Size(67, 62);
            this.lblCard3Icon.TabIndex = 2;
            this.lblCard3Icon.Text = "📦";
            // 
            // lblCard3Value
            // 
            this.lblCard3Value.AutoSize = true;
            this.lblCard3Value.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCard3Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(25)))), ((int)(((byte)(51)))));
            this.lblCard3Value.Location = new System.Drawing.Point(17, 49);
            this.lblCard3Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard3Value.Name = "lblCard3Value";
            this.lblCard3Value.Size = new System.Drawing.Size(0, 50);
            this.lblCard3Value.TabIndex = 1;
            // 
            // lblCard3Title
            // 
            this.lblCard3Title.AutoSize = true;
            this.lblCard3Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCard3Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblCard3Title.Location = new System.Drawing.Point(24, 25);
            this.lblCard3Title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard3Title.Name = "lblCard3Title";
            this.lblCard3Title.Size = new System.Drawing.Size(152, 20);
            this.lblCard3Title.TabIndex = 0;
            this.lblCard3Title.Text = "SẢN PHẨM ĐÃ BÁN";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Controls.Add(this.lblCard4Trend);
            this.pnlCard4.Controls.Add(this.lblCard4Icon);
            this.pnlCard4.Controls.Add(this.lblCard4Value);
            this.pnlCard4.Controls.Add(this.lblCard4Title);
            this.pnlCard4.Location = new System.Drawing.Point(801, 25);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(187, 222);
            this.pnlCard4.TabIndex = 3;
            this.pnlCard4.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // lblCard4Trend
            // 
            this.lblCard4Trend.AutoSize = true;
            this.lblCard4Trend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCard4Trend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.lblCard4Trend.Location = new System.Drawing.Point(24, 178);
            this.lblCard4Trend.Name = "lblCard4Trend";
            this.lblCard4Trend.Size = new System.Drawing.Size(100, 20);
            this.lblCard4Trend.Text = "Cần nhập thêm";
            // 
            // lblCard4Icon
            // 
            this.lblCard4Icon.Font = new System.Drawing.Font("Segoe UI", 24F);
            this.lblCard4Icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.lblCard4Icon.Location = new System.Drawing.Point(20, 105);
            this.lblCard4Icon.Name = "lblCard4Icon";
            this.lblCard4Icon.Size = new System.Drawing.Size(67, 62);
            this.lblCard4Icon.Text = "⚠️";
            // 
            // lblCard4Value
            // 
            this.lblCard4Value.AutoSize = true;
            this.lblCard4Value.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCard4Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(25)))), ((int)(((byte)(51)))));
            this.lblCard4Value.Location = new System.Drawing.Point(17, 49);
            this.lblCard4Value.Name = "lblCard4Value";
            this.lblCard4Value.Size = new System.Drawing.Size(43, 50);
            this.lblCard4Value.Text = "0";
            // 
            // lblCard4Title
            // 
            this.lblCard4Title.AutoSize = true;
            this.lblCard4Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCard4Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblCard4Title.Location = new System.Drawing.Point(24, 25);
            this.lblCard4Title.Name = "lblCard4Title";
            this.lblCard4Title.Size = new System.Drawing.Size(130, 20);
            this.lblCard4Title.Text = "SẮP HẾT HÀNG";
            // 
            // pnlMainChart
            // 
            this.pnlMainChart.BackColor = System.Drawing.Color.White;
            this.pnlMainChart.Controls.Add(this.lblMainChartTitle);
            this.pnlMainChart.Location = new System.Drawing.Point(40, 271);
            this.pnlMainChart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMainChart.Name = "pnlMainChart";
            this.pnlMainChart.Size = new System.Drawing.Size(947, 505);
            this.pnlMainChart.TabIndex = 4;
            this.pnlMainChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMainChart_Paint);
            // 
            // lblMainChartTitle
            // 
            this.lblMainChartTitle.AutoSize = true;
            this.lblMainChartTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMainChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblMainChartTitle.Location = new System.Drawing.Point(27, 25);
            this.lblMainChartTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMainChartTitle.Name = "lblMainChartTitle";
            this.lblMainChartTitle.Size = new System.Drawing.Size(220, 23);
            this.lblMainChartTitle.TabIndex = 0;
            this.lblMainChartTitle.Text = "DOANH THU HÀNG NGÀY";
            // 
            // FrmOverview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1387, 812);
            this.Controls.Add(this.pnlCard4);
            this.Controls.Add(this.pnlMainChart);
            this.Controls.Add(this.pnlCard3);
            this.Controls.Add(this.pnlCard2);
            this.Controls.Add(this.pnlCard1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmOverview";
            this.Text = "Tổng quan";
            this.Load += new System.EventHandler(this.FrmOverview_Load);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlMainChart.ResumeLayout(false);
            this.pnlMainChart.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard1Value;
        private System.Windows.Forms.Panel pnlCard1Chart;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblCard2Value;
        private System.Windows.Forms.Label lblCard2Icon;
        private System.Windows.Forms.Label lblCard2Trend;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblCard3Value;
        private System.Windows.Forms.Label lblCard3Icon;
        private System.Windows.Forms.Label lblCard3Trend;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblCard4Title;
        private System.Windows.Forms.Label lblCard4Value;
        private System.Windows.Forms.Label lblCard4Icon;
        private System.Windows.Forms.Label lblCard4Trend;
        private System.Windows.Forms.Panel pnlMainChart;
        private System.Windows.Forms.Label lblMainChartTitle;
    }
}
