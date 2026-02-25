namespace QuanLyLuanVan
{
    partial class FTinNhan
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            btnSoanThu = new Guna.UI2.WinForms.Guna2Button();
            lblTinNhan = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlBody = new Guna.UI2.WinForms.Guna2Panel();
            flpTinNhan = new FlowLayoutPanel();
            guna2Panel1.SuspendLayout();
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // guna2Panel1
            // 
            guna2Panel1.BorderRadius = 12;
            guna2Panel1.Controls.Add(btnSoanThu);
            guna2Panel1.Controls.Add(lblTinNhan);
            guna2Panel1.CustomizableEdges = customizableEdges3;
            guna2Panel1.FillColor = Color.FromArgb(0, 86, 148);
            guna2Panel1.Location = new Point(5, 5);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Panel1.Size = new Size(978, 60);
            guna2Panel1.TabIndex = 7;
            // 
            // btnSoanThu
            // 
            btnSoanThu.BackColor = Color.Transparent;
            btnSoanThu.BorderRadius = 12;
            btnSoanThu.CustomizableEdges = customizableEdges1;
            btnSoanThu.DisabledState.BorderColor = Color.DarkGray;
            btnSoanThu.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSoanThu.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSoanThu.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSoanThu.FillColor = Color.SteelBlue;
            btnSoanThu.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnSoanThu.ForeColor = Color.White;
            btnSoanThu.Image = Properties.Resources.icons8_pen_48;
            btnSoanThu.Location = new Point(855, 4);
            btnSoanThu.Name = "btnSoanThu";
            btnSoanThu.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSoanThu.Size = new Size(118, 53);
            btnSoanThu.TabIndex = 1;
            btnSoanThu.Text = "Soạn thư";
            btnSoanThu.Click += btnSoanThu_Click;
            // 
            // lblTinNhan
            // 
            lblTinNhan.BackColor = Color.Transparent;
            lblTinNhan.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblTinNhan.ForeColor = SystemColors.ButtonHighlight;
            lblTinNhan.Location = new Point(25, 10);
            lblTinNhan.Name = "lblTinNhan";
            lblTinNhan.Size = new Size(190, 33);
            lblTinNhan.TabIndex = 0;
            lblTinNhan.Text = "Tin nhắn đã gửi";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(flpTinNhan);
            pnlBody.Controls.Add(guna2Panel1);
            pnlBody.CustomizableEdges = customizableEdges5;
            pnlBody.Location = new Point(0, 0);
            pnlBody.Name = "pnlBody";
            pnlBody.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlBody.Size = new Size(990, 620);
            pnlBody.TabIndex = 14;
            // 
            // flpTinNhan
            // 
            flpTinNhan.AutoScroll = true;
            flpTinNhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            flpTinNhan.ForeColor = Color.Black;
            flpTinNhan.Location = new Point(5, 71);
            flpTinNhan.Name = "flpTinNhan";
            flpTinNhan.Size = new Size(978, 537);
            flpTinNhan.TabIndex = 8;
            // 
            // FTinNhan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 620);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FTinNhan";
            Text = "FTinNhan";
            Load += FTinNhan_Load;
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            pnlBody.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel pnlBody;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTinNhan;
        private Guna.UI2.WinForms.Guna2Button btnSoanThu;
        private FlowLayoutPanel flpTinNhan;
    }
}