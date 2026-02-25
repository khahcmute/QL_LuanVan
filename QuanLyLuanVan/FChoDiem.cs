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
    public partial class FChoDiem : Form
    {
        GiangVienDao gvd = new GiangVienDao();
        GiangVien gv;
        Form fcon;
        public FChoDiem(GiangVien gv)
        {
            this.gv = gv;
            InitializeComponent();
        }

        private void FChoDiem_Load(object sender, EventArgs e)
        {
            UpdateTenDT(gvd.LoadTenDT(gv));
            updateDiemSo(gvd.dsDiem(gv));
        }
        void updateDiemSo(List<UCChoDiem> dsDiems)
        {
            flpDiem.Controls.Clear();
            foreach (var i in dsDiems)
            {
                flpDiem.Controls.Add(i);
            }
        }

        private void btnChamDiem_Click(object sender, EventArgs e)
        {
            if (cbTenNhiemVu.SelectedIndex != -1)
            {
                string tenDeTai = cbTenNhiemVu.Text;
                FChoDiemGV f = new FChoDiemGV(gvd.TimDeTai(tenDeTai));
                f.FormClosedEvent += FChoDiem_Load;
                Control.OpenChildForm(ref fcon, f, pnlBody);
            }
            else
            {
                MessageBox.Show("Hãy chọn đề tài cần cho điểm!");
            }
        }
        void UpdateTenDT(List<string> ds)
        {
            foreach (var i in ds)
            {
                cbTenNhiemVu.Items.Add(i);
            }
        }

        private void cbTenNhiemVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTenNhiemVu.SelectedIndex != -1)
            {
                lblTen.SendToBack();
            }
            else
            {
                lblTen.BringToFront();
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            Control.OpenChildForm(ref fcon,new FThongKe(gv), pnlBody);
        }
    }
}
