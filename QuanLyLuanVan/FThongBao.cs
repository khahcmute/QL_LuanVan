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
    public partial class FThongBao : Form
    {
        SinhVienDao svd = new SinhVienDao();
        SinhVien sv;
        public FThongBao(SinhVien sv)
        {
            this.sv = sv;
            InitializeComponent();
        }

        private void FThongBao_Load(object sender, EventArgs e)
        {
            updateTinNhan();
        }
        void updateTinNhan()
        {
            dgvThongBao.DataSource = svd.LayDanhSachTinNhan(sv.MSSV);
            dgvThongBao.Columns[1].HeaderText = "Tiêu đề";
            dgvThongBao.Columns[2].HeaderText = "Nội dung";
            dgvThongBao.Columns[3].HeaderText = "Thời gian";
            dgvThongBao.Columns[0].HeaderText = "Người gửi";
        }

        private void dgvThongBao_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvThongBao.SelectedRows.Count > 0)
            {

                DataGridViewRow selectedRow = dgvThongBao.SelectedRows[0];
                string noidung = selectedRow.Cells[2].Value.ToString();
                txtNoiDung.Text = noidung;
            }
        }
    }
}
