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
    public partial class FGiangVien : Form
    {
        GiangVien giangVien;
        Form fcon;
        DeTaiDao dt;
        GiangVienDao gvd = new GiangVienDao();
        public FGiangVien(GiangVien giangVien)
        {
            InitializeComponent();
            this.giangVien = giangVien;
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlThongTin_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
            Control.OpenChildForm(ref fcon, new FThongTinCaNhan(giangVien), pnlBody);
        }

        private void FGiangVien_Load(object sender, EventArgs e)
        {
            Control.OpenChildForm(ref fcon, new FThongTinCaNhan(giangVien), pnlBody);
            lblUsername.Text = giangVien.Ten;
            bool hasData = gvd.KiemTraDeTaiChoDuyetRong(giangVien.Ten);
            HienThiThongBao(this, EventArgs.Empty);
        }
        private void HienThiThongBao(object sender, EventArgs e)
        {
            bool hasData = gvd.KiemTraDeTaiChoDuyetRong(giangVien.Ten);
            if (hasData == true)
            {
                pcThongBao.SendToBack();
            }
            else
            {
                pcThongBao.BringToFront();
            }
        }
        private void btnDeTai_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "ĐỀ TÀI CỦA BẠN";
            Control.OpenChildForm(ref fcon, new FDeTaiGV(giangVien), pnlBody);
        }

        private void btnDuyetDeTai_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "DUYỆT ĐỀ TÀI";
            FDeTaiChoDuyet f = new FDeTaiChoDuyet(giangVien);
            f.HienThiTB += HienThiThongBao;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }

        private void btnTinNhan_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "THÔNG BÁO";
            Control.OpenChildForm(ref fcon, new FTinNhan(giangVien), pnlBody);
        }

        private void btnXemTienDo_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "Tiến độ";
            Control.OpenChildForm(ref fcon, new FXemTienDo(giangVien), pnlBody);
        }

        private void btnDiemSo_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "Điểm số";
            Control.OpenChildForm(ref fcon,new FChoDiem(giangVien),pnlBody);
        }
    }
}
