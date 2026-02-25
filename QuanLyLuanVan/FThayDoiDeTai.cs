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
    public partial class FThayDoiDeTai : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        GiangVienDao gvd = new GiangVienDao();
        DeTaiDao dtd = new DeTaiDao();
        DeTai detai;
        GiangVien gv;
        Form fcon;
        public FThayDoiDeTai(GiangVien gv)
        {
            this.gv = gv;
            InitializeComponent();
        }
        public FThayDoiDeTai(DeTai detai, GiangVien gv)
        {
            this.detai = detai;
            this.gv = gv;
            InitializeComponent();
        }
        private void FThayDoiDeTai_Load(object sender, EventArgs e)
        {
            List<string> listTenGiangVien = new List<string>() { gv.Ten };
            ucThongTinDeTai1.cbGiangVien.DataSource = listTenGiangVien;
            ucThongTinDeTai1.cbGiangVien.SelectedIndex = -1;
            ucThongTinDeTai1.cbTheLoai.SelectedIndex = -1;
            if (this.detai != null)
            {
                ucThongTinDeTai1.txbTenDeTai.Text = detai.TenDeTai;
                ucThongTinDeTai1.cbGiangVien.SelectedIndex = ucThongTinDeTai1.cbGiangVien.FindString((detai.TenGiangVien));
                ucThongTinDeTai1.cbTheLoai.SelectedIndex = ucThongTinDeTai1.cbTheLoai.FindString((detai.Theloai));
                ucThongTinDeTai1.txbCongNghe.Text = detai.CongNghe;
                ucThongTinDeTai1.txbMoTa.Text = detai.MoTa;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (detai != null)
            {
                string tenGiangVien = ucThongTinDeTai1.cbGiangVien.SelectedItem.ToString();
                string tenDeTai = ucThongTinDeTai1.txbTenDeTai.Text;
                string theLoai = ucThongTinDeTai1.cbTheLoai.SelectedItem.ToString();
                string congNghe = ucThongTinDeTai1.txbCongNghe.Text;
                string moTa = ucThongTinDeTai1.txbMoTa.Text;

                gvd.Sua(tenGiangVien, tenDeTai, theLoai, congNghe, moTa);

                MessageBox.Show("Đã sửa đề tài thành công!");

                // Cập nhật lại danh sách đề tài sau khi sửa
                ucThongTinDeTai1.cbTheLoai.DataSource = gvd.LoadTL();
            }
            else
            {
                MessageBox.Show("Không có đề tài để sửa!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (detai != null)
            {
                string tenGiangVien = ucThongTinDeTai1.cbGiangVien.SelectedItem.ToString();
                string tenDeTai = ucThongTinDeTai1.txbTenDeTai.Text;
                string theLoai = ucThongTinDeTai1.cbTheLoai.SelectedItem.ToString();
                string congNghe = ucThongTinDeTai1.txbCongNghe.Text;
                string moTa = ucThongTinDeTai1.txbMoTa.Text;

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa đề tài này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    gvd.Xoa(tenGiangVien, tenDeTai, theLoai, congNghe, moTa);
                    MessageBox.Show("Đã xóa đề tài thành công!");
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Không có đề tài để xóa!");
            }
        }

        private void FThayDoiDeTai_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
