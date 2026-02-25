namespace QuanLyLuanVan
{
    partial class FNopBai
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            pcbGiangVien = new PictureBox();
            lblGiangVien = new Label();
            cbGiangVien = new Guna.UI2.WinForms.Guna2ComboBox();
            btnNopBai = new Guna.UI2.WinForms.Guna2Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pcbGiangVien).BeginInit();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // pcbGiangVien
            // 
            pcbGiangVien.Image = Properties.Resources.icons8_name_96;
            pcbGiangVien.Location = new Point(69, 42);
            pcbGiangVien.Name = "pcbGiangVien";
            pcbGiangVien.Size = new Size(40, 40);
            pcbGiangVien.SizeMode = PictureBoxSizeMode.Zoom;
            pcbGiangVien.TabIndex = 24;
            pcbGiangVien.TabStop = false;
            // 
            // lblGiangVien
            // 
            lblGiangVien.AutoSize = true;
            lblGiangVien.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblGiangVien.ForeColor = Color.FromArgb(193, 200, 207);
            lblGiangVien.Location = new Point(116, 54);
            lblGiangVien.Name = "lblGiangVien";
            lblGiangVien.Size = new Size(58, 22);
            lblGiangVien.TabIndex = 22;
            lblGiangVien.Text = "Đề tài";
            lblGiangVien.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cbGiangVien
            // 
            cbGiangVien.BackColor = Color.White;
            cbGiangVien.BorderColor = Color.MidnightBlue;
            cbGiangVien.CustomizableEdges = customizableEdges3;
            cbGiangVien.DrawMode = DrawMode.OwnerDrawFixed;
            cbGiangVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGiangVien.FocusedColor = Color.FromArgb(94, 148, 255);
            cbGiangVien.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cbGiangVien.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cbGiangVien.ForeColor = Color.Black;
            cbGiangVien.ItemHeight = 30;
            cbGiangVien.Location = new Point(63, 48);
            cbGiangVien.Name = "cbGiangVien";
            cbGiangVien.ShadowDecoration.CustomizableEdges = customizableEdges4;
            cbGiangVien.Size = new Size(865, 36);
            cbGiangVien.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            cbGiangVien.TabIndex = 23;
            cbGiangVien.TextOffset = new Point(40, 0);
            // 
            // btnNopBai
            // 
            btnNopBai.BorderRadius = 10;
            btnNopBai.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
            btnNopBai.CustomizableEdges = customizableEdges1;
            btnNopBai.DisabledState.BorderColor = Color.DarkGray;
            btnNopBai.DisabledState.CustomBorderColor = Color.DarkGray;
            btnNopBai.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnNopBai.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnNopBai.FillColor = Color.Gray;
            btnNopBai.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnNopBai.ForeColor = Color.White;
            btnNopBai.Location = new Point(370, 148);
            btnNopBai.Name = "btnNopBai";
            btnNopBai.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnNopBai.Size = new Size(225, 56);
            btnNopBai.TabIndex = 25;
            btnNopBai.Text = "OpenFile";
            btnNopBai.Click += btnNopBai_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // FNopBai
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(990, 620);
            Controls.Add(btnNopBai);
            Controls.Add(pcbGiangVien);
            Controls.Add(lblGiangVien);
            Controls.Add(cbGiangVien);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FNopBai";
            Text = "FNopBai";
            ((System.ComponentModel.ISupportInitialize)pcbGiangVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Button btnNopBai;
        private PictureBox pcbGiangVien;
        private Label lblGiangVien;
        public Guna.UI2.WinForms.Guna2ComboBox cbGiangVien;
        private OpenFileDialog openFileDialog1;
    }
}