using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;
using PhanMemBanHang.Models;

namespace PhanMemBanHang.Services
{
    public class TransactionService
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public bool CreateInvoice(Invoice invoice)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();

                try
                {
                    // 1. Insert Invoice
                    string queryInvoice = "INSERT INTO HoaDon (MaNguoiDung, TongTien, NgayBan) OUTPUT INSERTED.MaHoaDon VALUES (@uid, @total, GETDATE())";
                    SqlCommand cmdInv = new SqlCommand(queryInvoice, conn, trans);
                    cmdInv.Parameters.AddWithValue("@uid", invoice.MaNguoiDung);
                    cmdInv.Parameters.AddWithValue("@total", invoice.TongTien);
                    int invoiceId = (int)cmdInv.ExecuteScalar();

                    // 2. Insert Details & Update stock
                    foreach (var detail in invoice.Details)
                    {
                        string queryDetail = "INSERT INTO ChiTietHoaDon (MaHoaDon, MaVach, SoLuong, DonGia) VALUES (@iid, @vach, @sl, @dg)";
                        SqlCommand cmdDet = new SqlCommand(queryDetail, conn, trans);
                        cmdDet.Parameters.AddWithValue("@iid", invoiceId);
                        cmdDet.Parameters.AddWithValue("@vach", detail.MaVach);
                        cmdDet.Parameters.AddWithValue("@sl", detail.SoLuong);
                        cmdDet.Parameters.AddWithValue("@dg", detail.DonGia);
                        cmdDet.ExecuteNonQuery();

                        string queryUpdateStock = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @sl WHERE MaVach = @vach";
                        SqlCommand cmdStock = new SqlCommand(queryUpdateStock, conn, trans);
                        cmdStock.Parameters.AddWithValue("@sl", detail.SoLuong);
                        cmdStock.Parameters.AddWithValue("@vach", detail.MaVach);
                        cmdStock.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch
                {
                    trans.Rollback();
                    return false;
                }
            }
        }
    }
}
