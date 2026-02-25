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
    public partial class FChoDiemGV : Form
    {
        public event EventHandler<EventArgs> FormClosedEvent;
        DeTai dt;
        GiangVienDao gvd = new GiangVienDao();
        public FChoDiemGV(DeTai dt)
        {
            InitializeComponent();
            this.dt = dt;
        }

        private void FChoDiemGV_Load(object sender, EventArgs e)
        {
            ucChoDiemgv1.txbTenDeTai.Text = dt.TenDeTai.ToString();
            ucChoDiemgv1.txtTenSV.Text = gvd.TenSV(dt).ToString();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            float result;
            if (float.TryParse(ucChoDiemgv1.txbCongNghe.Text, out result) )
            {
                if (result >= 0 && result <= 10)
                {
                    string nhanxet = ucChoDiemgv1.txbMoTa.ToString();
                    gvd.ThemDiem(dt, gvd.MSSV(dt), result, nhanxet);
                    this.Close();
                }
            }
            MessageBox.Show("Điểm phải là số từ 0-10!");
        }

        private void FChoDiemGV_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormClosedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
