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
    public partial class FNhiemVuSV : Form
    {
        DeTai deTai;
        List<UCNhiemVu> dsNhiemVu;
        SinhVienDao svd = new SinhVienDao();
        Form fcon;
        SinhVien sv;
        public FNhiemVuSV(SinhVien sv, DeTai deTai)
        {
            InitializeComponent();
            this.deTai = deTai;
            this.sv = sv;
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void updateNhiemVu(List<UCNhiemVu> dsNhiemVus)
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (var i in dsNhiemVus)
            {
                flowLayoutPanel1.Controls.Add(i);
            }
        }

        private void btnTinNhan_Click(object sender, EventArgs e)
        {
            Control.OpenChildForm(ref fcon, new FTinNhanSV(sv, deTai), pnlBody);
        }

        private void FNhiemVuSV_Load(object sender, EventArgs e)
        {
            updateNhiemVu(svd.DSNhiemVu(deTai.MaDeTai));
            lblTenDeTai.Text = deTai.TenDeTai;
        }
    }
}
