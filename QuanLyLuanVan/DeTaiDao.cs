using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Guna.UI2.WinForms.Suite.Descriptions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;
using static Guna.UI2.Native.WinApi;

namespace QuanLyLuanVan
{
    internal class DeTaiDao
    {

        SqlConnection conn = new SqlConnection(Properties.Settings.Default.connStr);
        DBconnection db = new DBconnection();

        public string TaoMaDT()
        {
            string phanDau = "DT"; // Phần bắt đầu chung
            string phanCuoi = ""; // Phần đuôi khác

            // Lấy danh sách các mã đề tài hiện có từ cơ sở dữ liệu (ví dụ: List<string> existingMaDeTaiList = ...)
            string maDeTai;
            // Tìm phần đuôi mới
            int n = 1;
            while (true)
            {
                phanCuoi = n.ToString("D3"); // Định dạng phần đuôi với 3 chữ số (ví dụ: "001", "002", ...)
                maDeTai = phanDau + phanCuoi;
                if(!KiemTraMaDT(maDeTai))
                {
                    break;
                }
                n++;
            }
            return maDeTai;
        }

        public bool KiemTraMaDT(string maDeTai)
        {
            string sqlStr = string.Format("SELECT COUNT(*) FROM (SELECT MaDeTai FROM DeTai UNION SELECT MaDeTai FROM ChoDuyet) AS CombinedTables WHERE MaDeTai = '{0}'", maDeTai);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return false;
        }

        public DeTai TraDeTai(string maDeTai)
        {
            string sqlStr = "SELECT * FROM DeTai WHERE MaDeTai = @MaDeTai";
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MaDeTai", maDeTai);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    DeTai deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    return deTai;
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
