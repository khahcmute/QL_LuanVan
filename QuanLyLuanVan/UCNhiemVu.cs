using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace QuanLyLuanVan
{
    public partial class UCNhiemVu : UserControl
    {
        SinhVienDao svd = new SinhVienDao();
        //public event EventHandler<EventArgs> btnChiTietClick;
        NhiemVu nhiemVu;
        public UCNhiemVu(NhiemVu nhiemVu)
        {
            this.nhiemVu = nhiemVu;
            InitializeComponent();
        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            //btnChiTietClick?.Invoke(this, EventArgs.Empty);
            if (this.Size == new System.Drawing.Size(987, 210))
            {
                this.Size = new System.Drawing.Size(987, 60);
            }
            else
            {
                this.Size = new System.Drawing.Size(987, 210);
                txbMoTa.BringToFront();
            }
        }
        private void btnTinNhan_Click(object sender, EventArgs e)
        {
            if (this.Size == new System.Drawing.Size(987, 554))
            {
                this.Size = new System.Drawing.Size(987, 60);
            }
            else
            {
                this.Size = new System.Drawing.Size(987, 554);
                txbMoTa.SendToBack();
            }
        }

        private void UCNhiemVu_Load(object sender, EventArgs e)
        {
            lblTenNhiemVu.Text = nhiemVu.TenTask;
            lblThoiHan.Text = nhiemVu.ThoiHan.ToString();
            txbMoTa.Text = nhiemVu.MoTa;
            if (nhiemVu.TrangThai == false)
            {
                ChuaHoaThanh();
            }
            else
            {
                HoanThanh();
            }
            TimeSpan tgConLai = nhiemVu.ThoiHan - new DateTime(2024, 5, 21);
            lblConLai.Text = "Còn " + tgConLai.Days.ToString() + " ngày " + tgConLai.Hours.ToString() + " giờ " + tgConLai.Minutes.ToString() + " phút";
            this.Size = new System.Drawing.Size(987, 60);
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            if (btnHoanThanh.Text == "Mark as done")
            {
                HoanThanh();
            }
        }

        void HoanThanh()
        {
            lblTrangThai.Text = "Hoan thanh";
            btnHoanThanh.ForeColor = Color.Lime;
            btnHoanThanh.Text = "Done";
            btnHoanThanh.BorderColor = Color.Lime;
            btnHoanThanh.Image = Properties.Resources.icons8_check_64;
            svd.HoanThanhNhiemVu(nhiemVu.TenTask);
        }
        void ChuaHoaThanh()
        {
            lblTrangThai.Text = "Chua hoan thanh";
            btnHoanThanh.ForeColor = Color.White;
            btnHoanThanh.Text = "Mark as done";
            btnHoanThanh.BorderColor = Color.White;
            btnHoanThanh.Image = null;
        }

        private void btnNopBai_Click_1(object sender, EventArgs e)
        {

        }
    }
}
