using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace QuanLyLuanVan
{
    public partial class UCDeTai : UserControl
    {
        public event EventHandler<EventArgs> btnXemClick;
        DeTai deTai;
        public DeTai DeTai
        {
            get {return deTai;}
        }
        public UCDeTai()
        {
            InitializeComponent();
        }

        public UCDeTai(DeTai deTai)
        {
            this.deTai = deTai;
            InitializeComponent();
        }


        private void btnDangKy_Click(object sender, EventArgs e)
        {
            btnXemClick?.Invoke(this, EventArgs.Empty);
        }

        private void UCDeTai_Load(object sender, EventArgs e)
        {
            if (deTai != null)
            {
                lblTenDeTai.Text = deTai.TenDeTai;
                lblTenGiangVien.Text = "Giảng viên: " + deTai.TenGiangVien;
                lblCongNghe.Text = "Công nghệ: " + deTai.CongNghe;
                lblMoTa.Text = deTai.MoTa;
                lblTheLoai.Text = "Thể loại: " + deTai.Theloai;
                cbTrangThai.Checked = deTai.TrangThai;
            }
        }
    }
}
