namespace PhanMemBanHang.Models
{
    public class Product
    {
        public string MaVach { get; set; }
        public string TenSanPham { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        
        public string TrangThai => SoLuongTon > 0 ? "Còn hàng" : "Hết hàng";
    }
}
