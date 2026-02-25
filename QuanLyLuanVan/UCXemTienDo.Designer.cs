namespace QuanLyLuanVan
{
    partial class UCXemTienDo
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            lblTienDo = new Label();
            cpbTienDo = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            panel2 = new Panel();
            lblTenDeTai = new Label();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            lblMSSV = new Label();
            lblSinhVien = new Label();
            pnlTienDo = new Panel();
            lblMoTa = new Label();
            lblTheLoai = new Label();
            lblCongNghe = new Label();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            btnXem = new Guna.UI2.WinForms.Guna2Button();
            panel2.SuspendLayout();
            guna2Panel1.SuspendLayout();
            pnlTienDo.SuspendLayout();
            SuspendLayout();
            // 
            // lblTienDo
            // 
            lblTienDo.AutoSize = true;
            lblTienDo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblTienDo.ForeColor = Color.Black;
            lblTienDo.Location = new Point(11, 3);
            lblTienDo.Name = "lblTienDo";
            lblTienDo.Size = new Size(78, 23);
            lblTienDo.TabIndex = 1;
            lblTienDo.Text = "TIẾN ĐỘ";
            // 
            // cpbTienDo
            // 
            cpbTienDo.BackColor = Color.Transparent;
            cpbTienDo.FillColor = Color.FromArgb(224, 224, 224);
            cpbTienDo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cpbTienDo.ForeColor = Color.IndianRed;
            cpbTienDo.Location = new Point(3, 29);
            cpbTienDo.Minimum = 0;
            cpbTienDo.Name = "cpbTienDo";
            cpbTienDo.ProgressColor = Color.Red;
            cpbTienDo.ProgressColor2 = Color.Red;
            cpbTienDo.ShadowDecoration.CustomizableEdges = customizableEdges1;
            cpbTienDo.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            cpbTienDo.ShowText = true;
            cpbTienDo.Size = new Size(105, 105);
            cpbTienDo.TabIndex = 0;
            cpbTienDo.Text = "guna2CircleProgressBar1";
            cpbTienDo.Value = 30;
            cpbTienDo.ValueChanged += cpbTienDo_ValueChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Red;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblTenDeTai);
            panel2.ForeColor = SystemColors.ControlText;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(860, 36);
            panel2.TabIndex = 8;
            // 
            // lblTenDeTai
            // 
            lblTenDeTai.AutoSize = true;
            lblTenDeTai.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblTenDeTai.ForeColor = SystemColors.ButtonFace;
            lblTenDeTai.Location = new Point(3, 2);
            lblTenDeTai.Name = "lblTenDeTai";
            lblTenDeTai.Size = new Size(131, 29);
            lblTenDeTai.TabIndex = 6;
            lblTenDeTai.Text = "Tên đề tài";
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.Transparent;
            guna2Panel1.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            guna2Panel1.Controls.Add(lblMSSV);
            guna2Panel1.Controls.Add(lblSinhVien);
            guna2Panel1.Controls.Add(pnlTienDo);
            guna2Panel1.Controls.Add(lblMoTa);
            guna2Panel1.Controls.Add(panel2);
            guna2Panel1.Controls.Add(lblTheLoai);
            guna2Panel1.Controls.Add(lblCongNghe);
            guna2Panel1.CustomizableEdges = customizableEdges4;
            guna2Panel1.FillColor = SystemColors.ButtonHighlight;
            guna2Panel1.Location = new Point(10, 9);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges5;
            guna2Panel1.Size = new Size(970, 177);
            guna2Panel1.TabIndex = 8;
            // 
            // lblMSSV
            // 
            lblMSSV.BorderStyle = BorderStyle.FixedSingle;
            lblMSSV.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblMSSV.Location = new Point(403, 36);
            lblMSSV.Name = "lblMSSV";
            lblMSSV.Size = new Size(457, 24);
            lblMSSV.TabIndex = 12;
            lblMSSV.Text = "MSSV : None";
            // 
            // lblSinhVien
            // 
            lblSinhVien.BorderStyle = BorderStyle.FixedSingle;
            lblSinhVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblSinhVien.Location = new Point(0, 36);
            lblSinhVien.Name = "lblSinhVien";
            lblSinhVien.Size = new Size(403, 24);
            lblSinhVien.TabIndex = 11;
            lblSinhVien.Text = "SV : None";
            // 
            // pnlTienDo
            // 
            pnlTienDo.BackColor = Color.Transparent;
            pnlTienDo.BorderStyle = BorderStyle.FixedSingle;
            pnlTienDo.Controls.Add(btnXem);
            pnlTienDo.Controls.Add(lblTienDo);
            pnlTienDo.Controls.Add(cpbTienDo);
            pnlTienDo.Location = new Point(860, 0);
            pnlTienDo.Name = "pnlTienDo";
            pnlTienDo.Size = new Size(110, 177);
            pnlTienDo.TabIndex = 10;
            // 
            // lblMoTa
            // 
            lblMoTa.BorderStyle = BorderStyle.FixedSingle;
            lblMoTa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblMoTa.Location = new Point(0, 84);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(860, 93);
            lblMoTa.TabIndex = 9;
            lblMoTa.Text = "Mô tả";
            // 
            // lblTheLoai
            // 
            lblTheLoai.BorderStyle = BorderStyle.FixedSingle;
            lblTheLoai.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblTheLoai.Location = new Point(0, 60);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(403, 24);
            lblTheLoai.TabIndex = 5;
            lblTheLoai.Text = "Thể loại: None";
            // 
            // lblCongNghe
            // 
            lblCongNghe.BorderStyle = BorderStyle.FixedSingle;
            lblCongNghe.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblCongNghe.Location = new Point(403, 60);
            lblCongNghe.Name = "lblCongNghe";
            lblCongNghe.Size = new Size(457, 24);
            lblCongNghe.TabIndex = 7;
            lblCongNghe.Text = "Công nghệ: None";
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 20;
            // 
            // btnXem
            // 
            btnXem.BackColor = Color.Transparent;
            btnXem.BorderRadius = 12;
            btnXem.CustomizableEdges = customizableEdges2;
            btnXem.DisabledState.BorderColor = Color.DarkGray;
            btnXem.DisabledState.CustomBorderColor = Color.DarkGray;
            btnXem.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnXem.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnXem.FillColor = Color.Red;
            btnXem.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnXem.ForeColor = Color.White;
            btnXem.Location = new Point(11, 140);
            btnXem.Name = "btnXem";
            btnXem.ShadowDecoration.CustomizableEdges = customizableEdges3;
            btnXem.Size = new Size(92, 32);
            btnXem.TabIndex = 6;
            btnXem.Text = "Xem";
            btnXem.Click += btnXem_Click;
            // 
            // UCXemTienDo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            Controls.Add(guna2Panel1);
            Name = "UCXemTienDo";
            Size = new Size(990, 195);
            Load += UCXemTienDo_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            guna2Panel1.ResumeLayout(false);
            pnlTienDo.ResumeLayout(false);
            pnlTienDo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTienDo;
        private Guna.UI2.WinForms.Guna2CircleProgressBar cpbTienDo;
        private Panel panel2;
        private Label lblTenDeTai;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Label lblSinhVien;
        private Panel pnlTienDo;
        private Label lblMoTa;
        private Label lblTheLoai;
        private Label lblCongNghe;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Label lblMSSV;
        private Guna.UI2.WinForms.Guna2Button btnXem;
    }
}
