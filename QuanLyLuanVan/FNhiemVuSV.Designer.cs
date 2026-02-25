namespace QuanLyLuanVan
{
    partial class FNhiemVuSV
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlTieuDe = new Guna.UI2.WinForms.Guna2Panel();
            btnTinNhan = new Guna.UI2.WinForms.Guna2Button();
            panel4 = new Panel();
            btnThoat = new Guna.UI2.WinForms.Guna2Button();
            lblTenDeTai = new Label();
            pnlBody = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pnlTieuDe.SuspendLayout();
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.Transparent;
            pnlTieuDe.BorderRadius = 15;
            pnlTieuDe.Controls.Add(btnTinNhan);
            pnlTieuDe.Controls.Add(panel4);
            pnlTieuDe.Controls.Add(btnThoat);
            pnlTieuDe.Controls.Add(lblTenDeTai);
            pnlTieuDe.CustomizableEdges = customizableEdges5;
            pnlTieuDe.FillColor = Color.Teal;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlTieuDe.Size = new Size(990, 58);
            pnlTieuDe.TabIndex = 5;
            // 
            // btnTinNhan
            // 
            btnTinNhan.CustomizableEdges = customizableEdges1;
            btnTinNhan.DisabledState.BorderColor = Color.DarkGray;
            btnTinNhan.DisabledState.CustomBorderColor = Color.DarkGray;
            btnTinNhan.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnTinNhan.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnTinNhan.FillColor = Color.Transparent;
            btnTinNhan.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            btnTinNhan.ForeColor = Color.Gold;
            btnTinNhan.Image = Properties.Resources.icons8_chat_961;
            btnTinNhan.ImageAlign = HorizontalAlignment.Left;
            btnTinNhan.ImageOffset = new Point(-5, 0);
            btnTinNhan.ImageSize = new Size(40, 40);
            btnTinNhan.Location = new Point(839, 0);
            btnTinNhan.Name = "btnTinNhan";
            btnTinNhan.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnTinNhan.Size = new Size(59, 60);
            btnTinNhan.TabIndex = 21;
            btnTinNhan.TextAlign = HorizontalAlignment.Left;
            btnTinNhan.TextOffset = new Point(-10, 0);
            btnTinNhan.Click += btnTinNhan_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Location = new Point(904, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(5, 60);
            panel4.TabIndex = 18;
            // 
            // btnThoat
            // 
            btnThoat.CustomizableEdges = customizableEdges3;
            btnThoat.DisabledState.BorderColor = Color.DarkGray;
            btnThoat.DisabledState.CustomBorderColor = Color.DarkGray;
            btnThoat.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnThoat.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnThoat.FillColor = Color.Transparent;
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnThoat.ForeColor = Color.White;
            btnThoat.Image = Properties.Resources.icons8_back_100;
            btnThoat.Location = new Point(915, 0);
            btnThoat.Name = "btnThoat";
            btnThoat.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnThoat.Size = new Size(59, 56);
            btnThoat.TabIndex = 1;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTenDeTai
            // 
            lblTenDeTai.AutoSize = true;
            lblTenDeTai.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTenDeTai.ForeColor = SystemColors.ActiveCaption;
            lblTenDeTai.Location = new Point(8, 10);
            lblTenDeTai.Name = "lblTenDeTai";
            lblTenDeTai.Size = new Size(106, 28);
            lblTenDeTai.TabIndex = 0;
            lblTenDeTai.Text = "Tên đề tài";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlTieuDe);
            pnlBody.Controls.Add(flowLayoutPanel1);
            pnlBody.Location = new Point(0, 0);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 620);
            pnlBody.TabIndex = 6;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(3, 62);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(987, 554);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // FNhiemVuSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 620);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FNhiemVuSV";
            Text = "FTest";
            Load += FNhiemVuSV_Load;
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            pnlBody.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel pnlTieuDe;
        private Label lblTenDeTai;
        private Guna.UI2.WinForms.Guna2Button btnThoat;
        private Panel panel4;
        private Guna.UI2.WinForms.Guna2Button btnTinNhan;
        private Panel pnlBody;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}