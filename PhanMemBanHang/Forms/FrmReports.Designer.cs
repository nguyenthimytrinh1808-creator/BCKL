namespace PhanMemBanHang.Forms
{
    partial class FrmReports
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
            this.pnlRevenueCard = new System.Windows.Forms.Panel();
            this.lblRevValue = new System.Windows.Forms.Label();
            this.lblRevLabel = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.pnlRevenueCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlRevenueCard
            // 
            this.pnlRevenueCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.pnlRevenueCard.Controls.Add(this.lblRevValue);
            this.pnlRevenueCard.Controls.Add(this.lblRevLabel);
            this.pnlRevenueCard.Location = new System.Drawing.Point(40, 37);
            this.pnlRevenueCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRevenueCard.Name = "pnlRevenueCard";
            this.pnlRevenueCard.Size = new System.Drawing.Size(667, 123);
            this.pnlRevenueCard.TabIndex = 0;
            // 
            // lblRevValue
            // 
            this.lblRevValue.AutoSize = true;
            this.lblRevValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblRevValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.lblRevValue.Location = new System.Drawing.Point(27, 49);
            this.lblRevValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRevValue.Name = "lblRevValue";
            this.lblRevValue.Size = new System.Drawing.Size(65, 60);
            this.lblRevValue.TabIndex = 1;
            this.lblRevValue.Text = " đ";
            // 
            // lblRevLabel
            // 
            this.lblRevLabel.AutoSize = true;
            this.lblRevLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRevLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(25)))), ((int)(((byte)(126)))));
            this.lblRevLabel.Location = new System.Drawing.Point(27, 25);
            this.lblRevLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRevLabel.Name = "lblRevLabel";
            this.lblRevLabel.Size = new System.Drawing.Size(224, 25);
            this.lblRevLabel.TabIndex = 0;
            this.lblRevLabel.Text = "DOANH THU HÔM NAY";
            // 
            // dgvHistory
            // 
            this.dgvHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Location = new System.Drawing.Point(40, 222);
            this.dgvHistory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.RowHeadersWidth = 51;
            this.dgvHistory.Size = new System.Drawing.Size(1333, 554);
            this.dgvHistory.TabIndex = 1;
            // 
            // lblHistoryTitle
            // 
            this.lblHistoryTitle.AutoSize = true;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(25)))), ((int)(((byte)(103)))));
            this.lblHistoryTitle.Location = new System.Drawing.Point(40, 185);
            this.lblHistoryTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Size = new System.Drawing.Size(302, 32);
            this.lblHistoryTitle.TabIndex = 2;
            this.lblHistoryTitle.Text = "Lịch sử bán hàng & Chi tiết";
            // 
            // FrmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1413, 812);
            this.Controls.Add(this.lblHistoryTitle);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.pnlRevenueCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmReports";
            this.Text = "Báo cáo";
            this.pnlRevenueCard.ResumeLayout(false);
            this.pnlRevenueCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlRevenueCard;
        private System.Windows.Forms.Label lblRevLabel;
        private System.Windows.Forms.Label lblRevValue;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblHistoryTitle;
    }
}
