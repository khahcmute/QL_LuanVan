using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    internal class Control
    {
        public static void OpenChildForm(ref Form childForm, Form childForms, Panel pnlBody)
        {
            if (childForm != null)
            {
                childForm.Close();
            }
            childForm = childForms;
            childForms.TopLevel = false;
            childForms.FormBorderStyle = FormBorderStyle.None;
            pnlBody.Controls.Add(childForms);
            pnlBody.Tag = childForms;
            childForms.Dock = DockStyle.Fill;
            childForms.BringToFront();
            childForms.Show();
        }
        public static void ChangeButton1(ref Guna2Button btnOld, ref Guna2Button btnNew)
        {
            if(btnOld != null) 
            {
                btnOld.FillColor = Color.FromArgb(0, 86, 148);
                btnOld.HoverState.FillColor = Color.FromArgb(0, 73, 126);
            }
            btnNew.FillColor = Color.FromArgb(0, 56, 94);
            btnNew.HoverState.FillColor = Color.FromArgb(0, 56, 94);
        }
    }
}
