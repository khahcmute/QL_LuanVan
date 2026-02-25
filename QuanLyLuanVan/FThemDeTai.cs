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
    public partial class FThemDeTai : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        GiangVienDao gvd = new GiangVienDao();
        DeTaiDao dtd = new DeTaiDao();
        DeTai detai;
        GiangVien gv;
        Form fcon;
        public FThemDeTai(GiangVien gv)
        {
            this.gv = gv;
            InitializeComponent();
        }
        public FThemDeTai(DeTai detai, GiangVien gv)
        {
            this.detai = detai;
            this.gv = gv;
            InitializeComponent();
        }
        private void FThemDeTai_Load(object sender, EventArgs e)
        {
            List<string> listTenGiangVien = new List<string>() { gv.Ten };
            ucThongTinDeTai1.cbGiangVien.DataSource = listTenGiangVien;
            ucThongTinDeTai1.cbGiangVien.SelectedIndex = 0;
            ucThongTinDeTai1.cbTheLoai.SelectedIndex = -1;
            if (this.detai != null)
            {
                ucThongTinDeTai1.txbTenDeTai.Text = detai.TenDeTai;
                ucThongTinDeTai1.cbGiangVien.SelectedIndex = ucThongTinDeTai1.cbGiangVien.FindString((detai.TenGiangVien));
                ucThongTinDeTai1.cbTheLoai.SelectedIndex = ucThongTinDeTai1.cbTheLoai.FindString((detai.Theloai));
                ucThongTinDeTai1.txbCongNghe.Text = detai.CongNghe;
                ucThongTinDeTai1.txbMoTa.Text = detai.MoTa;
                ucThongTinDeTai1.TatChinhSua();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maDeTai = dtd.TaoMaDT();
            string tenDeTai = ucThongTinDeTai1.txbTenDeTai.Text;
            string tenGiangVien = ucThongTinDeTai1.cbGiangVien.GetItemText(ucThongTinDeTai1.cbGiangVien.SelectedItem);
            string theLoai = ucThongTinDeTai1.cbTheLoai.GetItemText(ucThongTinDeTai1.cbTheLoai.SelectedItem);
            string congNghe = ucThongTinDeTai1.txbCongNghe.Text;
            string moTa = ucThongTinDeTai1.txbMoTa.Text;
            gvd.Them(maDeTai, tenGiangVien, tenDeTai, theLoai, congNghe, moTa,gv.MSGV);
        }

        private void FThemDeTai_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
