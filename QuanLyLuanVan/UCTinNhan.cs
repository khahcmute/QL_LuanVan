using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyLuanVan
{
    public partial class UCTinNhan : UserControl
    {
        public event EventHandler<EventArgs> btnXoaClick;
        private TinNhan tinNhan;
        public TinNhan TinNhan
        {
            get { return tinNhan; }
        }
        public UCTinNhan(TinNhan tinNhan)
        {
            this.tinNhan = tinNhan;
            InitializeComponent();
        }

        private void UCTinNhan_Load(object sender, EventArgs e)
        {
            if (tinNhan != null)
            {
                lblTieuDe.Text = tinNhan.TieuDe;
                lblNoiDung.Text = "Nội Dung: " + tinNhan.NoiDung;
                lblThoiGian.Text = "Thời gian gửi: " + tinNhan.ThoiGian.ToString();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            btnXoaClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
