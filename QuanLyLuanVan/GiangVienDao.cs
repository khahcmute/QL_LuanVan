using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms.Design;

namespace QuanLyLuanVan
{
    internal class GiangVienDao
    {
        SqlConnection conn = new SqlConnection(Properties.Settings.Default.connStr);
        DBconnection db = new DBconnection();
        public List<UCDeTai> LoadDT(GiangVien giangVien)
        {
            List<UCDeTai> list = new List<UCDeTai>();
            string sqlStr = string.Format("select * from DeTai where TenGiangVien = @TenGiangVien");
            conn.Open();

            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenGiangVien", giangVien.Ten);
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
        public List<UCDeTaiCD> LoadCD(GiangVien giangVien)
        {
            List<UCDeTaiCD> list = new List<UCDeTaiCD>();
            string sqlStr = "SELECT * FROM ChoDuyet WHERE TenGiangVien = @TenGiangVien";
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenGiangVien", giangVien.Ten);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string mssv = reader["MSSV"].ToString();
                    string maDeTai = reader["MaDeTai"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    DeTai deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    UCDeTaiCD ucDeTaiCD = new UCDeTaiCD(mssv, deTai);
                    list.Add(ucDeTaiCD);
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
        public List<UCDeTaiCD> TimKiemCD(string timTheoTen, string timGiangVien, string timTheLoai)
        {
            List<UCDeTaiCD> list = new List<UCDeTaiCD>();
            timTheoTen = Regex.Replace(timTheoTen, @"\s+", " ");
            timTheoTen += "%";
            timGiangVien += "%";
            timTheLoai += "%";
            string sqlStr = "SELECT * FROM ChoDuyet WHERE TenDeTai LIKE @TimKiemTen AND TenGiangVien LIKE @TimGiangVien AND TheLoai LIKE @TimTheLoai";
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
                    string mssv = reader["MSSV"].ToString();
                    string maDeTai = reader["MaDeTai"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    DeTai deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                    UCDeTaiCD ucDeTaiCD = new UCDeTaiCD(mssv, deTai);
                    list.Add(ucDeTaiCD);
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
        public string TenSV(DeTai dt)
        {
            string tenSV = "";

            string maDeTai = dt.MaDeTai;
            string sql = "SELECT SinhVien.TenSinhVien " +
                         "FROM SinhVien " +
                         "JOIN DangKy ON SinhVien.MSSV = DangKy.MSSV " +
                         "WHERE DangKy.MaDeTai = @MaDeTai";

            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDeTai", maDeTai);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    tenSV = reader["TenSinhVien"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return tenSV;
        }

        public List<UCXemTienDo> LoadTienDo(string msgv)
        {
            List<UCXemTienDo> danhSachTienDo = new List<UCXemTienDo>();
            string sql = @"SELECT D.MaDeTai, D.TenGiangVien,D.TenDeTai, D.CongNghe, D.TheLoai,D.TrangThai, D.MoTa, T.TienDo
                   FROM DangKy AS SD
                   JOIN SinhVien AS S ON SD.MSSV = S.MSSV
                   JOIN DeTai AS D ON SD.MaDeTai = D.MaDeTai
                   JOIN TienDo AS T ON SD.MaDeTai = T.MDT
                   WHERE D.magv = @MSGV";
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MSGV", msgv);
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
                    UCXemTienDo ucXemTienDo = new UCXemTienDo(deTai, tienDo);
                    danhSachTienDo.Add(ucXemTienDo);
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
        public string MSSV(DeTai dt)
        {
            string mssv = "";

            string maDeTai = dt.MaDeTai;
            string sql = "SELECT SinhVien.MSSV " +
                         "FROM SinhVien " +
                         "JOIN DangKy ON SinhVien.MSSV = DangKy.MSSV " +
                         "WHERE DangKy.MaDeTai = @MaDeTai";

            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDeTai", maDeTai);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    mssv = reader["MSSV"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return mssv;
        }
        public void Duyet(string magv, string mssv, string maDeTai)
        {
            string sqlCheckExist = string.Format("SELECT COUNT(*) FROM DeTai WHERE MaDeTai = '{0}'", maDeTai);
            string sqlInsertDangKy = string.Format("INSERT INTO DangKy (MSSV, MaDeTai) VALUES ('{0}', '{1}')", mssv, maDeTai);
            string sqlInsertDeTai = string.Format("INSERT INTO DeTai (MaDeTai, TenGiangVien, TheLoai, CongNghe, MoTa, TenDeTai, TrangThai, magv) " +
                "SELECT MaDeTai, TenGiangVien, N'Khoa học', CongNghe, MoTa, TenDeTai, 'True', '{0}' " +
                "FROM ChoDuyet WHERE MSSV = '{1}'", magv, mssv);
            string sqlUpdateDeTai = string.Format("UPDATE DeTai SET TrangThai = 1 WHERE MaDeTai = '{0}'", maDeTai);
            string sqlDeleteChoDuyet = string.Format("DELETE FROM ChoDuyet WHERE MaDeTai = '{0}'", maDeTai);
            string sqlInsertTienDo = string.Format("INSERT INTO TienDo (MDT, MSSV, TienDo) VALUES ('{0}', '{1}', '0')", maDeTai, mssv);

            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlInsertDangKy, conn);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    cmd = new SqlCommand(sqlCheckExist, conn);
                    int count = (int)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        cmd = new SqlCommand(sqlInsertDeTai, conn);
                        rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            cmd = new SqlCommand(sqlUpdateDeTai, conn);
                            rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                cmd = new SqlCommand(sqlDeleteChoDuyet, conn);
                                rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    // Thêm dữ liệu vào bảng Tiến độ
                                    cmd = new SqlCommand(sqlInsertTienDo, conn);
                                    rowsAffected = cmd.ExecuteNonQuery();
                                    if (rowsAffected > 0)
                                    {
                                        MessageBox.Show("Duyệt thành công");
                                    }
                                    else
                                    {
                                        MessageBox.Show("Thêm dữ liệu vào bảng Tiến độ thất bại");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Xóa dữ liệu khỏi bảng ChoDuyet thất bại");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Cập nhật trạng thái đề tài thất bại");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Thêm dữ liệu vào bảng Đề tài thất bại");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Đề tài này không tồn tại trong bảng DeTai");
                    }
                }
                else
                {
                    MessageBox.Show("Thêm dữ liệu vào bảng Đăng ký thất bại");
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
        }


        public void GuiTinNhan(TinNhan tn)
        {
            if (string.IsNullOrEmpty(tn.MaGV) || string.IsNullOrEmpty(tn.TieuDe) || string.IsNullOrEmpty(tn.NoiDung) || tn.ThoiGian == DateTime.MinValue)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin tin nhắn!");
                return;
            }

            string sqlStr = "INSERT INTO TinNhan (magv, tieude, noidung, thoigian) VALUES (@magv, @tieude, @noidung, @thoigian)";
            conn.Open();

            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@magv", tn.MaGV);
                cmd.Parameters.AddWithValue("@tieude", tn.TieuDe);
                cmd.Parameters.AddWithValue("@noidung", tn.NoiDung);
                cmd.Parameters.AddWithValue("@thoigian", tn.ThoiGian);
                int rowsAffected = cmd.ExecuteNonQuery();
                MessageBox.Show("Đã gửi tin nhắn thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi tin nhắn thất bại: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public void XoaTN(string magv, string tieude)
        {
            string sqlStr = "DELETE FROM TinNhan WHERE magv = @magv AND tieude = @tieude";
            conn.Open();

            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@magv", magv);
                cmd.Parameters.AddWithValue("@tieude", tieude);
                int rowsAffected = cmd.ExecuteNonQuery();
                MessageBox.Show("Đã xóa " + rowsAffected + " tin nhắn cho giảng viên có mã: " + magv + " và tiêu đề: " + tieude);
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
        public List<UCTinNhan> LoadTN(string magv)
        {
            List<UCTinNhan> list = new List<UCTinNhan>();
            string sqlStr = "SELECT * FROM TinNhan WHERE magv = @magv";
            conn.Open();

            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@magv", magv);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string tieude = reader["tieude"].ToString();
                    string noidung = reader["noidung"].ToString();
                    DateTime thoigian = Convert.ToDateTime(reader["thoigian"]);

                    TinNhan tinNhan = new TinNhan(magv, tieude, noidung, thoigian);
                    UCTinNhan ucTinNhan = new UCTinNhan(tinNhan);
                    list.Add(ucTinNhan);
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
            return list;
        }
        public void KhongDuyet(string mssv, string maDeTai)
        {
            string sqlDeleteChoDuyet = string.Format("DELETE FROM ChoDuyet WHERE MaDeTai = '{0}'", maDeTai);

            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlDeleteChoDuyet, conn);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Không phê duyệt");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu để xóa trong bảng ChoDuyet");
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
        }
        public void Them(string maDeTai, string tenGiangVien, string tenDeTai, string theLoai, string congNghe, string moTa, string magv)
        {
            try
            {
                conn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM DeTai WHERE MaDeTai = @MaDeTai", conn);
                checkCmd.Parameters.AddWithValue("@MaDeTai", maDeTai);
                int existingRecords = (int)checkCmd.ExecuteScalar();

                if (existingRecords > 0)
                {
                    MessageBox.Show("Dữ liệu đã tồn tại!");
                }
                string sqlStr = "INSERT INTO DeTai (MaDeTai, TenGiangVien, TenDeTai, TheLoai, CongNghe, MoTa, TrangThai,magv) VALUES (@MaDeTai, @TenGiangVien, @TenDeTai, @TheLoai, @CongNghe, @MoTa, @TrangThai,@magv)";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MaDeTai", maDeTai);
                cmd.Parameters.AddWithValue("@TenGiangVien", tenGiangVien);
                cmd.Parameters.AddWithValue("@TenDeTai", tenDeTai);
                cmd.Parameters.AddWithValue("@TheLoai", theLoai);
                cmd.Parameters.AddWithValue("@CongNghe", congNghe);
                cmd.Parameters.AddWithValue("@MoTa", moTa);
                cmd.Parameters.AddWithValue("@TrangThai", false);
                cmd.Parameters.AddWithValue("@magv", magv);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm dữ liệu thành công!");
                }
                else
                {
                    MessageBox.Show("Thêm dữ liệu thất bại!");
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
        }
        public void Sua(string tenGiangVien, string tenDeTai, string theLoai, string congNghe, string moTa)
        {
            try
            {
                conn.Open();
                string sqlStr = "UPDATE DeTai SET TenGiangVien = @TenGiangVien, TenDeTai = @TenDeTai, TheLoai = @TheLoai, CongNghe = @CongNghe, MoTa = @MoTa";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenGiangVien", tenGiangVien);
                cmd.Parameters.AddWithValue("@TenDeTai", tenDeTai);
                cmd.Parameters.AddWithValue("@TheLoai", theLoai);
                cmd.Parameters.AddWithValue("@CongNghe", congNghe);
                cmd.Parameters.AddWithValue("@MoTa", moTa);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Sửa dữ liệu thành công!");
                }
                else
                {
                    MessageBox.Show("Không có bản ghi nào được sửa!");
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
        }
        public bool KiemTraDeTaiChoDuyetRong(string tengv)
        {
            string sqlStr = "SELECT COUNT(*) FROM ChoDuyet WHERE TenGiangVien = @TenGiangVien";
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenGiangVien", tengv);
                int count = (int)cmd.ExecuteScalar();
                return count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thực thi thất bại: " + ex.Message);
                return false;
            }
            finally
            {
                conn.Close();
            }
        }
        public void Xoa(string tenGiangVien, string tenDeTai, string theLoai, string congNghe, string moTa)
        {
            try
            {
                conn.Open();
                string sqlStr = "DELETE FROM DeTai WHERE TenGiangVien = @TenGiangVien AND TenDeTai = @TenDeTai AND TheLoai = @TheLoai AND CongNghe = @CongNghe AND MoTa = @MoTa";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenGiangVien", tenGiangVien);
                cmd.Parameters.AddWithValue("@TenDeTai", tenDeTai);
                cmd.Parameters.AddWithValue("@TheLoai", theLoai);
                cmd.Parameters.AddWithValue("@CongNghe", congNghe);
                cmd.Parameters.AddWithValue("@MoTa", moTa);

                int rowsAffected = cmd.ExecuteNonQuery();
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
                    bool trangthai = reader.GetBoolean(1);
                    string tenTask = reader.GetString(2);
                    DateTime thoiHan = reader.GetDateTime(3);
                    string moTa = reader.GetString(4);
                    string maDeTaiDB = reader.GetString(5);

                    NhiemVu nhiemVu = new NhiemVu(maGV, trangthai, tenTask, thoiHan, moTa, maDeTaiDB);
                    dsNhiemVu.Add(new UCNhiemVu(nhiemVu));
                }
            }

            return dsNhiemVu;
        }
        public void ThemNhiemVu(NhiemVu nv)
        {
            try
            {
                conn.Open();
                string sqlStr = "INSERT INTO NhiemVu (MSGV, TrangThai, TenNhiemVu, ThoiHan, MoTa, MaDeTai) " +
                                "VALUES (@MSGV, @TrangThai, @TenNhiemVu, @ThoiHan, @MoTa, @MaDeTai)";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MSGV", nv.MaGV);
                cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai);
                cmd.Parameters.AddWithValue("@TenNhiemVu", nv.TenTask);
                cmd.Parameters.AddWithValue("@ThoiHan", nv.ThoiHan);
                cmd.Parameters.AddWithValue("@MoTa", nv.MoTa);
                cmd.Parameters.AddWithValue("@MaDeTai", nv.MaDeTai);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm nhiệm vụ thành công!");
                }
                else
                {
                    MessageBox.Show("Thêm nhiệm vụ thất bại!");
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
        }
        public List<string> LoadTenNV(DeTai dt)
        {
            List<string> taskNames = new List<string>();

            try
            {
                conn.Open();
                string sqlStr = "SELECT TenNhiemVu FROM NhiemVu WHERE MaDeTai = @MaDeTai";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@MaDeTai", dt.MaDeTai);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string tenNhiemVu = reader.GetString(reader.GetOrdinal("TenNhiemVu"));
                    taskNames.Add(tenNhiemVu);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("LoadTenNV Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return taskNames;
        }
        public NhiemVu TimNhiemVu(string tennv)
        {
            NhiemVu nhiemVu = null;

            try
            {
                conn.Open();
                string sqlStr = "SELECT * FROM NhiemVu WHERE TenNhiemVu = @TenNhiemVu";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenNhiemVu", tennv);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string magv = reader.GetString(reader.GetOrdinal("MSGV"));
                    bool trangthai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    string ten = reader.GetString(reader.GetOrdinal("TenNhiemVu"));
                    DateTime thoihan = reader.GetDateTime(reader.GetOrdinal("ThoiHan"));
                    string mota = reader.GetString(reader.GetOrdinal("MoTa"));
                    string madetai = reader.GetString(reader.GetOrdinal("MaDeTai"));

                    nhiemVu = new NhiemVu(magv, trangthai, ten, thoihan, mota, madetai);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("TimNhiemVu Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return nhiemVu;
        }
        public void SuaNhiemVu(string tennv, string tenMoi, DateTime thoihanMoi, string motaMoi, string msgv)
        {
            try
            {
                conn.Open();
                string sqlStr = "UPDATE NhiemVu SET TenNhiemVu = @TenMoi, ThoiHan = @ThoiHanMoi, MoTa = @MoTaMoi WHERE TenNhiemVu = @TenNhiemVu AND MSGV = @MSGV";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenNhiemVu", tennv);
                cmd.Parameters.AddWithValue("@TenMoi", tenMoi);
                cmd.Parameters.AddWithValue("@ThoiHanMoi", thoihanMoi);
                cmd.Parameters.AddWithValue("@MoTaMoi", motaMoi);
                cmd.Parameters.AddWithValue("@MSGV", msgv);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thông tin nhiệm vụ đã được cập nhật thành công.");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhiệm vụ cần cập nhật hoặc không có quyền sửa đổi nhiệm vụ này.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật thông tin nhiệm vụ: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public void XoaNhiemVu(string tennv, string msgv)
        {
            try
            {
                conn.Open();
                string sqlStr = "DELETE FROM NhiemVu WHERE TenNhiemVu = @TenNhiemVu AND MSGV = @MSGV";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                cmd.Parameters.AddWithValue("@TenNhiemVu", tennv);
                cmd.Parameters.AddWithValue("@MSGV", msgv);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Nhiệm vụ đã được xóa thành công.");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhiệm vụ cần xóa.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhiệm vụ: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public List<UCThoaiGui> dsGui(DeTai dt)
        {
            List<UCThoaiGui> danhSachGui = new List<UCThoaiGui>();
            try
            {
                conn.Open();
                string query = @"SELECT * FROM TinNhanGV WHERE MaDT = @MaDT ORDER BY NgayGui, ThoiGianGui";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MaDT", dt.MaDeTai);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string thoigiangui = reader["ThoiGianGui"].ToString();
                    string ngaygui =reader["NgayGui"].ToString();
                    string noidung = reader["NoiDung"].ToString();

                    UCThoaiGui uc = new UCThoaiGui(noidung,thoigiangui,ngaygui);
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
        public void ThemTinNhanGV(GiangVien gv, DeTai dt, string noiDung)
        {
            try
            {
                conn.Open();
                string sqlStr = "INSERT INTO TinNhanGV (MSGV, MaDT, NgayGui, ThoiGianGui, NoiDung) VALUES (@MSGV, @MaDT, @NgayGui, @ThoiGianGui, @NoiDung)";
                SqlCommand cmd = new SqlCommand(sqlStr, conn);

                // Đặt các tham số cho câu lệnh SQL
                cmd.Parameters.AddWithValue("@MSGV", gv.MSGV);
                cmd.Parameters.AddWithValue("@MaDT", dt.MaDeTai);
                cmd.Parameters.AddWithValue("@NgayGui", DateTime.Today);
                cmd.Parameters.AddWithValue("@ThoiGianGui", DateTime.Now.TimeOfDay);
                cmd.Parameters.AddWithValue("@NoiDung", noiDung);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Tin nhắn của giảng viên đã được gửi thành công.");
                }
                else
                {
                    MessageBox.Show("Không thể gửi tin nhắn của giảng viên.");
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
        public List<UCThoaiNhan> dsNhan(DeTai dt)
        {
            List<UCThoaiNhan> danhSachNhan = new List<UCThoaiNhan>();
            try
            {
                conn.Open();
                string query = @"SELECT * FROM TinNhanGV WHERE MaDT = @MaDT ORDER BY NgayGui, ThoiGianGui";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MaDT", dt.MaDeTai);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string thoigiangui = reader["ThoiGianGui"].ToString();
                    string ngaygui = reader["NgayGui"].ToString();
                    string noidung = reader["NoiDung"].ToString();

                    UCThoaiNhan uc = new UCThoaiNhan(noidung, thoigiangui, ngaygui);
                    danhSachNhan.Add(uc);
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
            return danhSachNhan;
        }
        public List<UCChoDiem> dsDiem(GiangVien gv)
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
            WHERE dt.magv = @TenGiangVien
        ";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@TenGiangVien", gv.MSGV);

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
        public List<string> LoadTenDT(GiangVien gv)
        {
            List<string> tenDeTais = new List<string>();

            try
            {
                conn.Open();
                string query = @"SELECT dt.TenDeTai
                             FROM DeTai dt
                             JOIN DangKy dk ON dt.MaDeTai = dk.MaDeTai
                             WHERE dt.magv = @MSGV";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MSGV", gv.MSGV);

                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string tenDeTai = reader["TenDeTai"].ToString();
                    tenDeTais.Add(tenDeTai);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ nếu cần
                MessageBox.Show("Lỗi khi tải tên đề tài: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return tenDeTais;
        }
        public DeTai TimDeTai(string tenDT)
        {
            DeTai deTai = null;

            try
            {
                conn.Open();
                string query = @"SELECT * FROM DeTai WHERE TenDeTai = @TenDeTai";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@TenDeTai", tenDT);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    string maDeTai = reader["MaDeTai"].ToString();
                    string tenDeTai = reader["TenDeTai"].ToString();
                    string tenGiangVien = reader["TenGiangVien"].ToString();
                    string theLoai = reader["TheLoai"].ToString();
                    string congNghe = reader["CongNghe"].ToString();
                    string moTa = reader["MoTa"].ToString();
                    bool trangThai = Convert.ToBoolean(reader["TrangThai"]);

                    deTai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, trangThai);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ nếu cần
                MessageBox.Show("Lỗi khi tìm đề tài: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return deTai;
        }
        public void ThemDiem(DeTai dt, string mssv, float diem, string nhanxet)
        {
            bool capNhatThanhCong = false;

            try
            {
                conn.Open();

                string queryCheckExistence = @"SELECT COUNT(*) FROM DiemSo WHERE MSSV = @MSSV AND MaDeTai = @MaDeTai";
                SqlCommand commandCheckExistence = new SqlCommand(queryCheckExistence, conn);
                commandCheckExistence.Parameters.AddWithValue("@MSSV", mssv);
                commandCheckExistence.Parameters.AddWithValue("@MaDeTai", dt.MaDeTai);
                int count = (int)commandCheckExistence.ExecuteScalar();

                if (count > 0)
                {
                    string queryUpdate = @"UPDATE DiemSo SET Diem = @Diem, NhanXet = @NhanXet WHERE MSSV = @MSSV AND MaDeTai = @MaDeTai";
                    SqlCommand commandUpdate = new SqlCommand(queryUpdate, conn);
                    commandUpdate.Parameters.AddWithValue("@MSSV", mssv);
                    commandUpdate.Parameters.AddWithValue("@MaDeTai", dt.MaDeTai);
                    commandUpdate.Parameters.AddWithValue("@Diem", diem);
                    commandUpdate.Parameters.AddWithValue("@NhanXet", nhanxet);

                    int rowsAffected = commandUpdate.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        capNhatThanhCong = true;
                }
                else 
                {
                    string queryInsert = @"INSERT INTO DiemSo (MSSV, MaDeTai, Diem, NhanXet) 
                                   VALUES (@MSSV, @MaDeTai, @Diem, @NhanXet)";

                    SqlCommand commandInsert = new SqlCommand(queryInsert, conn);
                    commandInsert.Parameters.AddWithValue("@MSSV", mssv);
                    commandInsert.Parameters.AddWithValue("@MaDeTai", dt.MaDeTai);
                    commandInsert.Parameters.AddWithValue("@Diem", diem);
                    commandInsert.Parameters.AddWithValue("@NhanXet", nhanxet);

                    int rowsAffected = commandInsert.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        capNhatThanhCong = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm/cập nhật điểm: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            if (capNhatThanhCong)
            {
                MessageBox.Show("Đã cập nhật/Thêm điểm thành công!");
            }
        }
        public List<Tuple<int, float>> SoLuongDiem(GiangVien gv)
        {
            List<Tuple<int, float>> result = new List<Tuple<int, float>>();

            try
            {
                conn.Open();

                string query = @"SELECT D.Diem, COUNT(*) AS SoLuong
                FROM DeTai DT
                INNER JOIN DiemSo D ON DT.MaDeTai = D.MaDeTai
                WHERE DT.magv = @MaGiangVien
                GROUP BY D.Diem";

                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@MaGiangVien",gv.MSGV);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int point = Convert.ToInt32(reader["Diem"]);
                    int studentCount = Convert.ToInt32(reader["SoLuong"]);

                    result.Add(new Tuple<int, float>(point, studentCount));
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi truy vấn cơ sở dữ liệu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
