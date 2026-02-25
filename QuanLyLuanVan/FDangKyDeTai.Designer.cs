namespace QuanLyLuanVan
{
    partial class FDangKyDeTai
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            ucThongTinDeTai1 = new UCThongTinDeTai();
            btnDangKy = new Guna.UI2.WinForms.Guna2Button();
            btnHuy = new Guna.UI2.WinForms.Guna2Button();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            SuspendLayout();
            // 
            // ucThongTinDeTai1
            // 
            ucThongTinDeTai1.BackColor = Color.White;
            ucThongTinDeTai1.ForeColor = Color.Transparent;
            ucThongTinDeTai1.Location = new Point(0, 0);
            ucThongTinDeTai1.Name = "ucThongTinDeTai1";
            ucThongTinDeTai1.Size = new Size(987, 530);
            ucThongTinDeTai1.TabIndex = 0;
            // 
            // btnDangKy
            // 
            btnDangKy.BackColor = Color.Transparent;
            btnDangKy.BorderRadius = 15;
            btnDangKy.CustomizableEdges = customizableEdges5;
            btnDangKy.DisabledState.BorderColor = Color.DarkGray;
            btnDangKy.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDangKy.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDangKy.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDangKy.FillColor = Color.FromArgb(0, 86, 148);
            btnDangKy.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(518, 536);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnDangKy.Size = new Size(225, 45);
            btnDangKy.TabIndex = 1;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.Click += btnDangKy_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Transparent;
            btnHuy.BorderRadius = 15;
            btnHuy.CustomizableEdges = customizableEdges7;
            btnHuy.DisabledState.BorderColor = Color.DarkGray;
            btnHuy.DisabledState.CustomBorderColor = Color.DarkGray;
            btnHuy.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnHuy.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnHuy.FillColor = Color.FromArgb(0, 86, 148);
            btnHuy.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(247, 536);
            btnHuy.Name = "btnHuy";
            btnHuy.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnHuy.Size = new Size(225, 45);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "Hủy";
            btnHuy.Click += btnHuy_Click;
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // FDangKyDeTai
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(987, 587);
            Controls.Add(ucThongTinDeTai1);
            Controls.Add(btnHuy);
            Controls.Add(btnDangKy);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FDangKyDeTai";
            Text = "FXemThongTin";
            FormClosed += FDangKyDeTai_FormClosed;
            Load += FDangKyDeTai_Load;
            ResumeLayout(false);
        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btnDangKy;
        private UCThongTinDeTai ucThongTinDeTai1;
        private Guna.UI2.WinForms.Guna2Button btnHuy;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}