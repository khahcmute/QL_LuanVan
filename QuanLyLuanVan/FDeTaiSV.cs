using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyLuanVan
{
    public partial class FDeTaiSV : Form
    {
        Form fcon;
        SinhVienDao svd = new SinhVienDao();
        List<UCDeTai> dt;
        List<UCDeTai> dtChoDuyet;
        SinhVien sinhVien;
        public FDeTaiSV(SinhVien sinhVien)
        {
            InitializeComponent();
            this.sinhVien = sinhVien;
        }

        private void btnThemDeTai_Click(object sender, EventArgs e)
        {
            FDangKyDeTai f = new FDangKyDeTai(sinhVien);
            f.FormClosedEvent += DangKy_FormClosedEvent;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }

        private void FDeTaiSV_Load(object sender, EventArgs e)
        {
            //cbTheLoai.DataSource = svd.LoadTL();
            cbTenGiangVien.DataSource = svd.LoadGV();
            Reset();
        }
        private void btnXem_Click(object sender, EventArgs e)
        {
            UCDeTai ucItem = (UCDeTai)sender;
            FDangKyDeTai f = new FDangKyDeTai(ucItem.DeTai, sinhVien);
            f.FormClosedEvent += DangKy_FormClosedEvent;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }

        private void btnXemChoDuyet_Click(object sender, EventArgs e)
        {
            UCDeTai ucItem = (UCDeTai)sender;
            FXemDTChoDuyet f = new FXemDTChoDuyet(ucItem.DeTai, sinhVien);
            f.FormClosedEvent += DangKy_FormClosedEvent;
            Control.OpenChildForm(ref fcon, f, pnlBody2);
        }

        private void DangKy_FormClosedEvent(object sender, EventArgs e)
        {
            Reset();
        }

        private void txbTimTheoTen_TextChanged(object sender, EventArgs e)
        {
            TimKiem();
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
        void updateChoDuyet(List<UCDeTai> ds)
        {
            dtChoDuyet = ds;
            flpChoDuyet.Controls.Clear();
            foreach (var i in dtChoDuyet)
            {
               i.btnXemClick += btnXemChoDuyet_Click;
                flpChoDuyet.Controls.Add(i);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        void Reset()
        {
            cbTenGiangVien.SelectedIndex = -1;
            cbTheLoai.SelectedIndex = -1;
            txbTimTheoTen.Text = "";
            updateDeTai(svd.LoadDT());
            updateChoDuyet(svd.LoadChoDuyet(sinhVien.MSSV));
        }

        private void cbTenGiangVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTenGiangVien.SelectedIndex != -1)
            {
                lblTenGiaoVien.SendToBack();
                TimKiem();
            }
            else
            {
                lblTenGiaoVien.BringToFront();
            }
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

            if (cbTenGiangVien.SelectedIndex == -1)
            {
                timTheoGiangVien = "";
            }
            else
            {
                timTheoGiangVien = cbTenGiangVien.SelectedItem.ToString();
            }

            if (cbTheLoai.SelectedIndex == -1)
            {
                timTheoTheLoai = "";
            }
            else
            {
                timTheoTheLoai = cbTheLoai.SelectedItem.ToString();
            }
            updateDeTai(svd.TimKiem(timTheoTen, timTheoGiangVien, timTheoTheLoai));
        }
    }
}
