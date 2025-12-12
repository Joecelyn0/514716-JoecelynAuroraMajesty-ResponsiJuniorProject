namespace Responsi2_514716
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
            pcLogo = new PictureBox();
            lblAppTitle = new Label();
            lblDeveloper = new Label();
            gbDataDeveloper = new GroupBox();
            lblNamaDeveloper = new Label();
            lblPilihProyek = new Label();
            lblStatusKontrak = new Label();
            gbDataKinerja = new GroupBox();
            lblFiturSelesai = new Label();
            lblJumlahBug = new Label();
            textBox1 = new TextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            gbDaftarPerformaTim = new GroupBox();
            dvgDaftarPerformaTim = new DataGridView();
            btnInsert = new Button();
            btnUpdate = new Button();
            lblDelete = new Button();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            lblJumlahFitur = new Label();
            lblJumlahBugDes = new Label();
            cbPilihProyek = new ComboBox();
            cbStatusKontrak = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pcLogo).BeginInit();
            gbDataDeveloper.SuspendLayout();
            gbDataKinerja.SuspendLayout();
            gbDaftarPerformaTim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgDaftarPerformaTim).BeginInit();
            SuspendLayout();
            // 
            // pcLogo
            // 
            pcLogo.Location = new Point(21, 24);
            pcLogo.Name = "pcLogo";
            pcLogo.Size = new Size(100, 50);
            pcLogo.TabIndex = 0;
            pcLogo.TabStop = false;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.Location = new Point(384, 24);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(80, 21);
            lblAppTitle.TabIndex = 1;
            lblAppTitle.Text = "Dev App!";
            // 
            // lblDeveloper
            // 
            lblDeveloper.AutoSize = true;
            lblDeveloper.Location = new Point(328, 59);
            lblDeveloper.Name = "lblDeveloper";
            lblDeveloper.Size = new Size(204, 15);
            lblDeveloper.TabIndex = 2;
            lblDeveloper.Text = "Developer Team Performance Tracker";
            // 
            // gbDataDeveloper
            // 
            gbDataDeveloper.Controls.Add(cbStatusKontrak);
            gbDataDeveloper.Controls.Add(cbPilihProyek);
            gbDataDeveloper.Controls.Add(textBox1);
            gbDataDeveloper.Controls.Add(lblStatusKontrak);
            gbDataDeveloper.Controls.Add(lblPilihProyek);
            gbDataDeveloper.Controls.Add(lblNamaDeveloper);
            gbDataDeveloper.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDataDeveloper.Location = new Point(21, 96);
            gbDataDeveloper.Name = "gbDataDeveloper";
            gbDataDeveloper.Size = new Size(753, 123);
            gbDataDeveloper.TabIndex = 3;
            gbDataDeveloper.TabStop = false;
            gbDataDeveloper.Text = "DATA DEVELOPER";
            // 
            // lblNamaDeveloper
            // 
            lblNamaDeveloper.AutoSize = true;
            lblNamaDeveloper.Location = new Point(17, 26);
            lblNamaDeveloper.Name = "lblNamaDeveloper";
            lblNamaDeveloper.Size = new Size(116, 17);
            lblNamaDeveloper.TabIndex = 0;
            lblNamaDeveloper.Text = "Nama Developer :";
            // 
            // lblPilihProyek
            // 
            lblPilihProyek.AutoSize = true;
            lblPilihProyek.Location = new Point(17, 59);
            lblPilihProyek.Name = "lblPilihProyek";
            lblPilihProyek.Size = new Size(86, 17);
            lblPilihProyek.TabIndex = 1;
            lblPilihProyek.Text = "Pilih Proyek :";
            // 
            // lblStatusKontrak
            // 
            lblStatusKontrak.AutoSize = true;
            lblStatusKontrak.Location = new Point(17, 96);
            lblStatusKontrak.Name = "lblStatusKontrak";
            lblStatusKontrak.Size = new Size(105, 17);
            lblStatusKontrak.TabIndex = 2;
            lblStatusKontrak.Text = "Status Kontrak :";
            // 
            // gbDataKinerja
            // 
            gbDataKinerja.Controls.Add(lblJumlahBugDes);
            gbDataKinerja.Controls.Add(lblJumlahFitur);
            gbDataKinerja.Controls.Add(textBox3);
            gbDataKinerja.Controls.Add(textBox2);
            gbDataKinerja.Controls.Add(lblJumlahBug);
            gbDataKinerja.Controls.Add(lblFiturSelesai);
            gbDataKinerja.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDataKinerja.Location = new Point(21, 225);
            gbDataKinerja.Name = "gbDataKinerja";
            gbDataKinerja.Size = new Size(753, 100);
            gbDataKinerja.TabIndex = 4;
            gbDataKinerja.TabStop = false;
            gbDataKinerja.Text = "DATA KINERJA";
            // 
            // lblFiturSelesai
            // 
            lblFiturSelesai.AutoSize = true;
            lblFiturSelesai.Font = new Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFiturSelesai.Location = new Point(17, 35);
            lblFiturSelesai.Name = "lblFiturSelesai";
            lblFiturSelesai.Size = new Size(71, 16);
            lblFiturSelesai.TabIndex = 0;
            lblFiturSelesai.Text = "Fitur Selesai :";
            // 
            // lblJumlahBug
            // 
            lblJumlahBug.AutoSize = true;
            lblJumlahBug.Font = new Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJumlahBug.Location = new Point(17, 68);
            lblJumlahBug.Name = "lblJumlahBug";
            lblJumlahBug.Size = new Size(68, 16);
            lblJumlahBug.TabIndex = 1;
            lblJumlahBug.Text = "Jumlah Bug :";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(139, 23);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(349, 25);
            textBox1.TabIndex = 3;
            // 
            // gbDaftarPerformaTim
            // 
            gbDaftarPerformaTim.Controls.Add(dvgDaftarPerformaTim);
            gbDaftarPerformaTim.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDaftarPerformaTim.Location = new Point(21, 376);
            gbDaftarPerformaTim.Name = "gbDaftarPerformaTim";
            gbDaftarPerformaTim.Size = new Size(753, 100);
            gbDaftarPerformaTim.TabIndex = 5;
            gbDaftarPerformaTim.TabStop = false;
            gbDaftarPerformaTim.Text = "DAFTAR PERFORMA TIM";
            // 
            // dvgDaftarPerformaTim
            // 
            dvgDaftarPerformaTim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgDaftarPerformaTim.Location = new Point(17, 22);
            dvgDaftarPerformaTim.Name = "dvgDaftarPerformaTim";
            dvgDaftarPerformaTim.Size = new Size(718, 72);
            dvgDaftarPerformaTim.TabIndex = 0;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(58, 328);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(120, 45);
            btnInsert.TabIndex = 2;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(351, 331);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 43);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // lblDelete
            // 
            lblDelete.Location = new Point(633, 332);
            lblDelete.Name = "lblDelete";
            lblDelete.Size = new Size(113, 39);
            lblDelete.TabIndex = 7;
            lblDelete.Text = "DELETE";
            lblDelete.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(93, 27);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 25);
            textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(93, 65);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 25);
            textBox3.TabIndex = 3;
            // 
            // lblJumlahFitur
            // 
            lblJumlahFitur.AutoSize = true;
            lblJumlahFitur.Font = new Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJumlahFitur.Location = new Point(210, 30);
            lblJumlahFitur.Name = "lblJumlahFitur";
            lblJumlahFitur.Size = new Size(143, 16);
            lblJumlahFitur.TabIndex = 4;
            lblJumlahFitur.Text = "(jumlah fitur yang digunakan)";
            // 
            // lblJumlahBugDes
            // 
            lblJumlahBugDes.AutoSize = true;
            lblJumlahBugDes.Font = new Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJumlahBugDes.Location = new Point(210, 68);
            lblJumlahBugDes.Name = "lblJumlahBugDes";
            lblJumlahBugDes.Size = new Size(143, 16);
            lblJumlahBugDes.TabIndex = 5;
            lblJumlahBugDes.Text = "(jumlah bug yang ditemukan)";
            // 
            // cbPilihProyek
            // 
            cbPilihProyek.FormattingEnabled = true;
            cbPilihProyek.Location = new Point(137, 56);
            cbPilihProyek.Name = "cbPilihProyek";
            cbPilihProyek.Size = new Size(351, 25);
            cbPilihProyek.TabIndex = 4;
            // 
            // cbStatusKontrak
            // 
            cbStatusKontrak.FormattingEnabled = true;
            cbStatusKontrak.Location = new Point(137, 92);
            cbStatusKontrak.Name = "cbStatusKontrak";
            cbStatusKontrak.Size = new Size(351, 25);
            cbStatusKontrak.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 488);
            Controls.Add(lblDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(gbDaftarPerformaTim);
            Controls.Add(gbDataKinerja);
            Controls.Add(gbDataDeveloper);
            Controls.Add(lblDeveloper);
            Controls.Add(lblAppTitle);
            Controls.Add(pcLogo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pcLogo).EndInit();
            gbDataDeveloper.ResumeLayout(false);
            gbDataDeveloper.PerformLayout();
            gbDataKinerja.ResumeLayout(false);
            gbDataKinerja.PerformLayout();
            gbDaftarPerformaTim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dvgDaftarPerformaTim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pcLogo;
        private Label lblAppTitle;
        private Label lblDeveloper;
        private GroupBox gbDataDeveloper;
        private TextBox textBox1;
        private Label lblStatusKontrak;
        private Label lblPilihProyek;
        private Label lblNamaDeveloper;
        private GroupBox gbDataKinerja;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label lblJumlahBug;
        private Label lblFiturSelesai;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox gbDaftarPerformaTim;
        private DataGridView dvgDaftarPerformaTim;
        private Button btnInsert;
        private Button btnUpdate;
        private Button lblDelete;
        private Label lblJumlahBugDes;
        private Label lblJumlahFitur;
        private ComboBox cbStatusKontrak;
        private ComboBox cbPilihProyek;
    }
}
