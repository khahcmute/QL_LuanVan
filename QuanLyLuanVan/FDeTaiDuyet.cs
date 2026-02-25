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
    public partial class FDeTaiDuyet : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        GiangVienDao gvd = new GiangVienDao();
        SinhVienDao svd = new SinhVienDao();
        DeTaiDao dtd = new DeTaiDao();
        DeTai detai;
        GiangVien gv;
        string mssv;
        Form fcon;
        public FDeTaiDuyet(GiangVien gv)
        {
            this.gv = gv;
            InitializeComponent();
        }
        public FDeTaiDuyet(DeTai detai, GiangVien gv, string mssv)
        {
            this.detai = detai;
            this.gv = gv;
            this.mssv = mssv;
            InitializeComponent();
        }

        private void FDeTaiDuyet_Load(object sender, EventArgs e)
        {
            ucThongTinDeTai1.cbTheLoai.DataSource = gvd.LoadTL();
            if (!string.IsNullOrEmpty(gv.Ten))
            {
                List<string> listTenGiangVien = new List<string>() { gv.Ten };

                ucThongTinDeTai1.cbGiangVien.DataSource = listTenGiangVien;
            }
            else
            {
                MessageBox.Show("Không có tên giảng viên để hiển thị!");
            }
            ucThongTinDeTai1.cbGiangVien.SelectedIndex = -1;
            ucThongTinDeTai1.cbTheLoai.SelectedIndex = -1;
            if (this.detai != null)
            {
                ucThongTinDeTai1.txbTenDeTai.Text = detai.TenDeTai;
                ucThongTinDeTai1.cbGiangVien.SelectedIndex = ucThongTinDeTai1.cbGiangVien.FindString((detai.TenGiangVien));
                ucThongTinDeTai1.cbTheLoai.SelectedIndex = ucThongTinDeTai1.cbTheLoai.FindString((detai.Theloai));
                ucThongTinDeTai1.txbCongNghe.Text = detai.CongNghe;
                ucThongTinDeTai1.txbMoTa.Text = detai.MoTa;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKhongDuyet_Click(object sender, EventArgs e)
        {
            gvd.KhongDuyet(mssv, detai.MaDeTai);
            this.Close();
        }

        private void btnDuyet_Click(object sender, EventArgs e)
        {
            gvd.Duyet(gv.MSGV,mssv,detai.MaDeTai);
            this.Close();
        }

        private void FDeTaiDuyet_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
