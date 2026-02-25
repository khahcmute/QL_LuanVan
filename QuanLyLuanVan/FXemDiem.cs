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
    public partial class FXemDiem : Form
    {
        SinhVien sv;
        SinhVienDao svd = new SinhVienDao();
        public FXemDiem(SinhVien sv)
        {
            InitializeComponent();
            this.sv = sv;
        }
        void updateDiemSo(List<UCChoDiem> dsDiems)
        {
            pnlBody.Controls.Clear();
            foreach (var i in dsDiems)
            {
                pnlBody.Controls.Add(i);
            }
        }

        private void FXemDiem_Load(object sender, EventArgs e)
        {
            updateDiemSo(svd.dsDiem(sv));
        }
    }
}
