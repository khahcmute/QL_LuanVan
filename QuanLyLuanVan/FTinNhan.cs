using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyLuanVan
{
    public partial class FTinNhan : Form
    {
        GiangVien gv;
        GiangVienDao gvd = new GiangVienDao();
        List<UCTinNhan> tn;
        Form fcon;
        public FTinNhan(GiangVien gv)
        {
            this.gv = gv;
            InitializeComponent();
        }

        private void FTinNhan_Load(object sender, EventArgs e)
        {
            tn = gvd.LoadTN(gv.MSGV);
            UpDateTN();
        }
        void UpDateTN()
        {
            flpTinNhan.Controls.Clear();
            foreach (var i in tn)
            {
                i.btnXoaClick += btnXoa_Click;
                flpTinNhan.Controls.Add(i);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            UCTinNhan ucItem = (UCTinNhan)sender;
            TinNhan tinNhan = ucItem.TinNhan;
            gvd.XoaTN(gv.MSGV, tinNhan.TieuDe);
            UpDateTN();
            Control.OpenChildForm(ref fcon, new FTinNhan(gv), pnlBody);
        }

        private void btnSoanThu_Click(object sender, EventArgs e)
        {
            FGuiTinNhan f = new FGuiTinNhan(gv);
            f.FormClosedEvent += FTinNhan_Load;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }
    }
}
