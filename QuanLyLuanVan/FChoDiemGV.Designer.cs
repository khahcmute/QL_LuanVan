namespace QuanLyLuanVan
{
    partial class FChoDiemGV
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            ucChoDiemgv1 = new UCChoDiemGV();
            btnHuy = new Guna.UI2.WinForms.Guna2Button();
            btnXacNhan = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // ucChoDiemgv1
            // 
            ucChoDiemgv1.BackColor = Color.White;
            ucChoDiemgv1.Location = new Point(-2, 1);
            ucChoDiemgv1.Name = "ucChoDiemgv1";
            ucChoDiemgv1.Size = new Size(991, 543);
            ucChoDiemgv1.TabIndex = 0;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Transparent;
            btnHuy.BorderRadius = 15;
            btnHuy.CustomizableEdges = customizableEdges1;
            btnHuy.DisabledState.BorderColor = Color.DarkGray;
            btnHuy.DisabledState.CustomBorderColor = Color.DarkGray;
            btnHuy.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnHuy.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnHuy.FillColor = Color.FromArgb(0, 86, 148);
            btnHuy.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(235, 562);
            btnHuy.Name = "btnHuy";
            btnHuy.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnHuy.Size = new Size(175, 46);
            btnHuy.TabIndex = 12;
            btnHuy.Text = "Hủy";
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.Transparent;
            btnXacNhan.BorderRadius = 15;
            btnXacNhan.CustomizableEdges = customizableEdges3;
            btnXacNhan.DisabledState.BorderColor = Color.DarkGray;
            btnXacNhan.DisabledState.CustomBorderColor = Color.DarkGray;
            btnXacNhan.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnXacNhan.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnXacNhan.FillColor = Color.FromArgb(0, 86, 148);
            btnXacNhan.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(571, 562);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnXacNhan.Size = new Size(175, 46);
            btnXacNhan.TabIndex = 14;
            btnXacNhan.Text = "xác nhận";
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // FChoDiemGV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(990, 620);
            Controls.Add(btnXacNhan);
            Controls.Add(btnHuy);
            Controls.Add(ucChoDiemgv1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FChoDiemGV";
            Text = "FChoDiemGV";
            FormClosed += FChoDiemGV_FormClosed;
            Load += FChoDiemGV_Load;
            ResumeLayout(false);
        }

        #endregion

        private UCChoDiemGV ucChoDiemgv1;
        private Guna.UI2.WinForms.Guna2Button btnHuy;
        private Guna.UI2.WinForms.Guna2Button btnXacNhan;
    }
}