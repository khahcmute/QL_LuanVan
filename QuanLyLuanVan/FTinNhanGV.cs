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
    public partial class FTinNhanGV : Form
    {
        GiangVienDao gvd = new GiangVienDao();
        SinhVienDao svd = new SinhVienDao();
        GiangVien gv;
        List<UCThoaiGui> ds = new List<UCThoaiGui>();
        DeTai dt;
        Form fcon;
        public FTinNhanGV(GiangVien gv, DeTai dt)
        {
            InitializeComponent();
            this.gv = gv;
            this.dt = dt;
            ucChat1.btnXoaClick += btnXoa_Click;
            ucChat1.btnGuiClick += btnGui_Click;
        }
        private void FTinNhanGV_Load(object sender, EventArgs e)
        {
            if (dt != null) 
            {
                updateThoai(gvd.dsGui(dt),svd.dsGui(dt));
                ucChat1.lblTen.Text = gvd.TenSV(dt);
                ucChat1.txtGuiTin.PlaceholderText = "Tin nhắn gửi tới " + gvd.TenSV(dt);
            }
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
            gvd.ThemTinNhanGV(gv, dt, ucChat1.txtGuiTin.Text);
            ucChat1.txtGuiTin.Clear();
            updateThoai(gvd.dsGui(dt), svd.dsGui(dt));
        }
    }
}
