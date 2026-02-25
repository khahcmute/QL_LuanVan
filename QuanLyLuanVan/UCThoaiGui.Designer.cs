namespace QuanLyLuanVan
{
    partial class UCThoaiGui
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
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(components);
            lblThoiGianGui = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtHopThoai = new Guna.UI2.WinForms.Guna2TextBox();
            guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            lblNgayGui = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ((System.ComponentModel.ISupportInitialize)guna2CirclePictureBox1).BeginInit();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // guna2Elipse2
            // 
            guna2Elipse2.BorderRadius = 30;
            // 
            // lblThoiGianGui
            // 
            lblThoiGianGui.BackColor = Color.Transparent;
            lblThoiGianGui.Location = new Point(741, 101);
            lblThoiGianGui.Name = "lblThoiGianGui";
            lblThoiGianGui.Size = new Size(88, 22);
            lblThoiGianGui.TabIndex = 6;
            lblThoiGianGui.Text = "thời gian gửi";
            // 
            // txtHopThoai
            // 
            txtHopThoai.BorderRadius = 15;
            txtHopThoai.CustomizableEdges = customizableEdges1;
            txtHopThoai.DefaultText = "";
            txtHopThoai.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtHopThoai.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtHopThoai.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtHopThoai.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtHopThoai.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtHopThoai.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtHopThoai.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtHopThoai.Location = new Point(558, 31);
            txtHopThoai.Multiline = true;
            txtHopThoai.Name = "txtHopThoai";
            txtHopThoai.PasswordChar = '\0';
            txtHopThoai.PlaceholderText = "";
            txtHopThoai.SelectedText = "";
            txtHopThoai.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtHopThoai.Size = new Size(302, 64);
            txtHopThoai.TabIndex = 5;
            // 
            // guna2CirclePictureBox1
            // 
            guna2CirclePictureBox1.BackgroundImage = Properties.Resources.icons8_user_502;
            guna2CirclePictureBox1.FillColor = Color.Transparent;
            guna2CirclePictureBox1.ImageFlip = Guna.UI2.WinForms.Enums.FlipOrientation.Horizontal;
            guna2CirclePictureBox1.ImageRotate = 0F;
            guna2CirclePictureBox1.Location = new Point(876, 31);
            guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            guna2CirclePictureBox1.ShadowDecoration.CustomizableEdges = customizableEdges3;
            guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            guna2CirclePictureBox1.Size = new Size(51, 51);
            guna2CirclePictureBox1.TabIndex = 4;
            guna2CirclePictureBox1.TabStop = false;
            // 
            // lblNgayGui
            // 
            lblNgayGui.BackColor = Color.Transparent;
            lblNgayGui.Location = new Point(698, 3);
            lblNgayGui.Name = "lblNgayGui";
            lblNgayGui.Size = new Size(88, 22);
            lblNgayGui.TabIndex = 7;
            lblNgayGui.Text = "thời gian gửi";
            // 
            // UCThoaiGui
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblNgayGui);
            Controls.Add(lblThoiGianGui);
            Controls.Add(txtHopThoai);
            Controls.Add(guna2CirclePictureBox1);
            Name = "UCThoaiGui";
            Size = new Size(950, 138);
            Load += UCThoaiGui_Load;
            ((System.ComponentModel.ISupportInitialize)guna2CirclePictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblThoiGianGui;
        private Guna.UI2.WinForms.Guna2TextBox txtHopThoai;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNgayGui;
    }
}
