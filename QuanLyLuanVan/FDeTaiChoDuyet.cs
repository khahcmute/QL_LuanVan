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
    public partial class FDeTaiChoDuyet : Form
    {
        public event EventHandler HienThiTB;
        GiangVienDao gvd = new GiangVienDao();
        GiangVien giangVien;
        List<UCDeTaiCD> dt;
        Form fcon;
        public FDeTaiChoDuyet(GiangVien giangVien)
        {
            this.giangVien = giangVien;
            InitializeComponent();
        }
        void updateDeTai(List<UCDeTaiCD> ds)
        {
            dt = ds;
            flpDeTai.Controls.Clear();
            foreach (var i in dt)
            {
                i.btnXemClick += btnXem_Click;
                flpDeTai.Controls.Add(i);
            }
        }
        private void btnXem_Click(object sender, EventArgs e)
        {
            UCDeTaiCD ucItem = (UCDeTaiCD)sender;
            FDeTaiDuyet f = new FDeTaiDuyet(ucItem.DeTai, giangVien, ucItem.MSSV);
            f.FormClosedEvent += FDeTaiDuyet_Close;
            Control.OpenChildForm(ref fcon, f, pnlBody);
        }

        private void FDeTaiDuyet_Close(object sender, EventArgs e)
        {
            updateDeTai(gvd.LoadCD(giangVien));
            HienThiTBs();
        }
        private void FDeTaiChoDuyet_Load(object sender, EventArgs e)
        {
            updateDeTai(gvd.LoadCD(giangVien));
        }

        void HienThiTBs()
        {
            HienThiTB?.Invoke(this, EventArgs.Empty);
        }
    }
}
