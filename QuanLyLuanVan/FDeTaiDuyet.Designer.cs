namespace QuanLyLuanVan
{
    partial class FDeTaiDuyet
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            pnlBody = new Guna.UI2.WinForms.Guna2Panel();
            btnKhongDuyet = new Guna.UI2.WinForms.Guna2Button();
            btnHuy = new Guna.UI2.WinForms.Guna2Button();
            btnDuyet = new Guna.UI2.WinForms.Guna2Button();
            ucThongTinDeTai1 = new UCThongTinDeTai();
            guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(components);
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = SystemColors.ActiveCaption;
            pnlBody.Controls.Add(btnKhongDuyet);
            pnlBody.Controls.Add(btnHuy);
            pnlBody.Controls.Add(btnDuyet);
            pnlBody.Controls.Add(ucThongTinDeTai1);
            pnlBody.CustomizableEdges = customizableEdges7;
            pnlBody.Location = new Point(0, 0);
            pnlBody.Name = "pnlBody";
            pnlBody.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnlBody.Size = new Size(990, 620);
            pnlBody.TabIndex = 5;
            // 
            // btnKhongDuyet
            // 
            btnKhongDuyet.BackColor = Color.Transparent;
            btnKhongDuyet.BorderRadius = 15;
            btnKhongDuyet.CustomizableEdges = customizableEdges1;
            btnKhongDuyet.DisabledState.BorderColor = Color.DarkGray;
            btnKhongDuyet.DisabledState.CustomBorderColor = Color.DarkGray;
            btnKhongDuyet.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnKhongDuyet.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnKhongDuyet.FillColor = Color.FromArgb(0, 86, 148);
            btnKhongDuyet.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnKhongDuyet.ForeColor = Color.White;
            btnKhongDuyet.Location = new Point(379, 562);
            btnKhongDuyet.Name = "btnKhongDuyet";
            btnKhongDuyet.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnKhongDuyet.Size = new Size(225, 46);
            btnKhongDuyet.TabIndex = 6;
            btnKhongDuyet.Text = "Không duyệt";
            btnKhongDuyet.Click += btnKhongDuyet_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Transparent;
            btnHuy.BorderRadius = 15;
            btnHuy.CustomizableEdges = customizableEdges3;
            btnHuy.DisabledState.BorderColor = Color.DarkGray;
            btnHuy.DisabledState.CustomBorderColor = Color.DarkGray;
            btnHuy.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnHuy.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnHuy.FillColor = Color.FromArgb(0, 86, 148);
            btnHuy.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(88, 562);
            btnHuy.Name = "btnHuy";
            btnHuy.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnHuy.Size = new Size(225, 46);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "Hủy";
            btnHuy.Click += btnHuy_Click;
            // 
            // btnDuyet
            // 
            btnDuyet.BackColor = Color.Transparent;
            btnDuyet.BorderRadius = 15;
            btnDuyet.CustomizableEdges = customizableEdges5;
            btnDuyet.DisabledState.BorderColor = Color.DarkGray;
            btnDuyet.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDuyet.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDuyet.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDuyet.FillColor = Color.FromArgb(0, 86, 148);
            btnDuyet.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnDuyet.ForeColor = Color.White;
            btnDuyet.Location = new Point(659, 562);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnDuyet.Size = new Size(225, 46);
            btnDuyet.TabIndex = 4;
            btnDuyet.Text = "Duyệt";
            btnDuyet.Click += btnDuyet_Click;
            // 
            // ucThongTinDeTai1
            // 
            ucThongTinDeTai1.BackColor = Color.White;
            ucThongTinDeTai1.ForeColor = SystemColors.ControlText;
            ucThongTinDeTai1.Location = new Point(0, 0);
            ucThongTinDeTai1.Name = "ucThongTinDeTai1";
            ucThongTinDeTai1.Size = new Size(990, 545);
            ucThongTinDeTai1.TabIndex = 3;
            // 
            // guna2Elipse2
            // 
            guna2Elipse2.BorderRadius = 30;
            // 
            // FDeTaiDuyet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 620);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FDeTaiDuyet";
            Text = "FDeTaiDuyet";
            FormClosed += FDeTaiDuyet_FormClosed;
            Load += FDeTaiDuyet_Load;
            pnlBody.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel pnlBody;
        private Guna.UI2.WinForms.Guna2Button btnKhongDuyet;
        private Guna.UI2.WinForms.Guna2Button btnHuy;
        private Guna.UI2.WinForms.Guna2Button btnDuyet;
        private UCThongTinDeTai ucThongTinDeTai1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
    }
}