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
    public partial class UCChoDiem : UserControl
    {
        DeTai dt;
        private float diemso;
        private string nhanxet;
        public UCChoDiem(DeTai dt,float diemso, string nhanxet)
        {
            this.dt = dt;
            this.diemso = diemso;
            this.nhanxet = nhanxet;
            InitializeComponent();
        }
        private void btnNhanXet_Click(object sender, EventArgs e)
        {
            if (this.Size == new System.Drawing.Size(987, 210))
            {
                this.Size = new System.Drawing.Size(987, 60);
            }
            else
            {
                this.Size = new System.Drawing.Size(987, 210);
                txtNhanXet.BringToFront();
            }
        }

        private void UCChoDiem_Load(object sender, EventArgs e)
        {
            lblTenDeTai.Text = dt.TenDeTai;
            if (diemso != 0)
            {
                lblChamDiem.Text = diemso.ToString() + " Điểm";
            }
            else
            {
                lblChamDiem.Text = "Chưa chấm điểm";
            }
            nhanxet = nhanxet.Replace("Guna.UI2.WinForms.Internal.PlaceholderTextBox, Text:", "");
            if ( nhanxet != null)
            {
                txtNhanXet.Text = nhanxet;
            }
            this.Size = new System.Drawing.Size(987, 60);
        }
    }
}
