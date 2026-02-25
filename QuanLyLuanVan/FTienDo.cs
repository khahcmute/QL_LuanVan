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
    public partial class FTienDo : Form
    {
        SinhVien sinhVien;
        SinhVienDao svd = new SinhVienDao();
        List<UCTienDo> dsTienDo = new List<UCTienDo>();
        Form fcon;
        public FTienDo(SinhVien sinhVien)
        {
            InitializeComponent();
            this.sinhVien = sinhVien;
        }

        private void FTienDo_Load(object sender, EventArgs e)
        {
            UpdateTienDo();
        }

        void btnCapNhat_Click(object sender, EventArgs e)
        {
            UCTienDo ucItem = (UCTienDo)sender;
            //ucItem.CapNhatTienDo();
            Control.OpenChildForm(ref fcon, new FNhiemVuSV(sinhVien,ucItem.DeTai), pnlBody);
        }
        void UpdateTienDo()
        {
            dsTienDo = svd.LoadTienDo(sinhVien.MSSV);
            flpTienDo.Controls.Clear();
            foreach (var i in dsTienDo)
            {
                i.btnCapNhatClick += btnCapNhat_Click;
                flpTienDo.Controls.Add(i);
            }
        }

        private void FTienDo_FormClosed(object sender, FormClosedEventArgs e)
        {
            foreach (var i in dsTienDo)
            {
                svd.CapNhatTienDo(sinhVien.MSSV, i.DeTai.MaDeTai, i.TienDo);
            }
        }
    }
}
