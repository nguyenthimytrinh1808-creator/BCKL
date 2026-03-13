using System;
using System.Collections.Generic;

namespace PhanMemBanHang.Models
{
    public class Invoice
    {
        public int MaHoaDon { get; set; }
        public DateTime NgayBan { get; set; }
        public decimal TongTien { get; set; }
        public int MaNguoiDung { get; set; }
        
        public List<InvoiceDetail> Details { get; set; } = new List<InvoiceDetail>();
    }

    public class InvoiceDetail
    {
        public int MaChiTiet { get; set; }
        public int MaHoaDon { get; set; }
        public string MaVach { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        
        // Extended property for UI
        public string TenSanPham { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }
}
