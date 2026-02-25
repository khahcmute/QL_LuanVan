namespace QuanLyLuanVan
{
    partial class UCChoDiem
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
            panel5 = new Panel();
            panel2 = new Panel();
            btnNhanXet = new Guna.UI2.WinForms.Guna2Button();
            lblTenDeTai = new Label();
            openFileDialog1 = new OpenFileDialog();
            pnlChat = new Panel();
            txtNhanXet = new Guna.UI2.WinForms.Guna2TextBox();
            label3 = new Label();
            lblChamDiem = new Label();
            label1 = new Label();
            pnlChat.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 0;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Black;
            panel5.Location = new Point(708, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(2, 53);
            panel5.TabIndex = 27;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Location = new Point(854, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(2, 53);
            panel2.TabIndex = 26;
            // 
            // btnNhanXet
            // 
            btnNhanXet.BackColor = Color.Transparent;
            btnNhanXet.BorderRadius = 10;
            btnNhanXet.BorderThickness = 1;
            btnNhanXet.CustomizableEdges = customizableEdges1;
            btnNhanXet.DisabledState.BorderColor = Color.DarkGray;
            btnNhanXet.DisabledState.CustomBorderColor = Color.DarkGray;
            btnNhanXet.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnNhanXet.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnNhanXet.FillColor = Color.LightSeaGreen;
            btnNhanXet.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnNhanXet.ForeColor = Color.White;
            btnNhanXet.Location = new Point(874, 8);
            btnNhanXet.Name = "btnNhanXet";
            btnNhanXet.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnNhanXet.Size = new Size(95, 44);
            btnNhanXet.TabIndex = 23;
            btnNhanXet.Text = "Nhận xét";
            btnNhanXet.Click += btnNhanXet_Click;
            // 
            // lblTenDeTai
            // 
            lblTenDeTai.AutoSize = true;
            lblTenDeTai.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTenDeTai.Location = new Point(20, 15);
            lblTenDeTai.Name = "lblTenDeTai";
            lblTenDeTai.Size = new Size(139, 28);
            lblTenDeTai.TabIndex = 22;
            lblTenDeTai.Text = "Tên nhiệm vụ";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pnlChat
            // 
            pnlChat.Controls.Add(txtNhanXet);
            pnlChat.Location = new Point(3, 62);
            pnlChat.Name = "pnlChat";
            pnlChat.Size = new Size(980, 489);
            pnlChat.TabIndex = 33;
            // 
            // txtNhanXet
            // 
            txtNhanXet.BackColor = Color.Transparent;
            txtNhanXet.BorderColor = Color.MidnightBlue;
            txtNhanXet.CustomizableEdges = customizableEdges3;
            txtNhanXet.DefaultText = "";
            txtNhanXet.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtNhanXet.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtNhanXet.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtNhanXet.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtNhanXet.FillColor = Color.LightCyan;
            txtNhanXet.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNhanXet.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtNhanXet.ForeColor = Color.Black;
            txtNhanXet.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNhanXet.IconLeftOffset = new Point(0, -55);
            txtNhanXet.IconLeftSize = new Size(40, 40);
            txtNhanXet.Location = new Point(1, 3);
            txtNhanXet.Margin = new Padding(4, 3, 4, 3);
            txtNhanXet.Multiline = true;
            txtNhanXet.Name = "txtNhanXet";
            txtNhanXet.PasswordChar = '\0';
            txtNhanXet.PlaceholderText = "Nhận xét";
            txtNhanXet.SelectedText = "";
            txtNhanXet.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtNhanXet.Size = new Size(975, 140);
            txtNhanXet.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(508, 3);
            label3.Name = "label3";
            label3.Size = new Size(0, 25);
            label3.TabIndex = 32;
            // 
            // lblChamDiem
            // 
            lblChamDiem.AutoSize = true;
            lblChamDiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblChamDiem.ForeColor = Color.Red;
            lblChamDiem.Location = new Point(722, 32);
            lblChamDiem.Name = "lblChamDiem";
            lblChamDiem.Size = new Size(126, 20);
            lblChamDiem.TabIndex = 31;
            lblChamDiem.Text = "Chưa chấm điểm";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(737, 3);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 36;
            label1.Text = "Điểm Số";
            // 
            // UCChoDiem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            Controls.Add(label1);
            Controls.Add(panel5);
            Controls.Add(panel2);
            Controls.Add(btnNhanXet);
            Controls.Add(lblTenDeTai);
            Controls.Add(pnlChat);
            Controls.Add(label3);
            Controls.Add(lblChamDiem);
            Name = "UCChoDiem";
            Size = new Size(987, 554);
            Load += UCChoDiem_Load;
            pnlChat.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Panel panel5;
        private Panel panel2;
        private Guna.UI2.WinForms.Guna2Button btnNhanXet;
        private Label lblTenDeTai;
        private OpenFileDialog openFileDialog1;
        private Panel pnlChat;
        private Label label3;
        private Label lblChamDiem;
        private Label label1;
        public Guna.UI2.WinForms.Guna2TextBox txtNhanXet;
    }
}
