namespace QuanLyLuanVan
{
    partial class FThongBao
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            pnlBody = new Panel();
            dgvThongBao = new Guna.UI2.WinForms.Guna2DataGridView();
            txtNoiDung = new Guna.UI2.WinForms.Guna2TextBox();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongBao).BeginInit();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.Orange;
            pnlBody.Controls.Add(dgvThongBao);
            pnlBody.Controls.Add(txtNoiDung);
            pnlBody.Location = new Point(0, 0);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 620);
            pnlBody.TabIndex = 0;
            // 
            // dgvThongBao
            // 
            dgvThongBao.AllowUserToAddRows = false;
            dgvThongBao.AllowUserToDeleteRows = false;
            dgvThongBao.AllowUserToResizeColumns = false;
            dgvThongBao.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvThongBao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvThongBao.BackgroundColor = Color.FromArgb(242, 245, 250);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.MenuHighlight;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.MenuHighlight;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvThongBao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvThongBao.ColumnHeadersHeight = 40;
            dgvThongBao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvThongBao.DefaultCellStyle = dataGridViewCellStyle3;
            dgvThongBao.GridColor = Color.FromArgb(242, 245, 250);
            dgvThongBao.Location = new Point(12, 12);
            dgvThongBao.MultiSelect = false;
            dgvThongBao.Name = "dgvThongBao";
            dgvThongBao.ReadOnly = true;
            dgvThongBao.RowHeadersVisible = false;
            dgvThongBao.RowHeadersWidth = 51;
            dgvThongBao.RowTemplate.DividerHeight = 5;
            dgvThongBao.RowTemplate.Height = 50;
            dgvThongBao.Size = new Size(966, 441);
            dgvThongBao.TabIndex = 15;
            dgvThongBao.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvThongBao.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvThongBao.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvThongBao.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvThongBao.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvThongBao.ThemeStyle.BackColor = Color.FromArgb(242, 245, 250);
            dgvThongBao.ThemeStyle.GridColor = Color.FromArgb(242, 245, 250);
            dgvThongBao.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(242, 245, 250);
            dgvThongBao.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvThongBao.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            dgvThongBao.ThemeStyle.HeaderStyle.ForeColor = Color.DimGray;
            dgvThongBao.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvThongBao.ThemeStyle.HeaderStyle.Height = 40;
            dgvThongBao.ThemeStyle.ReadOnly = true;
            dgvThongBao.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvThongBao.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvThongBao.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dgvThongBao.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvThongBao.ThemeStyle.RowsStyle.Height = 50;
            dgvThongBao.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(0, 0, 192);
            dgvThongBao.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvThongBao.SelectionChanged += dgvThongBao_SelectionChanged;
            // 
            // txtNoiDung
            // 
            txtNoiDung.BackColor = Color.Transparent;
            txtNoiDung.BorderColor = Color.MidnightBlue;
            txtNoiDung.CustomizableEdges = customizableEdges1;
            txtNoiDung.DefaultText = "";
            txtNoiDung.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtNoiDung.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtNoiDung.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtNoiDung.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtNoiDung.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNoiDung.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtNoiDung.ForeColor = Color.Black;
            txtNoiDung.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNoiDung.IconLeft = Properties.Resources.icons8_mail_96;
            txtNoiDung.IconLeftOffset = new Point(0, -55);
            txtNoiDung.IconLeftSize = new Size(40, 40);
            txtNoiDung.Location = new Point(12, 459);
            txtNoiDung.Margin = new Padding(4, 3, 4, 3);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.PasswordChar = '\0';
            txtNoiDung.PlaceholderText = "Nội dung";
            txtNoiDung.ReadOnly = true;
            txtNoiDung.SelectedText = "";
            txtNoiDung.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtNoiDung.Size = new Size(966, 149);
            txtNoiDung.TabIndex = 14;
            // 
            // FThongBao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 620);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FThongBao";
            Text = "FThongBao";
            Load += FThongBao_Load;
            pnlBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThongBao).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Panel pnlBody;
        public Guna.UI2.WinForms.Guna2TextBox txtNoiDung;
        private Guna.UI2.WinForms.Guna2DataGridView dgvThongBao;
    }
}