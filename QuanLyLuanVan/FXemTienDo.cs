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
    public partial class FXemTienDo : Form
    {
        GiangVien gv;
        GiangVienDao gvd = new GiangVienDao();
        List<UCXemTienDo> dsTienDo = new List<UCXemTienDo>();
        Form fcon;
        void btnXem_Click(object sender, EventArgs e)
        {
            UCXemTienDo ucItem = (UCXemTienDo)sender;
            //ucItem.CapNhatTienDo();
            Control.OpenChildForm(ref fcon, new FXemNhiemVu(ucItem.DeTai,gv), pnlBody);
        }
        public FXemTienDo(GiangVien gv)
        {
            this.gv = gv;
            InitializeComponent();
        }

        void UpdateTienDo()
        {
            dsTienDo = gvd.LoadTienDo(gv.MSGV);
            flpTienDo.Controls.Clear();
            foreach (var i in dsTienDo)
            {
                i.btnXemClick += btnXem_Click;
                flpTienDo.Controls.Add(i);
            }
        }

        private void FXemTienDo_Load(object sender, EventArgs e)
        {
            UpdateTienDo();
        }
    }
}
