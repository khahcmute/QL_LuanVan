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
    public partial class FDangNhap : Form
    {
        TaiKhoanDao tkd = new TaiKhoanDao();
        public FDangNhap()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(rdbLecturer.Checked) 
            {
                GiangVien gv = tkd.DangNhapGV(txbUsername.Text, txbPassword.Text);
                if (gv != null)
                {
                    FGiangVien f = new FGiangVien(gv);
                    f.ShowDialog();
                }
            }
            else
            {
                SinhVien sv = tkd.DangNhapSV(txbUsername.Text, txbPassword.Text);
                if(sv != null) 
                { 
                    FSinhVien f = new FSinhVien(sv);
                    f.ShowDialog();
                }
            }
        }
    }
}
