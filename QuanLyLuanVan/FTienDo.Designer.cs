namespace QuanLyLuanVan
{
    partial class FTienDo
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            pnlBody = new Guna.UI2.WinForms.Guna2Panel();
            flpTienDo = new FlowLayoutPanel();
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
            pnlBody.Controls.Add(flpTienDo);
            pnlBody.CustomizableEdges = customizableEdges1;
            pnlBody.Location = new Point(0, 0);
            pnlBody.Name = "pnlBody";
            pnlBody.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlBody.Size = new Size(990, 620);
            pnlBody.TabIndex = 0;
            // 
            // flpTienDo
            // 
            flpTienDo.AutoScroll = true;
            flpTienDo.BackColor = Color.White;
            flpTienDo.Location = new Point(0, 0);
            flpTienDo.Name = "flpTienDo";
            flpTienDo.Size = new Size(990, 620);
            flpTienDo.TabIndex = 0;
            // 
            // FTienDo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 620);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FTienDo";
            Text = "FXemDeTai";
            FormClosed += FTienDo_FormClosed;
            Load += FTienDo_Load;
            pnlBody.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel pnlBody;
        private FlowLayoutPanel flpTienDo;
    }
}