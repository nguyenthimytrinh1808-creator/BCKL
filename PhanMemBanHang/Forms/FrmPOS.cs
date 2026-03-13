using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using PhanMemBanHang.Helpers;
using PhanMemBanHang.Models;
using PhanMemBanHang.Services;

namespace PhanMemBanHang.Forms
{
    public partial class FrmPOS : Form
    {
        // --- Cart data ---
        private DataTable cartTable;
        // Last invoice info for printing
        private Invoice _lastInvoice;

        public FrmPOS()
        {
            InitializeComponent();
            SetupCart();
            SetupEvents();
        }

        // ─────────────────────────────────────────────
        // SETUP
        // ─────────────────────────────────────────────
        private void SetupCart()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("MaVach",     typeof(string));
            cartTable.Columns.Add("TenSanPham", typeof(string));
            cartTable.Columns.Add("DonGia",     typeof(decimal));
            cartTable.Columns.Add("SoLuong",    typeof(int));
            cartTable.Columns.Add("TonKho",     typeof(int));   // track stock for validation
            // Computed column
            cartTable.Columns.Add("ThanhTien",  typeof(decimal), "DonGia * SoLuong");

            dgvCart.DataSource = cartTable;

            // Hide helper column
            dgvCart.Columns["MaVach"].Visible  = false;
            dgvCart.Columns["TonKho"].Visible  = false;

            dgvCart.Columns["TenSanPham"].HeaderText  = "Sản Phẩm";
            dgvCart.Columns["DonGia"].HeaderText       = "Đơn Giá";
            dgvCart.Columns["SoLuong"].HeaderText      = "Số Lượng";
            dgvCart.Columns["ThanhTien"].HeaderText    = "Thành Tiền";

            dgvCart.Columns["DonGia"].DefaultCellStyle.Format    = "N0";
            dgvCart.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            dgvCart.Columns["TenSanPham"].Width  = 220;
            dgvCart.Columns["DonGia"].Width      = 120;
            dgvCart.Columns["SoLuong"].Width     = 90;
            dgvCart.Columns["ThanhTien"].Width   = 130;

            // ── Action buttons ─────────────────
            // Minus button
            var colMinus = new DataGridViewButtonColumn
            {
                Name       = "btnMinus",
                HeaderText = "",
                Text       = "−",
                UseColumnTextForButtonValue = true,
                Width      = 40,
                FlatStyle  = FlatStyle.Flat
            };
            dgvCart.Columns.Add(colMinus);

            // Plus button
            var colPlus = new DataGridViewButtonColumn
            {
                Name       = "btnPlus",
                HeaderText = "",
                Text       = "+",
                UseColumnTextForButtonValue = true,
                Width      = 40,
                FlatStyle  = FlatStyle.Flat
            };
            dgvCart.Columns.Add(colPlus);

            // Delete button
            var colDel = new DataGridViewButtonColumn
            {
                Name       = "btnDelete",
                HeaderText = "",
                Text       = "🗑",
                UseColumnTextForButtonValue = true,
                Width      = 45,
                FlatStyle  = FlatStyle.Flat
            };
            dgvCart.Columns.Add(colDel);

            // Grid appearance
            dgvCart.AutoSizeColumnsMode           = DataGridViewAutoSizeColumnsMode.None;
            dgvCart.ReadOnly                      = true;
            dgvCart.AllowUserToAddRows            = false;
            dgvCart.AllowUserToDeleteRows         = false;
            dgvCart.AllowUserToResizeRows         = false;
            dgvCart.RowHeadersVisible             = false;
            dgvCart.SelectionMode                 = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.EnableHeadersVisualStyles     = false;
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 252);
            dgvCart.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvCart.RowTemplate.Height            = 44;
            dgvCart.DefaultCellStyle.Font         = new Font("Segoe UI", 10);
            dgvCart.DefaultCellStyle.SelectionBackColor     = Color.FromArgb(230, 242, 255);
            dgvCart.DefaultCellStyle.SelectionForeColor     = Color.Black;

            // Row numbers / barcode in subtitle
            dgvCart.CellFormatting += DgvCart_CellFormatting;

