namespace QuanLyLuanVan
{
    partial class UCDeTaiCD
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            btnXem = new Guna.UI2.WinForms.Guna2Button();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            lblmssv = new Label();
            lblMoTa = new Label();
            panel2 = new Panel();
            cbTrangThai = new Guna.UI2.WinForms.Guna2CheckBox();
            lblTenDeTai = new Label();
            label2 = new Label();
            lblTenGiangVien = new Label();
            lblTheLoai = new Label();
            lblCongNghe = new Label();
            pictureBox1 = new PictureBox();
            guna2Panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 20;
            guna2Elipse1.TargetControl = this;
            // 
            // btnXem
            // 
            btnXem.BorderRadius = 12;
            btnXem.CustomizableEdges = customizableEdges1;
            btnXem.DisabledState.BorderColor = Color.DarkGray;
            btnXem.DisabledState.CustomBorderColor = Color.DarkGray;
            btnXem.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnXem.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnXem.FillColor = Color.FromArgb(54, 102, 197);
            btnXem.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnXem.ForeColor = Color.White;
            btnXem.Location = new Point(37, 115);
            btnXem.Name = "btnXem";
            btnXem.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnXem.Size = new Size(63, 34);
            btnXem.TabIndex = 7;
            btnXem.Text = "Xem";
            btnXem.Click += btnXem_Click;
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.Transparent;
            guna2Panel1.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            guna2Panel1.Controls.Add(lblmssv);
            guna2Panel1.Controls.Add(lblMoTa);
            guna2Panel1.Controls.Add(panel2);
            guna2Panel1.Controls.Add(lblTenGiangVien);
            guna2Panel1.Controls.Add(lblTheLoai);
            guna2Panel1.Controls.Add(lblCongNghe);
            guna2Panel1.CustomizableEdges = customizableEdges3;
            guna2Panel1.FillColor = SystemColors.ButtonFace;
            guna2Panel1.Location = new Point(133, 15);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Panel1.Size = new Size(825, 134);
            guna2Panel1.TabIndex = 6;
            // 
            // lblmssv
            // 
            lblmssv.BorderStyle = BorderStyle.FixedSingle;
            lblmssv.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblmssv.Location = new Point(403, 36);
            lblmssv.Name = "lblmssv";
            lblmssv.Size = new Size(422, 24);
            lblmssv.TabIndex = 10;
            lblmssv.Text = "Mã số sinh viên: None";
            // 
            // lblMoTa
            // 
            lblMoTa.BorderStyle = BorderStyle.FixedSingle;
            lblMoTa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblMoTa.Location = new Point(0, 84);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(825, 50);
            lblMoTa.TabIndex = 9;
            lblMoTa.Text = "Mô tả";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(55, 104, 200);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(cbTrangThai);
            panel2.Controls.Add(lblTenDeTai);
            panel2.Controls.Add(label2);
            panel2.ForeColor = SystemColors.ControlText;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(825, 36);
            panel2.TabIndex = 8;
            // 
            // cbTrangThai
            // 
            cbTrangThai.AutoSize = true;
            cbTrangThai.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            cbTrangThai.CheckedState.BorderRadius = 0;
            cbTrangThai.CheckedState.BorderThickness = 0;
            cbTrangThai.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            cbTrangThai.Enabled = false;
            cbTrangThai.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cbTrangThai.Location = new Point(776, 11);
            cbTrangThai.Name = "cbTrangThai";
            cbTrangThai.Size = new Size(18, 17);
            cbTrangThai.TabIndex = 8;
            cbTrangThai.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            cbTrangThai.UncheckedState.BorderRadius = 0;
            cbTrangThai.UncheckedState.BorderThickness = 0;
            cbTrangThai.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(683, 5);
            label2.Name = "label2";
            label2.Size = new Size(87, 23);
            label2.TabIndex = 7;
            label2.Text = "Trạng thái";
            // 
            // lblTenGiangVien
            // 
            lblTenGiangVien.BorderStyle = BorderStyle.FixedSingle;
            lblTenGiangVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblTenGiangVien.Location = new Point(0, 36);
            lblTenGiangVien.Name = "lblTenGiangVien";
            lblTenGiangVien.Size = new Size(810, 24);
            lblTenGiangVien.TabIndex = 6;
            lblTenGiangVien.Text = "GV: None";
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
            lblCongNghe.Size = new Size(422, 24);
            lblCongNghe.TabIndex = 7;
            lblCongNghe.Text = "Công nghệ: None";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.bookpro;
            pictureBox1.Location = new Point(26, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(84, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // UCDeTaiCD
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            Controls.Add(btnXem);
            Controls.Add(guna2Panel1);
            Controls.Add(pictureBox1);
            Name = "UCDeTaiCD";
            Size = new Size(990, 164);
            Load += UCDeTaiCD_Load;
            guna2Panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Button btnXem;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Label lblmssv;
        private Label lblMoTa;
        private Panel panel2;
        private Guna.UI2.WinForms.Guna2CheckBox cbTrangThai;
        private Label lblTenDeTai;
        private Label label2;
        private Label lblTenGiangVien;
        private Label lblTheLoai;
        private Label lblCongNghe;
        private PictureBox pictureBox1;
    }
}
