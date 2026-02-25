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
    public partial class FThemNhiemVu : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        GiangVienDao gvd = new GiangVienDao();
        DeTai dt;
        GiangVien gv;
        public FThemNhiemVu(DeTai dt, GiangVien gv)
        {
            this.dt = dt;
            this.gv = gv;
            InitializeComponent();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenTask = ucThemNhiemVu1.txbTenNhiemVu.Text;
            DateTime dateTime = ucThemNhiemVu1.dtpThoiHan.Value;
            string moTa = ucThemNhiemVu1.txbMoTa.Text;
            string maDeTai = dt.MaDeTai.ToString();
            bool trangThai = false;
            NhiemVu nv = new NhiemVu(gv.MSGV, trangThai, tenTask, dateTime, moTa, maDeTai);
            gvd.ThemNhiemVu(nv);
            this.Close();
        }

        private void FThemNhiemVu_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
