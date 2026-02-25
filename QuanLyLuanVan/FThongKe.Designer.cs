namespace QuanLyLuanVan
{
    partial class FThongKe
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlBody = new Panel();
            flpThongKe = new FlowLayoutPanel();
            pnlTieuDe = new Guna.UI2.WinForms.Guna2Panel();
            btnThoat = new Guna.UI2.WinForms.Guna2Button();
            panel2 = new Panel();
            lblTenDeTai = new Label();
            pnlBody.SuspendLayout();
            pnlTieuDe.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(flpThongKe);
            pnlBody.Controls.Add(pnlTieuDe);
            pnlBody.Location = new Point(0, 0);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 620);
            pnlBody.TabIndex = 0;
            // 
            // flpThongKe
            // 
            flpThongKe.Location = new Point(3, 64);
            flpThongKe.Name = "flpThongKe";
            flpThongKe.Size = new Size(987, 554);
            flpThongKe.TabIndex = 10;
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.Transparent;
            pnlTieuDe.BorderRadius = 15;
            pnlTieuDe.Controls.Add(btnThoat);
            pnlTieuDe.Controls.Add(panel2);
            pnlTieuDe.Controls.Add(lblTenDeTai);
            pnlTieuDe.CustomizableEdges = customizableEdges3;
            pnlTieuDe.FillColor = Color.Teal;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlTieuDe.Size = new Size(987, 58);
            pnlTieuDe.TabIndex = 9;
            // 
            // btnThoat
            // 
            btnThoat.CustomizableEdges = customizableEdges1;
            btnThoat.DisabledState.BorderColor = Color.DarkGray;
            btnThoat.DisabledState.CustomBorderColor = Color.DarkGray;
            btnThoat.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnThoat.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnThoat.FillColor = Color.Transparent;
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnThoat.ForeColor = Color.White;
            btnThoat.Image = Properties.Resources.icons8_back_100;
            btnThoat.Location = new Point(919, 2);
            btnThoat.Name = "btnThoat";
            btnThoat.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnThoat.Size = new Size(59, 56);
            btnThoat.TabIndex = 17;
            btnThoat.Click += btnThoat_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Location = new Point(908, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(5, 60);
            panel2.TabIndex = 16;
            // 
            // lblTenDeTai
            // 
            lblTenDeTai.AutoSize = true;
            lblTenDeTai.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTenDeTai.ForeColor = SystemColors.ActiveCaption;
            lblTenDeTai.Location = new Point(8, 10);
            lblTenDeTai.Name = "lblTenDeTai";
            lblTenDeTai.Size = new Size(181, 28);
            lblTenDeTai.TabIndex = 0;
            lblTenDeTai.Text = "Thống kê điểm số";
            // 
            // FThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 620);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FThongKe";
            Text = "FThongKe";
            pnlBody.ResumeLayout(false);
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBody;
        private Guna.UI2.WinForms.Guna2Panel pnlTieuDe;
        private Panel panel2;
        private Label lblTenDeTai;
        private Guna.UI2.WinForms.Guna2Button btnThoat;
        private FlowLayoutPanel flpThongKe;
    }
}