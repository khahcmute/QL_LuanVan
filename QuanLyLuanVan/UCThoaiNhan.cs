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
    public partial class UCThoaiNhan : UserControl
    {
        string noidung;
        public string thoigiangui;
        public string ngaygui;
        public UCThoaiNhan(string noidung, string thoigiangui, string ngaygui)
        {
            this.noidung = noidung;
            this.thoigiangui = thoigiangui;
            this.ngaygui = ngaygui;
            InitializeComponent();
        }

        private void UCThoaiNhan_Load(object sender, EventArgs e)
        {
            txtHopThoai.Text = noidung;
            lblThoiGianGui.Text = thoigiangui;
            lblNgayGui.Text = ngaygui;
        }
    }
}
