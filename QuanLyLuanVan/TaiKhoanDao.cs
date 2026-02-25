using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    internal class TaiKhoanDao
    {
        SqlConnection conn = new SqlConnection(Properties.Settings.Default.connStr);
        public SinhVien DangNhapSV(string taiKhoan, string matKhau)
        {
            string sqlStr = @"SELECT S.*, T.TaiKhoan
                     FROM TaiKhoan T
                     LEFT JOIN SinhVien S ON T.TaiKhoan = S.MSSV
                     WHERE T.TaiKhoan = @TaiKhoan AND T.MatKhau = @MatKhau";

            try
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sqlStr, conn))
                {
                    cmd.Parameters.AddWithValue("@TaiKhoan", taiKhoan);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string mssv = reader["MSSV"].ToString();;
                            string tenSinhVien = reader["TenSinhVien"].ToString();
                            string nganh = reader["Nganh"].ToString();
                            string CCCD = reader["CCCD"].ToString();
                            DateTime NgaySinh = Convert.ToDateTime(reader["NgaySinh"]);
                            string gioiTinh = reader["GioiTinh"].ToString();
                            string queQuan = reader["QueQuan"].ToString();
                            string diaChi = reader["DiaChi"].ToString();
                            string soDienThoai = reader["SoDienThoai"].ToString();
                            string email = reader["Email"].ToString();

                            SinhVien sv = new SinhVien(tenSinhVien, CCCD, NgaySinh, gioiTinh, queQuan, soDienThoai, diaChi, email, mssv, nganh);
                            return sv;
                        }
                        else
                        {
                            MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return null;
        }
        public GiangVien DangNhapGV(string taiKhoan, string matKhau)
        {
            string sqlStr = @"SELECT G.*, T.TaiKhoan
                     FROM TaiKhoan T
                     LEFT JOIN GiangVien G ON T.TaiKhoan = G.MSGV
                     WHERE T.TaiKhoan = @TaiKhoan AND T.MatKhau = @MatKhau";

            try
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sqlStr, conn))
                {
                    cmd.Parameters.AddWithValue("@TaiKhoan", taiKhoan);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string msgv = reader["MSGV"].ToString(); ;
                            string tenGiangVien = reader["TenGiangVien"].ToString();
                            string nganh = reader["Nganh"].ToString();
                            string CCCD = reader["CCCD"].ToString();
                            DateTime NgaySinh = Convert.ToDateTime(reader["NgaySinh"]);
                            string gioiTinh = reader["GioiTinh"].ToString();
                            string queQuan = reader["QueQuan"].ToString();
                            string diaChi = reader["DiaChi"].ToString();
                            string soDienThoai = reader["SoDienThoai"].ToString();
                            string email = reader["Email"].ToString();

                            GiangVien gv = new GiangVien(tenGiangVien, CCCD, NgaySinh, gioiTinh, queQuan, soDienThoai, diaChi, email, msgv, nganh);
                            return gv;
                        }
                        else
                        {
                            MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return null;
        }
    }
}
