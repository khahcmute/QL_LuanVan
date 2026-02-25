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
    public partial class FXemNhiemVu : Form
    {
        DeTai deTai;
        GiangVien gv;
        List<UCNhiemVu> dsNhiemVu;
        GiangVienDao gvd = new GiangVienDao();
        NhiemVu nv;
        Form fcon;
        public FXemNhiemVu(DeTai deTai, GiangVien gv)
        {
            this.deTai = deTai;
            this.gv = gv;
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void updateNhiemVu(List<UCNhiemVu> dsNhiemVus)
        {
            flpNhiemVu.Controls.Clear();
            foreach (var i in dsNhiemVus)
            {
                flpNhiemVu.Controls.Add(i);
            }
        }

        private void FXemNhiemVu_Load(object sender, EventArgs e)
        {
            UpdateTenNV(gvd.LoadTenNV(deTai));
            updateNhiemVu(gvd.DSNhiemVu(deTai.MaDeTai));
            lblTenDeTai.Text = deTai.TenDeTai;
        }
        void UpdateTenNV(List<string> ds)
        {
            foreach (var i in ds)
            {
                cbTenNhiemVu.Items.Add(i);
            }
        }
        private void btnThemNhiemVu_Click(object sender, EventArgs e)
        {
            FThemNhiemVu f = new FThemNhiemVu(deTai, gv);
            f.FormClosedEvent += FThemClosedEvent;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }

        private void FThemClosedEvent(object sender, EventArgs e)
        {
            FXemNhiemVu_Load(this, EventArgs.Empty);
        }
        private void cbTenNhiemVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTenNhiemVu.SelectedIndex != -1)
            {
                string selectedTaskName = cbTenNhiemVu.SelectedItem.ToString();
                nv = gvd.TimNhiemVu(selectedTaskName);
                lblTen.SendToBack();
            }
            else
            {
                lblTen.BringToFront();
            }
        }

        private void btnThayDoi_Click(object sender, EventArgs e)
        {
            string selectedTaskName = cbTenNhiemVu.SelectedItem.ToString();
            nv = gvd.TimNhiemVu(selectedTaskName);
            FThayDoiNhiemVu f = new FThayDoiNhiemVu(nv, gv);
            f.FormClosedEvent += FThemClosedEvent;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }

        private void btnTinNhan_Click(object sender, EventArgs e)
        {
            Control.OpenChildForm(ref fcon,new FTinNhanGV(gv,deTai), pnlBody);
        }
    }
}
