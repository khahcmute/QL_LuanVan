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
    public partial class FDeTaiGV : Form
    {
        GiangVienDao gvd = new GiangVienDao();
        GiangVien giangVien;
        List<UCDeTai> dt;
        Form fcon;
        public FDeTaiGV(GiangVien giangVien)
        {
            InitializeComponent();
            this.giangVien = giangVien;
        }

        private void FDeTaiGV_Load(object sender, EventArgs e)
        {
            cbTheLoai.DataSource = gvd.LoadTL();
            cbTheLoai.SelectedIndex = -1;
            updateDeTai(gvd.LoadDT(giangVien));
        }
        void updateDeTai(List<UCDeTai> ds)
        {
            dt = ds;
            flpDeTai.Controls.Clear();
            foreach (var i in dt)
            {
                i.btnXemClick += btnXem_Click;
                flpDeTai.Controls.Add(i);
            }
        }
        void TimKiem()
        {
            string timTheoTen;
            string timTheoGiangVien;
            string timTheoTheLoai;
            if (String.IsNullOrEmpty(txbTimTheoTen.Text))
            {
                timTheoTen = "";
            }
            else
            {
                timTheoTen = txbTimTheoTen.Text;
            }
            timTheoGiangVien = giangVien.Ten;
            if (cbTheLoai.SelectedIndex == -1)
            {
                timTheoTheLoai = "";
            }
            else
            {
                timTheoTheLoai = cbTheLoai.SelectedItem.ToString();
            }
            updateDeTai(gvd.TimKiem(timTheoTen, timTheoGiangVien, timTheoTheLoai));
        }

        private void txbTimTheoTen_TextChanged(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void cbTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTheLoai.SelectedIndex != -1)
            {
                lblTheLoai.SendToBack();
                TimKiem();
            }
            else
            {
                lblTheLoai.BringToFront();
            }
        }

        private void FormConClosedEvent(object sender, EventArgs e)
        {
            updateDeTai(gvd.LoadDT(giangVien));
        }

        private void btnThemDeTai_Click(object sender, EventArgs e)
        {
            FThemDeTai f = new FThemDeTai(giangVien);
            f.FormClosedEvent += FormConClosedEvent;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cbTheLoai.SelectedIndex = -1;
            txbTimTheoTen.Text = "";
            dt = gvd.LoadDT(giangVien);
            updateDeTai(gvd.LoadDT(giangVien));
        }
        private void btnXem_Click(object sender, EventArgs e)
        {
            UCDeTai ucItem = (UCDeTai)sender;
            FThayDoiDeTai f = new FThayDoiDeTai(ucItem.DeTai, giangVien);
            f.FormClosedEvent += FormConClosedEvent;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }
    }
}
