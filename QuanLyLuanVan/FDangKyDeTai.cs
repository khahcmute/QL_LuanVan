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
    public partial class FDangKyDeTai : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        SinhVienDao svd = new SinhVienDao();
        DeTaiDao dtd = new DeTaiDao();
        DeTai detai;
        SinhVien sinhVien;
        public FDangKyDeTai(SinhVien sinhVien)
        {
            this.sinhVien = sinhVien;
            InitializeComponent();
        }
        public FDangKyDeTai(DeTai detai, SinhVien sinhVien)
        {
            this.detai = detai;
            this.sinhVien = sinhVien;
            InitializeComponent();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FDangKyDeTai_Load(object sender, EventArgs e)
        {
            ucThongTinDeTai1.cbGiangVien.DataSource = svd.LoadGV();
            ucThongTinDeTai1.cbGiangVien.SelectedIndex = -1;
            ucThongTinDeTai1.cbTheLoai.SelectedIndex = -1;
            if (this.detai != null)
            {
                ucThongTinDeTai1.txbTenDeTai.Text = detai.TenDeTai;
                ucThongTinDeTai1.cbGiangVien.SelectedIndex = ucThongTinDeTai1.cbGiangVien.FindString((detai.TenGiangVien));
                ucThongTinDeTai1.cbTheLoai.SelectedIndex = ucThongTinDeTai1.cbTheLoai.FindString((detai.Theloai));
                ucThongTinDeTai1.txbCongNghe.Text = detai.CongNghe;
                ucThongTinDeTai1.txbMoTa.Text = detai.MoTa;
                ucThongTinDeTai1.TatChinhSua();
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (this.detai != null)
            {
                if (svd.DangKy(sinhVien.MSSV, detai.MaDeTai))
                {
                    svd.ThemTienDo(sinhVien.MSSV, detai.MaDeTai, 0);
                };
                this.Close();
            }
            else
            {
                if (ucThongTinDeTai1.KiemTraThongTin())
                {
                    string maDeTai = dtd.TaoMaDT();
                    string tenDeTai = ucThongTinDeTai1.txbTenDeTai.Text;
                    string tenGiangVien = ucThongTinDeTai1.cbGiangVien.GetItemText(ucThongTinDeTai1.cbGiangVien.SelectedItem);
                    string theLoai = ucThongTinDeTai1.cbTheLoai.GetItemText(ucThongTinDeTai1.cbTheLoai.SelectedItem);
                    string congNghe = ucThongTinDeTai1.txbCongNghe.Text;
                    string moTa = ucThongTinDeTai1.txbMoTa.Text;
                    detai = new DeTai(maDeTai, tenDeTai, tenGiangVien, theLoai, congNghe, moTa, true);
                    if (svd.ThemChoDuyet(sinhVien.MSSV, detai))
                    {
                        MessageBox.Show("Đã gửi yêu cầu đăng ký. Hãy đợi phản hồi từ giáo viên!");
                    }
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void FDangKyDeTai_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
