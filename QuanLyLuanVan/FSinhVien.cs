using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace QuanLyLuanVan
{
    public partial class FSinhVien : Form
    {
        Form fcon;
        Guna2Button btn;
        SinhVien sinhVien;
        public FSinhVien(SinhVien sinhVien)
        {
            InitializeComponent();
            this.sinhVien = sinhVien;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (fcon != null)
            {
                fcon.Close();
            }
            this.Close();
        }

        private void btnDeTai_Click(object sender, EventArgs e)
        {
            Control.OpenChildForm(ref fcon, new FDeTaiSV(sinhVien), pnlBody);
            lblTieuDe.Text = "ĐĂNG KÝ ĐỀ TÀI";
        }

        private void pnlThongTin_Click(object sender, EventArgs e)
        {
            Control.OpenChildForm(ref fcon, new FThongTinCaNhan(sinhVien), pnlBody);
            lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
        }

        private void FSinhVien_Load(object sender, EventArgs e)
        {
            lblUsername.Text = sinhVien.Ten;
            Control.OpenChildForm(ref fcon, new FThongTinCaNhan(sinhVien), pnlBody);
            lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
        }

        private void btnTienDo_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "TIẾN ĐỘ";
            Control.OpenChildForm(ref fcon, new FTienDo(sinhVien), pnlBody);
        }

        private void btnThongBao_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "THÔNG BÁO";
            Control.OpenChildForm(ref fcon, new FThongBao(sinhVien), pnlBody);
        }

        private void btnNopBai_Click(object sender, EventArgs e)
        {
            lblTieuDe.Text = "Xem điểm";
            Control.OpenChildForm(ref fcon, new FXemDiem(sinhVien), pnlBody);
        }
    }
}
