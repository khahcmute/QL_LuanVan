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
    public partial class UCDeTaiCD : UserControl
    {
        public event EventHandler<EventArgs> btnXemClick;
        DeTai deTai;
        private string mssv;
        public DeTai DeTai
        {
            get { return deTai; }
        }
        public string MSSV
        {
            get { return mssv; }
        }
        public UCDeTaiCD()
        {
            InitializeComponent();
        }

        public UCDeTaiCD(string mssv, DeTai deTai)
        {
            this.mssv = mssv;
            this.deTai = deTai;
            InitializeComponent();
        }

        private void UCDeTaiCD_Load(object sender, EventArgs e)
        {
            if (deTai != null)
            {
                lblTenDeTai.Text = deTai.TenDeTai;
                lblTenGiangVien.Text = "Giảng viên: " + deTai.TenGiangVien;
                lblCongNghe.Text = "Công nghệ: " + deTai.CongNghe;
                lblMoTa.Text = deTai.MoTa;
                lblTheLoai.Text = "Thể loại: " + deTai.Theloai;
                cbTrangThai.Checked = deTai.TrangThai;
                lblmssv.Text = mssv;
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            btnXemClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
