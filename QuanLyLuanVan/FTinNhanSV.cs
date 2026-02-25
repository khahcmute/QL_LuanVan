using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyLuanVan
{
    public partial class FTinNhanSV : Form
    {
        GiangVienDao gvd = new GiangVienDao();
        SinhVienDao svd = new SinhVienDao();
        List<UCThoaiGui> ds = new List<UCThoaiGui>();
        DeTai dt;
        Form fcon;
        SinhVien sv;
        public FTinNhanSV(SinhVien sv, DeTai dt)
        {
            InitializeComponent();
            ucChat1.btnXoaClick += btnXoa_Click;
            ucChat1.btnGuiClick += btnGui_Click;
            this.sv = sv;
            this.dt = dt;
        }
        void updateThoai(List<UCThoaiGui> dsGui, List<UCThoaiNhan> ds)
        {
            int indexGui = 0;
            int indexNhan = 0;

            // Xóa tất cả các tin nhắn cũ trong flpTinNhan
            ucChat1.flpTinNhan.Controls.Clear();

            // Lặp qua từng tin nhắn trong cả hai danh sách dsGui và ds
            while (indexGui < dsGui.Count || indexNhan < ds.Count)
            {
                // Nếu cả hai danh sách còn tin nhắn
                if (indexGui < dsGui.Count && indexNhan < ds.Count)
                {
                    DateTime thoiGianGui = DateTime.Parse(dsGui[indexGui].thoigiangui);
                    DateTime thoiGianNhan = DateTime.Parse(ds[indexNhan].thoigiangui);

                    DateTime ngayGui = DateTime.Parse(dsGui[indexGui].ngaygui);
                    DateTime ngayNhan = DateTime.Parse(ds[indexNhan].ngaygui);

                    // So sánh ngày gửi
                    int resultNgay = DateTime.Compare(ngayGui, ngayNhan);

                    if (resultNgay == 0)
                    {
                        // Nếu ngày gửi bằng nhau, so sánh thời gian gửi
                        if (thoiGianGui > thoiGianNhan)
                        {
                            ucChat1.flpTinNhan.Controls.Add(ds[indexNhan]);
                            indexNhan++;
                        }
                        else
                        {
                            ucChat1.flpTinNhan.Controls.Add(dsGui[indexGui]);
                            indexGui++;
                        }
                    }
                    else if (resultNgay > 0)
                    {
                        ucChat1.flpTinNhan.Controls.Add(ds[indexNhan]);
                        indexNhan++;
                    }
                    else
                    {
                        ucChat1.flpTinNhan.Controls.Add(dsGui[indexGui]);
                        indexGui++;
                    }
                }
                // Nếu chỉ còn tin nhắn trong danh sách dsGui
                else if (indexGui < dsGui.Count)
                {
                    ucChat1.flpTinNhan.Controls.Add(dsGui[indexGui]);
                    indexGui++;
                }
                // Nếu chỉ còn tin nhắn trong danh sách ds
                else if (indexNhan < ds.Count)
                {
                    ucChat1.flpTinNhan.Controls.Add(ds[indexNhan]);
                    indexNhan++;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnGui_Click(object sender, EventArgs e)
        {
            svd.ThemTinNhanSV(sv, dt, ucChat1.txtGuiTin.Text);
            ucChat1.txtGuiTin.Clear();
            updateThoai(svd.dsNhan(dt), gvd.dsNhan(dt));
        }

        private void FTinNhanSV_Load(object sender, EventArgs e)
        {
            if (dt != null)
            {
                updateThoai(svd.dsNhan(dt), gvd.dsNhan(dt));
                ucChat1.lblTen.Text = dt.TenGiangVien;
                ucChat1.txtGuiTin.PlaceholderText = "Tin nhắn gửi tới " + dt.TenGiangVien;
            }
        }
    }
}
