namespace junpro_bagianA
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pbLogo = new PictureBox();
            lblHeader = new Label();
            lblSubheader = new Label();
            gbDataDev = new GroupBox();
            cbStatus = new ComboBox();
            cbProyek = new ComboBox();
            tbNama = new TextBox();
            lblStatus = new Label();
            lblProyek = new Label();
            lblNama = new Label();
            gbDataKinerja = new GroupBox();
            label3 = new Label();
            label1 = new Label();
            tbBug = new TextBox();
            tbFitur = new TextBox();
            lblBug = new Label();
            lblFitur = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            gbPerforma = new GroupBox();
            dgvPerforma = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            gbDataDev.SuspendLayout();
            gbDataKinerja.SuspendLayout();
            gbPerforma.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerforma).BeginInit();
            SuspendLayout();
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.logo;
            pbLogo.Location = new Point(20, 25);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(100, 50);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            pbLogo.Click += pbLogo_Click;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.Location = new Point(341, 25);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(91, 30);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Dev Up!";
            // 
            // lblSubheader
            // 
            lblSubheader.AutoSize = true;
            lblSubheader.Location = new Point(276, 60);
            lblSubheader.Name = "lblSubheader";
            lblSubheader.Size = new Size(204, 15);
            lblSubheader.TabIndex = 2;
            lblSubheader.Text = "Developer Team Performance Tracker";
            // 
            // gbDataDev
            // 
            gbDataDev.Controls.Add(cbStatus);
            gbDataDev.Controls.Add(cbProyek);
            gbDataDev.Controls.Add(tbNama);
            gbDataDev.Controls.Add(lblStatus);
            gbDataDev.Controls.Add(lblProyek);
            gbDataDev.Controls.Add(lblNama);
            gbDataDev.Location = new Point(24, 106);
            gbDataDev.Name = "gbDataDev";
            gbDataDev.Size = new Size(725, 112);
            gbDataDev.TabIndex = 3;
            gbDataDev.TabStop = false;
            gbDataDev.Text = "DATA DEVELOPER";
            gbDataDev.Enter += gbDataDev_Enter;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(150, 77);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(424, 23);
            cbStatus.TabIndex = 5;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(151, 48);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(423, 23);
            cbProyek.TabIndex = 4;
            // 
            // tbNama
            // 
            tbNama.Location = new Point(152, 17);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(422, 23);
            tbNama.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(19, 82);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(89, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status Kontrak :";
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(19, 53);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(75, 15);
            lblProyek.TabIndex = 1;
            lblProyek.Text = "Pilih Proyek :";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(19, 22);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(101, 15);
            lblNama.TabIndex = 0;
            lblNama.Text = "Nama Developer :";
            // 
            // gbDataKinerja
            // 
            gbDataKinerja.Controls.Add(label3);
            gbDataKinerja.Controls.Add(label1);
            gbDataKinerja.Controls.Add(tbBug);
            gbDataKinerja.Controls.Add(tbFitur);
            gbDataKinerja.Controls.Add(lblBug);
            gbDataKinerja.Controls.Add(lblFitur);
            gbDataKinerja.Location = new Point(23, 233);
            gbDataKinerja.Name = "gbDataKinerja";
            gbDataKinerja.Size = new Size(726, 100);
            gbDataKinerja.TabIndex = 4;
            gbDataKinerja.TabStop = false;
            gbDataKinerja.Text = "DATA KINERJA";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(350, 64);
            label3.Name = "label3";
            label3.Size = new Size(166, 15);
            label3.TabIndex = 5;
            label3.Text = "(Jumlah bug yang ditemukan)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(352, 32);
            label1.Name = "label1";
            label1.Size = new Size(164, 15);
            label1.TabIndex = 4;
            label1.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // tbBug
            // 
            tbBug.Location = new Point(154, 62);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(177, 23);
            tbBug.TabIndex = 3;
            // 
            // tbFitur
            // 
            tbFitur.Location = new Point(152, 28);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(179, 23);
            tbFitur.TabIndex = 2;
            // 
            // lblBug
            // 
            lblBug.AutoSize = true;
            lblBug.Location = new Point(20, 64);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(78, 15);
            lblBug.TabIndex = 1;
            lblBug.Text = "Jumlah Bug : ";
            // 
            // lblFitur
            // 
            lblFitur.AutoSize = true;
            lblFitur.Location = new Point(20, 28);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(75, 15);
            lblFitur.TabIndex = 0;
            lblFitur.Text = "Fitur Selesai :";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(113, 341);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(143, 34);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(331, 341);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(149, 34);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(565, 341);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(121, 34);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // gbPerforma
            // 
            gbPerforma.Controls.Add(dgvPerforma);
            gbPerforma.Location = new Point(25, 381);
            gbPerforma.Name = "gbPerforma";
            gbPerforma.Size = new Size(724, 191);
            gbPerforma.TabIndex = 9;
            gbPerforma.TabStop = false;
            gbPerforma.Text = "DAFTAR PERFORMA TIM";
            // 
            // dgvPerforma
            // 
            dgvPerforma.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPerforma.Location = new Point(-2, 22);
            dgvPerforma.Name = "dgvPerforma";
            dgvPerforma.Size = new Size(726, 168);
            dgvPerforma.TabIndex = 0;
            dgvPerforma.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 609);
            Controls.Add(gbPerforma);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(gbDataKinerja);
            Controls.Add(gbDataDev);
            Controls.Add(lblSubheader);
            Controls.Add(lblHeader);
            Controls.Add(pbLogo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            gbDataDev.ResumeLayout(false);
            gbDataDev.PerformLayout();
            gbDataKinerja.ResumeLayout(false);
            gbDataKinerja.PerformLayout();
            gbPerforma.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPerforma).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbLogo;
        private Label lblHeader;
        private Label lblSubheader;
        private GroupBox gbDataDev;
        private GroupBox gbDataKinerja;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private GroupBox gbPerforma;
        private DataGridView dgvPerforma;
        private TextBox tbNama;
        private Label lblStatus;
        private Label lblProyek;
        private Label lblNama;
        private Label label3;
        private Label label1;
        private TextBox tbBug;
        private TextBox tbFitur;
        private Label lblBug;
        private Label lblFitur;
        private ComboBox cbStatus;
        private ComboBox cbProyek;
    }
}
