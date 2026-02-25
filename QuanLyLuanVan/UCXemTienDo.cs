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
    public partial class UCXemTienDo : UserControl
    {
        DeTai deTai;
        int tienDo;
        SinhVien sv;
        GiangVienDao gvd = new GiangVienDao();
        SinhVienDao svd = new SinhVienDao();
        public event EventHandler<EventArgs> btnXemClick;
        public int TienDo { get { return tienDo; } }
        public DeTai DeTai { get { return deTai; } }
        public UCXemTienDo(DeTai deTai, int tienDo)
        {
            InitializeComponent();
            this.deTai = deTai;
            this.tienDo = tienDo;
        }

        private void UCXemTienDo_Load(object sender, EventArgs e)
        {
            if (deTai != null)
            {
                lblTenDeTai.Text = deTai.TenDeTai;
                lblSinhVien.Text = gvd.TenSV(deTai);
                lblMSSV.Text = gvd.MSSV(deTai);
                lblCongNghe.Text = "Công nghệ: " + deTai.CongNghe;
                lblMoTa.Text = deTai.MoTa;
                lblTheLoai.Text = "Thể loại: " + deTai.Theloai;
                cpbTienDo.Value = FTienDo(svd.GetNhiemVuCount(deTai.MaDeTai));
                if (cpbTienDo.Value == 100)
                {
                    cpbTienDo.ProgressColor = Color.Green;
                    cpbTienDo.ProgressColor2 = Color.Green;
                }
            }
        }

        private void cpbTienDo_ValueChanged(object sender, EventArgs e)
        {
            if (cpbTienDo.Value == 100)
            {
                panel2.BackColor = Color.Lime;
                cpbTienDo.ForeColor = Color.Lime;
                cpbTienDo.ProgressColor = Color.Lime;
                cpbTienDo.ProgressColor2 = Color.Lime;
            }
            else
            {
                if (cpbTienDo.Value >= 50 && cpbTienDo.Value <= 90)
                {
                    panel2.BackColor = Color.Gold;
                    cpbTienDo.ForeColor = Color.Gold;
                    cpbTienDo.ProgressColor = Color.Gold;
                    cpbTienDo.ProgressColor2 = Color.Gold;
                }
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            btnXemClick?.Invoke(this, EventArgs.Empty);
        }
        int FTienDo(Tuple<int, int> demNhiemVu)
        {
            if (demNhiemVu.Item2 == 0)
            {
                return 0;
            }
            else
            {
                return demNhiemVu.Item2 * 100 / demNhiemVu.Item1;
            }
        }
    }
}
