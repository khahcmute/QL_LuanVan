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
    public partial class UCThongTinDeTai : UserControl
    {
        public UCThongTinDeTai()
        {
            InitializeComponent();
        }

        private void UCThongTinDeTai_Load(object sender, EventArgs e)
        {
        }

        public void TatChinhSua()
        {
            txbTenDeTai.ReadOnly = true;
            txbMoTa.ReadOnly = true;
            txbCongNghe.ReadOnly = true;
            cbGiangVien.Enabled = false;
            cbTheLoai.Enabled = false;
        }

        private void cbTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTheLoai.SelectedIndex != -1)
            {
                lblTheLoai.SendToBack();
            }
            else
            {
                lblTheLoai.BringToFront();
            }
        }

        private void cbGiangVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbGiangVien.SelectedIndex != -1)
            {
                lblGiangVien.SendToBack();
            }
            else
            {
                lblGiangVien.BringToFront();
            }
        }

        private void cbGiangVien_DropDown(object sender, EventArgs e)
        {
            lblGiangVien.SendToBack();
        }

        private void cbTheLoai_DropDown(object sender, EventArgs e)
        {
            lblTheLoai.SendToBack();
        }
        
        public bool KiemTraThongTin()
        {
            if (String.IsNullOrEmpty(txbCongNghe.Text))
                return false;
            if(string.IsNullOrEmpty(txbMoTa.Text))
                return false;
            if(string.IsNullOrEmpty(txbTenDeTai.Text)) 
                return false;
            if(cbGiangVien.SelectedIndex == -1)
                return false;
            if(cbTheLoai.SelectedIndex == -1)
                return false;
            return true;
        }
    }
}
