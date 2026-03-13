using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PhanMemBanHang.Helpers;
using PhanMemBanHang.Models;

namespace PhanMemBanHang.Services
{
    public class UserService
    {
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            string query = "SELECT * FROM NguoiDung";
            DataTable dt = DbHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                users.Add(new User
                {
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    TenDangNhap = row["TenDangNhap"].ToString(),
                    MatKhau = row["MatKhau"].ToString(),
                    VaiTro = row["VaiTro"].ToString()
                });
            }
            return users;
        }

        public bool AddUser(User user)
        {
            string query = "INSERT INTO NguoiDung (TenDangNhap, MatKhau, VaiTro) VALUES (@user, @pass, @role)";
            SqlParameter[] parameters = {
                new SqlParameter("@user", user.TenDangNhap),
                new SqlParameter("@pass", user.MatKhau),
                new SqlParameter("@role", user.VaiTro)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateUser(User user)
        {
            string query = "UPDATE NguoiDung SET TenDangNhap = @user, MatKhau = @pass, VaiTro = @role WHERE MaNguoiDung = @id";
            SqlParameter[] parameters = {
                new SqlParameter("@user", user.TenDangNhap),
                new SqlParameter("@pass", user.MatKhau),
                new SqlParameter("@role", user.VaiTro),
                new SqlParameter("@id", user.MaNguoiDung)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteUser(int userId)
        {
            string query = "DELETE FROM NguoiDung WHERE MaNguoiDung = @id";
            SqlParameter[] parameters = {
                new SqlParameter("@id", userId)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool IsUsernameExists(string username, int excludeId = 0)
        {
            string query = "SELECT COUNT(*) FROM NguoiDung WHERE TenDangNhap = @user AND MaNguoiDung <> @id";
            SqlParameter[] parameters = {
                new SqlParameter("@user", username),
                new SqlParameter("@id", excludeId)
            };
            int count = (int)DbHelper.ExecuteScalar(query, parameters);
            return count > 0;
        }
    }
}
