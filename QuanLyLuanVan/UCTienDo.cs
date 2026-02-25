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
    public partial class UCTienDo : UserControl
    {
        public event EventHandler<EventArgs> btnCapNhatClick;
        DeTai deTai;
        int tienDo;
        SinhVienDao svd= new SinhVienDao();
        public int TienDo { get { return tienDo; } }
        public DeTai DeTai { get { return deTai; } }
        public UCTienDo(DeTai deTai, int tienDo)
        {
            InitializeComponent();
            this.deTai = deTai;
            this.tienDo = tienDo;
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
                    btnXem.FillColor = Color.Gold;
                }
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            btnCapNhatClick?.Invoke(this, EventArgs.Empty);
        }

        public void CapNhatTienDo()
        {
            tienDo += 10;
            cpbTienDo.Value = tienDo;
        }
        private void UCTienDo_Load(object sender, EventArgs e)
        {
            if (deTai != null)
            {
                lblTenDeTai.Text = deTai.TenDeTai;
                lblTenGiangVien.Text = "Giảng viên: " + deTai.TenGiangVien;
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
        int FTienDo(Tuple<int, int> demNhiemVu)
        {
            if (demNhiemVu.Item2 == 0)
            {
                return 0;
            }
            else
            {
                return demNhiemVu.Item2 *100/ demNhiemVu.Item1;
            }
        }
    }
}
