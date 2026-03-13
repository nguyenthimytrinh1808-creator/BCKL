namespace PhanMemBanHang.Forms
{
    partial class FrmAddEditProduct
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

        private void InitializeComponent()
        {
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblStock = new System.Windows.Forms.Label();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBarcode
            // 
            this.lblBarcode.Location = new System.Drawing.Point(30, 30);
            this.lblBarcode.Size = new System.Drawing.Size(100, 20);
            this.lblBarcode.Text = "Mã vạch:";
            // 
            // txtBarcode
            // 
            this.txtBarcode.Location = new System.Drawing.Point(140, 27);
            this.txtBarcode.Size = new System.Drawing.Size(200, 26);
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(30, 70);
            this.lblName.Size = new System.Drawing.Size(100, 20);
            this.lblName.Text = "Tên SP:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(140, 67);
            this.txtName.Size = new System.Drawing.Size(200, 26);
            // 
            // lblUnit
            // 
            this.lblUnit.Location = new System.Drawing.Point(30, 110);
            this.lblUnit.Size = new System.Drawing.Size(100, 20);
            this.lblUnit.Text = "Đơn vị:";
            // 
            // txtUnit
            // 
            this.txtUnit.Location = new System.Drawing.Point(140, 107);
            this.txtUnit.Size = new System.Drawing.Size(200, 26);
            // 
            // lblPrice
            // 
            this.lblPrice.Location = new System.Drawing.Point(30, 150);
            this.lblPrice.Size = new System.Drawing.Size(100, 20);
            this.lblPrice.Text = "Giá bán:";
            // 
            // numPrice
            // 
            this.numPrice.Location = new System.Drawing.Point(140, 147);
            this.numPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numPrice.Size = new System.Drawing.Size(200, 26);
            // 
            // lblStock
            // 
            this.lblStock.Location = new System.Drawing.Point(30, 190);
            this.lblStock.Size = new System.Drawing.Size(100, 20);
            this.lblStock.Text = "Tồn kho:";
            // 
            // numStock
            // 
            this.numStock.Location = new System.Drawing.Point(140, 187);
            this.numStock.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numStock.Size = new System.Drawing.Size(200, 26);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(140, 240);
            this.btnSave.Size = new System.Drawing.Size(90, 40);
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(250, 240);
            this.btnCancel.Size = new System.Drawing.Size(90, 40);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.Click += (s, e) => this.Close();
            // 
            // FrmAddEditProduct
            // 
            this.ClientSize = new System.Drawing.Size(380, 310);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.numStock);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtUnit);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtBarcode);
            this.Controls.Add(this.lblBarcode);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
