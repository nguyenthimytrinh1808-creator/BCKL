namespace PhanMemBanHang.Forms
{
    partial class FrmPOS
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.pnlScannerCard = new System.Windows.Forms.Panel();
            this.lblScannerTip = new System.Windows.Forms.Label();
            this.lblScannerHint = new System.Windows.Forms.Label();
            this.pnlBarcodeBorder = new System.Windows.Forms.Panel();
            this.lblBarcodeIcon = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblScannerTitle = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlCartCard = new System.Windows.Forms.Panel();
            this.pnlTotalFooter = new System.Windows.Forms.Panel();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlScannerCard.SuspendLayout();
            this.pnlBarcodeBorder.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlCartCard.SuspendLayout();
            this.pnlTotalFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1387, 123);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(43, 74);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(531, 23);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Quét mã vạch hoặc nhập thủ công để thêm sản phẩm vào giỏ hàng";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(25)))), ((int)(((byte)(51)))));
            this.lblTitle.Location = new System.Drawing.Point(40, 25);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(274, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Bán Hàng - POS";
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.btnCheckout);
            this.pnlLeft.Controls.Add(this.pnlScannerCard);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 123);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(600, 689);
            this.pnlLeft.TabIndex = 1;
            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(212)))));
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(40, 271);
            this.btnCheckout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(520, 74);
            this.btnCheckout.TabIndex = 1;
            this.btnCheckout.Text = "   💳  Thanh Toán";
            this.btnCheckout.UseVisualStyleBackColor = false;
            // 
            // pnlScannerCard
            // 
            this.pnlScannerCard.BackColor = System.Drawing.Color.White;
            this.pnlScannerCard.Controls.Add(this.lblScannerTip);
            this.pnlScannerCard.Controls.Add(this.lblScannerHint);
            this.pnlScannerCard.Controls.Add(this.pnlBarcodeBorder);
            this.pnlScannerCard.Controls.Add(this.lblScannerTitle);
            this.pnlScannerCard.Location = new System.Drawing.Point(40, 25);
            this.pnlScannerCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlScannerCard.Name = "pnlScannerCard";
            this.pnlScannerCard.Size = new System.Drawing.Size(520, 222);
            this.pnlScannerCard.TabIndex = 0;
            this.pnlScannerCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // lblScannerTip
            // 
            this.lblScannerTip.AutoSize = true;
            this.lblScannerTip.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblScannerTip.ForeColor = System.Drawing.Color.Orange;
            this.lblScannerTip.Location = new System.Drawing.Point(27, 166);
            this.lblScannerTip.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScannerTip.Name = "lblScannerTip";
            this.lblScannerTip.Size = new System.Drawing.Size(449, 19);
            this.lblScannerTip.TabIndex = 3;
            this.lblScannerTip.Text = "💡 Tip: Sử dụng máy quét mã vạch (USB/Bluetooth) để quét nhanh hơn";
            // 
            // lblScannerHint
            // 
            this.lblScannerHint.AutoSize = true;
            this.lblScannerHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblScannerHint.ForeColor = System.Drawing.Color.Gray;
            this.lblScannerHint.Location = new System.Drawing.Point(27, 135);
            this.lblScannerHint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScannerHint.Name = "lblScannerHint";
            this.lblScannerHint.Size = new System.Drawing.Size(201, 19);
            this.lblScannerHint.TabIndex = 2;
            this.lblScannerHint.Text = "Quét mã vạch hoặc nhập 13 số";
            // 
            // pnlBarcodeBorder
            // 
            this.pnlBarcodeBorder.BackColor = System.Drawing.Color.White;
            this.pnlBarcodeBorder.Controls.Add(this.lblBarcodeIcon);
            this.pnlBarcodeBorder.Controls.Add(this.txtBarcode);
            this.pnlBarcodeBorder.Location = new System.Drawing.Point(27, 68);
            this.pnlBarcodeBorder.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBarcodeBorder.Name = "pnlBarcodeBorder";
            this.pnlBarcodeBorder.Size = new System.Drawing.Size(467, 55);
            this.pnlBarcodeBorder.TabIndex = 1;
            this.pnlBarcodeBorder.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInput_Paint);
            // 
            // lblBarcodeIcon
            // 
            this.lblBarcodeIcon.AutoSize = true;
            this.lblBarcodeIcon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblBarcodeIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.lblBarcodeIcon.Location = new System.Drawing.Point(13, 12);
            this.lblBarcodeIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBarcodeIcon.Name = "lblBarcodeIcon";
            this.lblBarcodeIcon.Size = new System.Drawing.Size(47, 32);
            this.lblBarcodeIcon.TabIndex = 1;
            this.lblBarcodeIcon.Text = "📷";
            // 
            // txtBarcode
            // 
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBarcode.ForeColor = System.Drawing.Color.Gray;
            this.txtBarcode.Location = new System.Drawing.Point(67, 15);
            this.txtBarcode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(373, 25);
            this.txtBarcode.TabIndex = 0;
            this.txtBarcode.Text = "Quét hoặc nhập mã vạch (13 số)";
            // 
            // lblScannerTitle
            // 
            this.lblScannerTitle.AutoSize = true;
            this.lblScannerTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblScannerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblScannerTitle.Location = new System.Drawing.Point(27, 25);
            this.lblScannerTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScannerTitle.Name = "lblScannerTitle";
            this.lblScannerTitle.Size = new System.Drawing.Size(122, 23);
            this.lblScannerTitle.TabIndex = 0;
            this.lblScannerTitle.Text = "Quét Mã Vạch";
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.pnlCartCard);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(600, 123);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(787, 689);
            this.pnlRight.TabIndex = 2;
            // 
            // pnlCartCard
            // 
            this.pnlCartCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCartCard.BackColor = System.Drawing.Color.White;
            this.pnlCartCard.Controls.Add(this.pnlTotalFooter);
            this.pnlCartCard.Controls.Add(this.dgvCart);
            this.pnlCartCard.Controls.Add(this.lblCartTitle);
            this.pnlCartCard.Location = new System.Drawing.Point(13, 25);
            this.pnlCartCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCartCard.Name = "pnlCartCard";
            this.pnlCartCard.Size = new System.Drawing.Size(733, 628);
            this.pnlCartCard.TabIndex = 0;
            this.pnlCartCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // pnlTotalFooter
            // 
            this.pnlTotalFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.pnlTotalFooter.Controls.Add(this.lblTotalValue);
            this.pnlTotalFooter.Controls.Add(this.lblTotalText);
            this.pnlTotalFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotalFooter.Location = new System.Drawing.Point(0, 554);
            this.pnlTotalFooter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTotalFooter.Name = "pnlTotalFooter";
            this.pnlTotalFooter.Size = new System.Drawing.Size(733, 74);
            this.pnlTotalFooter.TabIndex = 2;
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.White;
            this.lblTotalValue.Location = new System.Drawing.Point(400, 16);
            this.lblTotalValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(307, 39);
            this.lblTotalValue.TabIndex = 1;
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalText
            // 
            this.lblTotalText.AutoSize = true;
            this.lblTotalText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalText.ForeColor = System.Drawing.Color.White;
            this.lblTotalText.Location = new System.Drawing.Point(27, 22);
            this.lblTotalText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(150, 32);
            this.lblTotalText.TabIndex = 0;
            this.lblTotalText.Text = "TỔNG TIỀN:";
            // 
            // dgvCart
            // 
            this.dgvCart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Location = new System.Drawing.Point(13, 62);
            this.dgvCart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.Size = new System.Drawing.Size(707, 480);
            this.dgvCart.TabIndex = 1;
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.AutoSize = true;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblCartTitle.Location = new System.Drawing.Point(27, 25);
            this.lblCartTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(90, 23);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "Giỏ Hàng ";
            // 
            // FrmPOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1387, 812);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmPOS";
            this.Text = "Bán hàng";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlScannerCard.ResumeLayout(false);
            this.pnlScannerCard.PerformLayout();
            this.pnlBarcodeBorder.ResumeLayout(false);
            this.pnlBarcodeBorder.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlCartCard.ResumeLayout(false);
            this.pnlCartCard.PerformLayout();
            this.pnlTotalFooter.ResumeLayout(false);
            this.pnlTotalFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlScannerCard;
        private System.Windows.Forms.Label lblScannerTitle;
        private System.Windows.Forms.Panel pnlBarcodeBorder;
        private System.Windows.Forms.Label lblBarcodeIcon;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblScannerHint;
        private System.Windows.Forms.Label lblScannerTip;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlCartCard;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel pnlTotalFooter;
        private System.Windows.Forms.Label lblTotalText;
        private System.Windows.Forms.Label lblTotalValue;
    }
}
