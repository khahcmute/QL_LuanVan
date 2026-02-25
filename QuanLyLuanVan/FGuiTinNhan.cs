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
    public partial class FGuiTinNhan : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        GiangVien gv;
        GiangVienDao gvd = new GiangVienDao();
        public FGuiTinNhan(GiangVien gv)
        {
            this.gv = gv;
            InitializeComponent();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGui_Click(object sender, EventArgs e)
        {
            string magv = gv.MSGV;
            string tieude = txtTieuDe.Text;
            string noidung = txtNoiDung.Text;
            DateTime thoigian = DateTime.Now;
            TinNhan tn = new TinNhan(magv, tieude, noidung, thoigian);
            gvd.GuiTinNhan(tn);
            this.Close();
        }

        private void FGuiTinNhan_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
