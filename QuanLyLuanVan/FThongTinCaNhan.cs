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
    public partial class FThongTinCaNhan : Form
    {
        SinhVien sv;
        GiangVien gv;
        public FThongTinCaNhan(SinhVien sv)
        {
            InitializeComponent();
            this.sv = sv;
        }
        
        public FThongTinCaNhan(GiangVien gv) 
        {
            InitializeComponent();
            this.gv = gv;
        }
        private void FPersonInfor_Load(object sender, EventArgs e)
        {
            if(sv != null)
            {
                txbHoTen.Text = sv.Ten;
                txbMa.Text = sv.MSSV;
                txbDiaChi.Text = sv.Diachi;
                txbCCCD.Text = sv.CCCD;
                txbEmail.Text = sv.Email;
                txbSDT.Text = sv.SoDienThoai;
                dtpNgaySinh.Value = sv.NgaySinh;
                cbChucVu.SelectedIndex = cbChucVu.FindString("Sinh Viên");
                cbGioiTinh.SelectedIndex = cbGioiTinh.FindString((sv.GioiTinh));
                cbQueQuan.SelectedIndex = cbQueQuan.FindString((sv.QueQuan));
            }
            else
            {
                txbHoTen.Text = gv.Ten;
                txbMa.Text = gv.MSGV;
                txbDiaChi.Text = gv.Diachi;
                txbCCCD.Text = gv.CCCD;
                txbEmail.Text = gv.Email;
                txbSDT.Text = gv.SoDienThoai;
                dtpNgaySinh.Value = gv.NgaySinh;
                cbChucVu.SelectedIndex = cbChucVu.FindString("Giảng Viên");
                cbGioiTinh.SelectedIndex = cbGioiTinh.FindString((gv.GioiTinh));
                cbQueQuan.SelectedIndex = cbQueQuan.FindString((gv.QueQuan));
            }
        }
    }
}
