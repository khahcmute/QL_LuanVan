namespace QuanLyLuanVan
{
    partial class FTinNhanGV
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
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            ucChat1 = new UCChat();
            pnlBody = new Panel();
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 20;
            guna2Elipse1.TargetControl = this;
            // 
            // ucChat1
            // 
            ucChat1.Location = new Point(0, 0);
            ucChat1.Name = "ucChat1";
            ucChat1.Size = new Size(984, 554);
            ucChat1.TabIndex = 0;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(ucChat1);
            pnlBody.Location = new Point(0, 0);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(984, 554);
            pnlBody.TabIndex = 1;
            // 
            // FTinNhanGV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 554);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FTinNhanGV";
            Text = "FTinNhanGV";
            Load += FTinNhanGV_Load;
            pnlBody.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private UCChat ucChat1;
        private Panel pnlBody;
    }
}