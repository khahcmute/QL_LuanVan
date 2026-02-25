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
    public partial class UCChat : UserControl
    {
        public event EventHandler<EventArgs> btnXoaClick;
        public event EventHandler<EventArgs> btnGuiClick;
        public UCChat()
        {
            InitializeComponent();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            btnXoaClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnGui_Click(object sender, EventArgs e)
        {
            btnGuiClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