            UpdateTotal();
        }

        private void SetupEvents()
        {
            // Barcode enter key
            txtBarcode.KeyDown += TxtBarcode_KeyDown;
            txtBarcode.Enter   += (s, e) => { if (txtBarcode.ForeColor == Color.Gray) { txtBarcode.Text = ""; txtBarcode.ForeColor = Color.Black; } };
            txtBarcode.Leave   += (s, e) => { if (string.IsNullOrWhiteSpace(txtBarcode.Text)) { txtBarcode.Text = "Quét hoặc nhập mã vạch (13 số)"; txtBarcode.ForeColor = Color.Gray; } };

            // Checkout button
            btnCheckout.Click += BtnCheckout_Click;

            // Grid cell click (buttons)
            dgvCart.CellClick       += DgvCart_CellClick;
            dgvCart.CellPainting    += DgvCart_CellPainting;

            // Cart changed → update total
            cartTable.RowChanged   += (s, e) => UpdateTotal();
            cartTable.RowDeleted   += (s, e) => UpdateTotal();
        }

        // ─────────────────────────────────────────────
        // BARCODE SCAN
        // ─────────────────────────────────────────────
        private void TxtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode) || barcode == "Quét hoặc nhập mã vạch (13 số)") return;

            try
            {
                DataTable dt = DbHelper.ExecuteQuery(
                    "SELECT TenSanPham, GiaBan, SoLuongTon FROM SanPham WHERE MaVach = @vach",
                    new SqlParameter[] { new SqlParameter("@vach", barcode) });

                if (dt.Rows.Count == 0)
                {
                    ShowToast("❌ Không tìm thấy sản phẩm!", Color.OrangeRed);
                    return;
                }

                DataRow p   = dt.Rows[0];
                string  ten = p["TenSanPham"].ToString();
                decimal gia = Convert.ToDecimal(p["GiaBan"]);
                int     ton = Convert.ToInt32(p["SoLuongTon"]);

                // Check if already in cart
                DataRow[] existing = cartTable.Select($"MaVach = '{barcode}'");
                if (existing.Length > 0)
                {
                    int curQty = (int)existing[0]["SoLuong"];
                    if (curQty >= ton)
                    {
                        ShowToast($"⚠️ Chỉ còn {ton} sản phẩm trong kho!", Color.OrangeRed);
                        return;
                    }
                    existing[0]["SoLuong"] = curQty + 1;
                }
                else
                {
                    if (ton <= 0)
                    {
                        ShowToast("⚠️ Sản phẩm hết hàng!", Color.OrangeRed);
                        return;
                    }
                    cartTable.Rows.Add(barcode, ten, gia, 1, ton);
                }

                UpdateCartTitle();
                ShowToast($"✅ Đã thêm {ten}", Color.FromArgb(34, 139, 34));
            }
            catch (Exception ex)
            {
                ShowToast("Lỗi CSDL: " + ex.Message, Color.OrangeRed);
            }

            txtBarcode.Clear();
            txtBarcode.Focus();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        // ─────────────────────────────────────────────
        // CART GRID ACTIONS  (+/-/🗑)
        // ─────────────────────────────────────────────
        private void DgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = dgvCart.Columns[e.ColumnIndex].Name;
            DataRow row    = cartTable.Rows[e.RowIndex];

            if (colName == "btnMinus")
            {
                int qty = (int)row["SoLuong"];
                if (qty <= 1) cartTable.Rows.Remove(row);
                else          row["SoLuong"] = qty - 1;
            }
            else if (colName == "btnPlus")
            {
                int qty = (int)row["SoLuong"];
                int ton = (int)row["TonKho"];
                if (qty >= ton)
                    ShowToast($"⚠️ Chỉ còn {ton} trong kho!", Color.OrangeRed);
                else
                    row["SoLuong"] = qty + 1;
            }
            else if (colName == "btnDelete")
            {
                cartTable.Rows.Remove(row);
            }

            UpdateCartTitle();
        }

        private void DgvCart_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string col = e.ColumnIndex >= 0 ? dgvCart.Columns[e.ColumnIndex].Name : "";

            if (col == "btnMinus" || col == "btnPlus" || col == "btnDelete")
            {
                e.PaintBackground(e.ClipBounds, true);
                Color bg = col == "btnDelete"
                    ? Color.FromArgb(255, 235, 235)
                    : Color.FromArgb(230, 242, 255);
                Color fg = col == "btnDelete" ? Color.Crimson : Color.FromArgb(0, 100, 200);

                using (SolidBrush b = new SolidBrush(bg))
                    e.Graphics.FillRectangle(b, e.CellBounds);

                TextRenderer.DrawText(e.Graphics, e.FormattedValue?.ToString(), new Font("Segoe UI Emoji", 11),
                    e.CellBounds, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Handled = true;
            }
        }

        private void DgvCart_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
        }

        // ─────────────────────────────────────────────
        // CHECKOUT
        // ─────────────────────────────────────────────
        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total = GetTotal();
            var confirm = MessageBox.Show(
                $"Xác nhận thanh toán?\n\nTổng tiền: {total:N0} đ",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            // Build invoice
            var invoice = new Invoice
            {
                MaNguoiDung = Program.CurrentUser?.MaNguoiDung ?? 1,
                TongTien    = total,
                NgayBan     = DateTime.Now
            };

            foreach (DataRow row in cartTable.Rows)
            {
                invoice.Details.Add(new InvoiceDetail
                {
                    MaVach      = row["MaVach"].ToString(),
                    TenSanPham  = row["TenSanPham"].ToString(),
                    SoLuong     = (int)row["SoLuong"],
                    DonGia      = (decimal)row["DonGia"]
                });
            }

            var svc = new TransactionService();
            if (!svc.CreateInvoice(invoice))
            {
                MessageBox.Show("Thanh toán thất bại! Vui lòng kiểm tra kho.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _lastInvoice = invoice;
            MessageBox.Show("✅ Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Offer to print
            var printOpt = MessageBox.Show("Bạn có muốn in hóa đơn không?", "In hóa đơn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (printOpt == DialogResult.Yes)
                PrintInvoice(_lastInvoice);

            // Clear cart
            cartTable.Clear();
            UpdateCartTitle();
        }

        // ─────────────────────────────────────────────
        // INVOICE PRINTING
        // ─────────────────────────────────────────────
        private void PrintInvoice(Invoice inv)
        {
            PrintDocument pd = new PrintDocument();
            pd.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 300, 1100); // 80mm roll
            pd.PrintPage += (sender, e) =>
            {
                Graphics g    = e.Graphics;
                Font fTitle   = new Font("Courier New", 12, FontStyle.Bold);
                Font fHeader  = new Font("Courier New", 9,  FontStyle.Bold);
                Font fNormal  = new Font("Courier New", 9);
                Font fSmall   = new Font("Courier New", 8);
                Brush black   = Brushes.Black;
                float x = 10, y = 10, w = 280;

                // ── Logo / Store name ──────────────────
                g.DrawString("NUI THANH POS", new Font("Courier New", 13, FontStyle.Bold), black,
                    new RectangleF(x, y, w, 22), new StringFormat { Alignment = StringAlignment.Center });
                y += 24;
                g.DrawString("Cửa hàng Núi Thành", fSmall, black,
                    new RectangleF(x, y, w, 16), new StringFormat { Alignment = StringAlignment.Center });
                y += 18;
                g.DrawString("ĐT: 0xxx-xxx-xxx", fSmall, black,
                    new RectangleF(x, y, w, 16), new StringFormat { Alignment = StringAlignment.Center });
                y += 20;

                // Separator
                DrawLine(g, x, y, w); y += 8;

                // ── Invoice info ───────────────────────
                g.DrawString("HÓA ĐƠN BÁN HÀNG", fTitle, black,
                    new RectangleF(x, y, w, 22), new StringFormat { Alignment = StringAlignment.Center });
                y += 24;
                g.DrawString($"Ngày: {inv.NgayBan:dd/MM/yyyy HH:mm}", fNormal, black, x, y);
                y += 18;
                g.DrawString($"Thu ngân: {Program.CurrentUser?.TenDangNhap ?? "---"}", fNormal, black, x, y);
                y += 18;

                DrawLine(g, x, y, w); y += 8;

                // ── Column headers ─────────────────────
                g.DrawString("Sản phẩm",  fHeader, black, x,        y);
                g.DrawString("SL",        fHeader, black, x + 155,  y);
                g.DrawString("Đơn giá",   fHeader, black, x + 180,  y);
                g.DrawString("T.tiền",    fHeader, black, x + 230,  y);
                y += 18;
                DrawLine(g, x, y, w); y += 6;

                // ── Items ──────────────────────────────
                foreach (var item in inv.Details)
                {
                    string tenSP = item.TenSanPham.Length > 20
                        ? item.TenSanPham.Substring(0, 18) + ".."
                        : item.TenSanPham;

                    g.DrawString(tenSP,                    fNormal, black, x,        y);
                    g.DrawString(item.SoLuong.ToString(),  fNormal, black, x + 155,  y);
                    g.DrawString(item.DonGia.ToString("N0"),     fNormal, black, x + 175, y);
                    g.DrawString(item.ThanhTien.ToString("N0"),  fNormal, black, x + 228, y);
                    y += 18;
                }

                DrawLine(g, x, y, w); y += 6;

                // ── Total ─────────────────────────────
                string totalStr = $"TỔNG: {inv.TongTien:N0} đ";
                g.DrawString(totalStr, new Font("Courier New", 11, FontStyle.Bold), black,
                    new RectangleF(x, y, w, 22), new StringFormat { Alignment = StringAlignment.Far });
                y += 28;

                DrawLine(g, x, y, w); y += 8;

                // ── Footer ────────────────────────────
                g.DrawString("Cảm ơn quý khách! Hẹn gặp lại!", fSmall, black,
                    new RectangleF(x, y, w, 16), new StringFormat { Alignment = StringAlignment.Center });
                y += 16;
                g.DrawString("www.nuithanh.vn", fSmall, Brushes.Gray,
                    new RectangleF(x, y, w, 16), new StringFormat { Alignment = StringAlignment.Center });
            };

            var previewForm = new PrintPreviewDialog
            {
                Document = pd,
                Width    = 500,
                Height   = 700,
                Text     = "Xem trước hóa đơn - NUI THANH POS"
            };
            previewForm.ShowDialog();
        }

        private void DrawLine(Graphics g, float x, float y, float width)
        {
            g.DrawLine(Pens.Black, x, y, x + width, y);
        }

        // ─────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────
        private decimal GetTotal()
        {
            decimal t = 0;
            foreach (DataRow row in cartTable.Rows)
                t += (decimal)row["ThanhTien"];
            return t;
        }

        private void UpdateTotal()
        {
            decimal total       = GetTotal();
            lblTotalValue.Text  = total.ToString("N0") + " đ";
        }

        private void UpdateCartTitle()
        {
            int count           = cartTable.Rows.Count;
            lblCartTitle.Text   = $"Giỏ Hàng ({count} sản phẩm)";
        }

        // ── Toast notification ──────────────────────
        private Label _toast;
        private System.Windows.Forms.Timer _toastTimer;

        private void ShowToast(string msg, Color bg)
        {
            if (_toast == null)
            {
                _toast = new Label
                {
                    AutoSize  = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font      = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.White,
                    Size      = new Size(320, 44),
                    BackColor = bg
                };
                this.Controls.Add(_toast);
                _toast.BringToFront();

                _toastTimer = new System.Windows.Forms.Timer { Interval = 2000 };
                _toastTimer.Tick += (s, e) => {
                    _toast.Visible = false;
                    _toastTimer.Stop();
                };
            }

            _toast.BackColor = bg;
            _toast.Text      = msg;
            _toast.Location  = new Point(this.Width - 350, 20);
            _toast.Visible   = true;
            _toastTimer.Stop();
            _toastTimer.Start();
        }

        // ─────────────────────────────────────────────
        // PAINT HANDLERS (designer references)
        // ─────────────────────────────────────────────
        private void pnlCard_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, ((Panel)sender).ClientRectangle,
                Color.FromArgb(230, 230, 230), ButtonBorderStyle.Solid);
        }

        private void pnlInput_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, ((Panel)sender).ClientRectangle,
                Color.FromArgb(0, 120, 212), ButtonBorderStyle.Solid);
        }
    }
}

