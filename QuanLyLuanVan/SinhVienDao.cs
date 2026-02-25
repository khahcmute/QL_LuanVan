using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    public class SinhVienDao
    {
        SqlConnection conn = new SqlConnection(Properties.Settings.Default.connStr);
        DBconnection db = new DBconnection();
        public List<UCDeTai> LoadDT()
        {
            List<UCDeTai> list = new List<UCDeTai>();
            string sqlStr = string.Format("select * from DeTai");
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string maDeTai = reader["MaDeTai"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    DeTai deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    list.Add(new UCDeTai(deTai));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("thuc thi that bai" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return list;
        }


        public List<UCDeTai> TimKiem(string timTheoTen, string timGiangVien, string timTheLoai)
        {
            timTheoTen = Regex.Replace(timTheoTen, @"\s+", " ");
            timTheoTen += "%";
            timGiangVien += "%";
            timTheLoai += "%";
            List<UCDeTai> list = new List<UCDeTai>();
            string sqlStr = string.Format("SELECT * FROM DeTai WHERE TenDeTai LIKE @TimKiemTen and TenGiangVien LIKE @TimGiangVien and TheLoai LIKE @TimTheLoai");
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TimKiemTen", timTheoTen);
                cmd.Parameters.AddWithValue("@TimGiangVien", timGiangVien);
                cmd.Parameters.AddWithValue("@TimTheLoai", timTheLoai);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string maDeTai = reader["MaDeTai"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    DeTai deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    list.Add(new UCDeTai(deTai));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("thuc thi that bai" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return list;
        }

        public List<string> LoadTL()
        {
            List<string> dsTheLoai = new List<string>();
            string sqlStr = string.Format("select distinct TheLoai from DeTai");
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dsTheLoai.Add(reader.GetString(0));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("thuc thi that bai" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dsTheLoai;
        }

        public List<UCTienDo> LoadTienDo(string mssv)
        {
            List<UCTienDo> danhSachTienDo = new List<UCTienDo>();
            string sqlStr = "SELECT D.MaDeTai, D.TenGiangVien, D.TheLoai, D.CongNghe, D.MoTa, D.TenDeTai, D.TrangThai, T.TienDo " +
                            "FROM DeTai D " +
                            "JOIN TienDo T ON D.MaDeTai = T.MDT " +
                            "WHERE T.MSSV = @MSSV";

            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MSSV", mssv);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string maDeTai = reader["MaDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    int tienDo = reader.GetInt32(reader.GetOrdinal("TienDo"));
                    DeTai deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    UCTienDo ucTienDo = new UCTienDo(deTai, tienDo);
                    danhSachTienDo.Add(ucTienDo);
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
            return danhSachTienDo;
        }

        public void ThemTienDo(string mssv, string mdt, int tienDo)
        {
            string sqlStr = "INSERT INTO TienDo (MSSV, MDT, TienDo) VALUES (@MSSV, @MDT, @TienDo)";

            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MSSV", mssv);
                cmd.Parameters.AddWithValue("@MDT", mdt);
                cmd.Parameters.AddWithValue("@TienDo", tienDo);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        public List<string> LoadTheDeTai()
        {
            List<string> dsDeTai = new List<string>();
            string sqlStr = string.Format("select distinct TenDeTai from DeTai");
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dsDeTai.Add(reader.GetString(0));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("thuc thi that bai" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dsDeTai;
        }
        public List<string> LoadGV()
        {
            List<string> dsGV = new List<string>();
            string sqlStr = string.Format("select distinct TenGiangVien from GiangVien");
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dsGV.Add(reader.GetString(0));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("thuc thi that bai" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dsGV;
        }
        public bool DangKy(string mssv, string maDeTai)
        {
            string sql1 = string.Format("select count(*) from DangKy Where MaDeTai = '{0}'", maDeTai);
            string sql2 = string.Format("insert into DangKy(MSSV, MaDeTai) values('{0}','{1}')", mssv, maDeTai);
            string sql3 = string.Format("UPDATE DeTai SET TrangThai = 1 WHERE MaDeTai = '{0}'", maDeTai);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sql1, conn);
                int count = (int)cmd.ExecuteScalar();
                if (count == 0)
                {
                    cmd = new SqlCommand(sql2, conn);
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        cmd = new SqlCommand(sql3, conn);
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Đăng kí thành công");
                            return true;
                        }
                        else
                            MessageBox.Show("Đăng kí thất bại");
                    }
                    else
                    {
                        MessageBox.Show("Đăng kí thất bại");
                    }
                }
                else
                {
                    MessageBox.Show("Đề tài này đã được đăng kí! Vui lòng chọn đề tài khác!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("thuc thi that bai" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return false;
        }


        public List<UCDeTai> LoadChoDuyet(string mssv)
        {
            List<UCDeTai> list = new List<UCDeTai>();
            string sqlStr = string.Format("select * from ChoDuyet where MSSV = '{0}'", mssv);
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string maDeTai = reader["MaDeTai"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    DeTai deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    list.Add(new UCDeTai(deTai));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("thuc thi that bai" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return list;
        }
        public bool ThemChoDuyet(string mssv, DeTai detai)
        {
            string query = "INSERT INTO ChoDuyet (MSSV, MaDeTai, TenGiangVien, TheLoai, CongNghe, MoTa, TenDeTai, TrangThai) " +
                       "VALUES (@MSSV, @MaDeTai, @TenGiangVien, @TheLoai, @CongNghe, @MoTa, @TenDeTai, @TrangThai)";
            try
            {
                conn.Open();
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MSSV", mssv);
                command.Parameters.AddWithValue("@MaDeTai", detai.MaDeTai);
                command.Parameters.AddWithValue("@TenGiangVien", detai.TenGiangVien);
                command.Parameters.AddWithValue("@TheLoai", detai.Theloai);
                command.Parameters.AddWithValue("@CongNghe", detai.CongNghe);
                command.Parameters.AddWithValue("@MoTa", detai.MoTa);
                command.Parameters.AddWithValue("@TenDeTai", detai.TenDeTai);
                command.Parameters.AddWithValue("@TrangThai", detai.TrangThai);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tiến độ: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return false;
        }

        public void CapNhatTienDo(string mssv, string maDeTai, int tienDo)
        {
            string sqlQuery = "UPDATE TienDo SET TienDo = @TienDo WHERE MSSV = @MSSV AND MDT = @MaDeTai";

            SqlCommand command = new SqlCommand(sqlQuery, conn);
            command.Parameters.AddWithValue("@TienDo", tienDo);
            command.Parameters.AddWithValue("@MSSV", mssv);
            command.Parameters.AddWithValue("@MaDeTai", maDeTai);

            try
            {
                conn.Open();
                command.ExecuteNonQuery();
                //MessageBox.Show("Cập nhật tiến độ thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tiến độ: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public void SuaThongTinDeTai(DeTai deTai)
        {
            string sqlStr = "UPDATE ChoDuyet SET TenGiangVien = @TenGiangVien, TheLoai = @TheLoai, CongNghe = @CongNghe, MoTa = @MoTa, TenDeTai = @TenDeTai, TrangThai = @TrangThai WHERE MaDeTai = @MaDeTai";
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenGiangVien", deTai.TenGiangVien);
                cmd.Parameters.AddWithValue("@TheLoai", deTai.Theloai);
                cmd.Parameters.AddWithValue("@CongNghe", deTai.CongNghe);
                cmd.Parameters.AddWithValue("@MoTa", deTai.MoTa);
                cmd.Parameters.AddWithValue("@TenDeTai", deTai.TenDeTai);
                cmd.Parameters.AddWithValue("@TrangThai", deTai.TrangThai);
                cmd.Parameters.AddWithValue("@MaDeTai", deTai.MaDeTai);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa thông tin đề tài thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public void XoaDTChoDuyet(string mssv, string maDeTai)
        {
            string sqlStr = "DELETE FROM ChoDuyet WHERE MSSV = @MSSV AND MaDeTai = @MaDeTai";
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MSSV", mssv);
                cmd.Parameters.AddWithValue("@MaDeTai", maDeTai);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa đề tài thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        public DataTable LayDanhSachTinNhan(string mssv)
        {
            DataTable dataTable = new DataTable();
            string sqlStr = @"SELECT DISTINCT gv.TenGiangVien, tn.tieude, tn.noidung, tn.thoigian
                    FROM TinNhan tn
                    INNER JOIN GiangVien gv ON tn.magv = gv.MSGV
                    INNER JOIN DeTai dt ON gv.MSGV = dt.MaGV
                    INNER JOIN DangKy dk ON dt.MaDeTai = dk.MaDeTai
                    WHERE dk.MSSV = @MSSV"; 

            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MSSV", mssv);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(dataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return dataTable;
        }

        public List<UCNhiemVu> DSNhiemVu(string maDeTai)
        {
            List<UCNhiemVu> dsNhiemVu = new List<UCNhiemVu>();

            conn.Open();
            string query = "SELECT MSGV, TrangThai, TenNhiemVu, ThoiHan, MoTa, MaDeTai FROM NhiemVu WHERE MaDeTai = @MaDeTai";

            SqlCommand command = new SqlCommand(query, conn);
            command.Parameters.AddWithValue("@MaDeTai", maDeTai);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string maGV = reader.GetString(0);
                    bool trangThai = reader.GetBoolean(1);
                    string tenTask = reader.GetString(2);
                    DateTime thoiHan = reader.GetDateTime(3);
                    string moTa = reader.GetString(4);
                    string maDeTaiDB = reader.GetString(5);

                    NhiemVu nhiemVu = new NhiemVu(maGV, trangThai, tenTask, thoiHan, moTa, maDeTaiDB);
                    dsNhiemVu.Add(new UCNhiemVu(nhiemVu));
                }
            }

            return dsNhiemVu;
        }
        public List<UCThoaiNhan> dsGui(DeTai dt)
        {
            List<UCThoaiNhan> danhSachGui = new List<UCThoaiNhan>();
            try
            {
                conn.Open();
                string query = @"SELECT * FROM TinNhanSV WHERE MaDT = @MaDT ORDER BY NgayGui, ThoiGianGui";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MaDT", dt.MaDeTai);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string thoigiangui = reader["ThoiGianGui"].ToString();
                    string ngaygui = reader["NgayGui"].ToString();
                    string noidung = reader["NoiDung"].ToString();

                    UCThoaiNhan uc = new UCThoaiNhan(noidung, thoigiangui, ngaygui);
                    danhSachGui.Add(uc);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi truy xuất dữ liệu tin nhắn: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return danhSachGui;
        }
        public List<UCThoaiGui> dsNhan(DeTai dt)
        {
            List<UCThoaiGui> danhSachGui = new List<UCThoaiGui>();
            try
            {
                conn.Open();
                string query = @"SELECT * FROM TinNhanSV WHERE MaDT = @MaDT ORDER BY NgayGui, ThoiGianGui";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MaDT", dt.MaDeTai);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string thoigiangui = reader["ThoiGianGui"].ToString();
                    string ngaygui = reader["NgayGui"].ToString();
                    string noidung = reader["NoiDung"].ToString();

                    UCThoaiGui uc = new UCThoaiGui(noidung, thoigiangui, ngaygui);
                    danhSachGui.Add(uc);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi truy xuất dữ liệu tin nhắn: " + ex.Message);
            }
            finally 
            {
                conn.Close();
            }

            return danhSachGui;
        }
        public void ThemTinNhanSV(SinhVien sv,DeTai dt, string noiDung)
        {
            try
            {
                conn.Open();
                string sqlStr = "INSERT INTO TinNhanSV (MSSV, MaDT, NgayGui, ThoiGianGui, NoiDung) VALUES (@MSSV, @MaDT, @NgayGui, @ThoiGianGui, @NoiDung)";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);

                // Đặt các tham số cho câu lệnh SQL
                cmd.Parameters.AddWithValue("@MSSV", sv.MSSV);
                cmd.Parameters.AddWithValue("@MaDT", dt.MaDeTai);
                cmd.Parameters.AddWithValue("@NgayGui", DateTime.Today);
                cmd.Parameters.AddWithValue("@ThoiGianGui", DateTime.Now.TimeOfDay);
                cmd.Parameters.AddWithValue("@NoiDung", noiDung);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Tin nhắn của Sinh viên đã được gửi thành công.");
                }
                else
                {
                    MessageBox.Show("Không thể gửi tin nhắn của sinh viên.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tin nhắn của giảng viên: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public void HoanThanhNhiemVu(string tenNhiemVu)
        {
            conn.Open();

            // Cập nhật trạng thái của nhiệm vụ thành true
            string query = "UPDATE [dbo].[NhiemVu] SET [TrangThai] = 1 WHERE [TenNhiemVu] = @TenNhiemVu";

            using (SqlCommand command = new SqlCommand(query, conn))
            {
                command.Parameters.AddWithValue("@TenNhiemVu", tenNhiemVu);
                command.ExecuteNonQuery();
            }

            conn.Close();
        }
        public Tuple<int, int> GetNhiemVuCount(string maDeTai)
        {
            try
            {
                string query = "SELECT COUNT(*) AS TotalCount, SUM(CAST(TrangThai AS int)) AS TrueCount FROM NhiemVu WHERE MaDeTai = @MaDeTai";
                conn.Open();

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@MaDeTai", maDeTai);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int totalCount = Convert.ToInt32(reader["TotalCount"]);
                            int trueCount = Convert.ToInt32(reader["TrueCount"]);

                            return Tuple.Create(totalCount, trueCount);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ (có thể ghi log lỗi, thông báo lỗi...)
                Console.WriteLine("Error while fetching NhiemVu count: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            // Trả về 0 nếu không thành công hoặc không tìm thấy bản ghi
            return Tuple.Create(0, 0);
        }
        public List<UCChoDiem> dsDiem(SinhVien sv)
        {
            List<UCChoDiem> danhSachDiem = new List<UCChoDiem>();
            try
            {
                conn.Open();
                string query = @"
                SELECT dt.*, ds.Diem, ds.NhanXet
                FROM DeTai dt
                LEFT JOIN DiemSo ds ON dt.MaDeTai = ds.MaDeTai
                JOIN DangKy dk ON dt.MaDeTai = dk.MaDeTai
                WHERE dk.MSSV = @MSSV
                ";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MSSV", sv.MSSV);

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string maDT = reader["MaDeTai"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = Convert.ToBoolean(reader["TrangThai"]);

                    DeTai dt = new DeTai(maDT, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    float diemso = 0;
                    string nhanxet = "";

                    if (!reader.IsDBNull(reader.GetOrdinal("Diem")))
                    {
                        diemso = float.Parse(reader["Diem"].ToString());
                    }

                    if (!reader.IsDBNull(reader.GetOrdinal("NhanXet")))
                    {
                        nhanxet = reader["NhanXet"].ToString();
                    }

                    UCChoDiem uc = new UCChoDiem(dt, diemso, nhanxet);
                    danhSachDiem.Add(uc);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi truy xuất dữ liệu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return danhSachDiem;
        }
    }
}
