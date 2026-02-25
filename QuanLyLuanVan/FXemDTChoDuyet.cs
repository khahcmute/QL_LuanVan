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
    public partial class FXemDTChoDuyet : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        SinhVienDao svd = new SinhVienDao();
        DeTai deTai;
        SinhVien sv;
        public FXemDTChoDuyet(DeTai deTai, SinhVien sv)
        {
            InitializeComponent();
            this.deTai = deTai;
            this.sv = sv;
        }


        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FXemDTChoDuyet_Load(object sender, EventArgs e)
        {
            ucThongTinDeTai1.cbGiangVien.DataSource = svd.LoadGV();
            ucThongTinDeTai1.txbTenDeTai.Text = deTai.TenDeTai;
            ucThongTinDeTai1.cbGiangVien.SelectedIndex = ucThongTinDeTai1.cbGiangVien.FindString((deTai.TenGiangVien));
            ucThongTinDeTai1.cbTheLoai.SelectedIndex = ucThongTinDeTai1.cbTheLoai.FindString((deTai.Theloai));
            ucThongTinDeTai1.txbCongNghe.Text = deTai.CongNghe;
            ucThongTinDeTai1.txbMoTa.Text = deTai.MoTa;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tenDeTai = ucThongTinDeTai1.txbTenDeTai.Text;
            string tenGiangVien = ucThongTinDeTai1.cbGiangVien.GetItemText(ucThongTinDeTai1.cbGiangVien.SelectedItem);
            string theLoai = ucThongTinDeTai1.cbTheLoai.GetItemText(ucThongTinDeTai1.cbTheLoai.SelectedItem);
            string moTa = ucThongTinDeTai1.txbMoTa.Text;
            string congNghe = ucThongTinDeTai1.txbCongNghe.Text;
            DeTai dt = new DeTai(this.deTai.MaDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, true);
            if (dt != this.deTai)
            {
                svd.SuaThongTinDeTai(dt);
                this.Close();
            }
        }

        private void FXemDTChoDuyet_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            svd.XoaDTChoDuyet(sv.MSSV, deTai.MaDeTai);
            this.Close();
        }
    }
}
