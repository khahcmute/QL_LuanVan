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
    public partial class UCThemNhiemVu : UserControl
    {
        NhiemVu nhiemVu;
        public UCThemNhiemVu(NhiemVu nhiemVu)
        {
            this.nhiemVu = nhiemVu;
            InitializeComponent();
        }
        public UCThemNhiemVu()
        {
            InitializeComponent();
        }
        public void UCThemNhiemVu_Load_1(object sender, EventArgs e)
        {
            if (nhiemVu != null)
            {
                txbTenNhiemVu.Text = nhiemVu.TenTask;
                dtpThoiHan.Value = nhiemVu.ThoiHan;
                txbMoTa.Text = nhiemVu.MoTa;
            }
        }
    }
}
