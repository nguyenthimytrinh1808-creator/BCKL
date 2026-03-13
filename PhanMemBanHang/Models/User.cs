namespace PhanMemBanHang.Models
{
    public class User
    {
        public int MaNguoiDung { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; } // 'QuanLy' or 'NhanVien'

        public bool IsAdmin => VaiTro == "QuanLy";
    }
}
