namespace QuanLyLuanVan
{
    partial class UCTinNhan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCTinNhan));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            pictureBox1 = new PictureBox();
            lblThoiGian = new Label();
            lblThongBao = new Panel();
            lblTieuDe = new Label();
            lblNoiDung = new Label();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(components);
            btnXoa = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            lblThongBao.SuspendLayout();
            guna2Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(23, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(84, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // lblThoiGian
            // 
            lblThoiGian.BorderStyle = BorderStyle.FixedSingle;
            lblThoiGian.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblThoiGian.Location = new Point(0, 110);
            lblThoiGian.Name = "lblThoiGian";
            lblThoiGian.Size = new Size(810, 24);
            lblThoiGian.TabIndex = 7;
            lblThoiGian.Text = "Thời gian gửi: None";
            // 
            // lblThongBao
            // 
            lblThongBao.BackColor = Color.FromArgb(55, 104, 200);
            lblThongBao.BorderStyle = BorderStyle.FixedSingle;
            lblThongBao.Controls.Add(lblTieuDe);
            lblThongBao.ForeColor = SystemColors.ControlText;
            lblThongBao.Location = new Point(0, 0);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(810, 36);
            lblThongBao.TabIndex = 8;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblTieuDe.ForeColor = SystemColors.ButtonFace;
            lblTieuDe.Location = new Point(3, 2);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(103, 29);
            lblTieuDe.TabIndex = 6;
            lblTieuDe.Text = "Tiêu đề";
            // 
            // lblNoiDung
            // 
            lblNoiDung.BorderStyle = BorderStyle.FixedSingle;
            lblNoiDung.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblNoiDung.Location = new Point(0, 32);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(810, 78);
            lblNoiDung.TabIndex = 9;
            lblNoiDung.Text = "Nội dung: None";
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.Transparent;
            guna2Panel1.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            guna2Panel1.Controls.Add(lblNoiDung);
            guna2Panel1.Controls.Add(lblThongBao);
            guna2Panel1.Controls.Add(lblThoiGian);
            guna2Panel1.CustomizableEdges = customizableEdges3;
            guna2Panel1.FillColor = SystemColors.ButtonFace;
            guna2Panel1.Location = new Point(125, 15);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Panel1.Size = new Size(810, 134);
            guna2Panel1.TabIndex = 9;
            // 
            // guna2Elipse2
            // 
            guna2Elipse2.BorderRadius = 20;
            // 
            // btnXoa
            // 
            btnXoa.BorderRadius = 12;
            btnXoa.CustomizableEdges = customizableEdges1;
            btnXoa.DisabledState.BorderColor = Color.DarkGray;
            btnXoa.DisabledState.CustomBorderColor = Color.DarkGray;
            btnXoa.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnXoa.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnXoa.FillColor = Color.FromArgb(54, 102, 197);
            btnXoa.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(34, 115);
            btnXoa.Name = "btnXoa";
            btnXoa.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnXoa.Size = new Size(63, 34);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // UCTinNhan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            Controls.Add(btnXoa);
            Controls.Add(guna2Panel1);
            Controls.Add(pictureBox1);
            Name = "UCTinNhan";
            Size = new Size(960, 164);
            Load += UCTinNhan_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            lblThongBao.ResumeLayout(false);
            lblThongBao.PerformLayout();
            guna2Panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Label lblNoiDung;
        private Panel lblThongBao;
        private Label lblTieuDe;
        private Label lblThoiGian;
        private PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private Guna.UI2.WinForms.Guna2Button btnXoa;
    }
}
