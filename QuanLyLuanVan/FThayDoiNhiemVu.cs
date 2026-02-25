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
    public partial class FThayDoiNhiemVu : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        private NhiemVu nv;
        GiangVienDao gvd = new GiangVienDao();
        private GiangVien gv;

        Form fcon;
        public FThayDoiNhiemVu(NhiemVu nv, GiangVien gv)
        {
            InitializeComponent();
            this.nv = nv;
            this.gv = gv;
        }

        private void FThayDoiNhiemVu_Load(object sender, EventArgs e)
        {
            if (nv != null)
            {
                ucThemNhiemVu1.lblTieuDe.Text = "THAY ĐỔI NHIỆM VỤ";
                ucThemNhiemVu1.txbTenNhiemVu.Text = nv.TenTask;
                ucThemNhiemVu1.dtpThoiHan.Value = nv.ThoiHan;
                ucThemNhiemVu1.txbMoTa.Text = nv.MoTa;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            gvd.SuaNhiemVu(nv.TenTask, ucThemNhiemVu1.txbTenNhiemVu.Text, ucThemNhiemVu1.dtpThoiHan.Value, ucThemNhiemVu1.txbMoTa.Text, gv.MSGV);
            this.Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            gvd.XoaNhiemVu(nv.TenTask, gv.MSGV);
            this.Close();
        }

        private void FThayDoiNhiemVu_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
