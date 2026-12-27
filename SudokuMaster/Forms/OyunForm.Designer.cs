namespace SudokuMaster.Forms
{
    partial class OyunForm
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
            pnlOyun = new Panel();
            lblSeviye = new Label();
            pnlOyunBilgileri = new Panel();
            btnOyunuBitir = new Button();
            btnIpucu = new Button();
            btnKontrolEt = new Button();
            lblPuan = new Label();
            lblBaslikPuan = new Label();
            lblSure = new Label();
            lblSureBaslik = new Label();
            tblSudoku = new TableLayoutPanel();
            lblOyunAltBaslik = new Label();
            lblOyunBaslik = new Label();
            tmrOyun = new System.Windows.Forms.Timer(components);
            pnlOyun.SuspendLayout();
            pnlOyunBilgileri.SuspendLayout();
            SuspendLayout();
            // 
            // pnlOyun
            // 
            pnlOyun.BackColor = Color.FromArgb(232, 239, 226);
            pnlOyun.Controls.Add(lblSeviye);
            pnlOyun.Controls.Add(pnlOyunBilgileri);
            pnlOyun.Controls.Add(tblSudoku);
            pnlOyun.Controls.Add(lblOyunAltBaslik);
            pnlOyun.Controls.Add(lblOyunBaslik);
            pnlOyun.Location = new Point(89, 22);
            pnlOyun.Name = "pnlOyun";
            pnlOyun.Size = new Size(1248, 761);
            pnlOyun.TabIndex = 0;
            // 
            // lblSeviye
            // 
            lblSeviye.AutoSize = true;
            lblSeviye.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblSeviye.ForeColor = Color.FromArgb(100, 120, 100);
            lblSeviye.Location = new Point(601, 126);
            lblSeviye.Name = "lblSeviye";
            lblSeviye.Size = new Size(97, 37);
            lblSeviye.TabIndex = 7;
            lblSeviye.Text = "label1";
            // 
            // pnlOyunBilgileri
            // 
            pnlOyunBilgileri.BackColor = Color.FromArgb(233, 232, 220);
            pnlOyunBilgileri.Controls.Add(btnOyunuBitir);
            pnlOyunBilgileri.Controls.Add(btnIpucu);
            pnlOyunBilgileri.Controls.Add(btnKontrolEt);
            pnlOyunBilgileri.Controls.Add(lblPuan);
            pnlOyunBilgileri.Controls.Add(lblBaslikPuan);
            pnlOyunBilgileri.Controls.Add(lblSure);
            pnlOyunBilgileri.Controls.Add(lblSureBaslik);
            pnlOyunBilgileri.Location = new Point(709, 210);
            pnlOyunBilgileri.Name = "pnlOyunBilgileri";
            pnlOyunBilgileri.Size = new Size(473, 495);
            pnlOyunBilgileri.TabIndex = 6;
            // 
            // btnOyunuBitir
            // 
            btnOyunuBitir.BackColor = Color.FromArgb(166, 110, 99);
            btnOyunuBitir.FlatAppearance.BorderSize = 0;
            btnOyunuBitir.FlatStyle = FlatStyle.Flat;
            btnOyunuBitir.Font = new Font("Segoe UI Black", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnOyunuBitir.ForeColor = Color.White;
            btnOyunuBitir.Location = new Point(32, 406);
            btnOyunuBitir.Name = "btnOyunuBitir";
            btnOyunuBitir.Size = new Size(413, 59);
            btnOyunuBitir.TabIndex = 6;
            btnOyunuBitir.Text = "OYUNU BİTİR";
            btnOyunuBitir.UseVisualStyleBackColor = false;
            btnOyunuBitir.Click += btnOyunuBitir_Click;
            // 
            // btnIpucu
            // 
            btnIpucu.BackColor = Color.FromArgb(120, 145, 124);
            btnIpucu.FlatAppearance.BorderSize = 0;
            btnIpucu.FlatStyle = FlatStyle.Flat;
            btnIpucu.Font = new Font("Segoe UI Black", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnIpucu.ForeColor = Color.White;
            btnIpucu.Location = new Point(32, 332);
            btnIpucu.Name = "btnIpucu";
            btnIpucu.Size = new Size(413, 59);
            btnIpucu.TabIndex = 5;
            btnIpucu.Text = "İPUCU";
            btnIpucu.UseVisualStyleBackColor = false;
            btnIpucu.Click += btnIpucu_Click;
            // 
            // btnKontrolEt
            // 
            btnKontrolEt.BackColor = Color.FromArgb(76, 99, 82);
            btnKontrolEt.FlatAppearance.BorderSize = 0;
            btnKontrolEt.FlatStyle = FlatStyle.Flat;
            btnKontrolEt.Font = new Font("Segoe UI Black", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKontrolEt.ForeColor = Color.White;
            btnKontrolEt.Location = new Point(32, 259);
            btnKontrolEt.Name = "btnKontrolEt";
            btnKontrolEt.Size = new Size(413, 59);
            btnKontrolEt.TabIndex = 4;
            btnKontrolEt.Text = "KONTROL ET";
            btnKontrolEt.UseVisualStyleBackColor = false;
            btnKontrolEt.Click += btnKontrolEt_Click;
            // 
            // lblPuan
            // 
            lblPuan.AutoSize = true;
            lblPuan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblPuan.ForeColor = Color.FromArgb(76, 99, 82);
            lblPuan.Location = new Point(32, 186);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(38, 45);
            lblPuan.TabIndex = 3;
            lblPuan.Text = "0";
            // 
            // lblBaslikPuan
            // 
            lblBaslikPuan.AutoSize = true;
            lblBaslikPuan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslikPuan.ForeColor = Color.FromArgb(52, 70, 56);
            lblBaslikPuan.Location = new Point(32, 141);
            lblBaslikPuan.Name = "lblBaslikPuan";
            lblBaslikPuan.Size = new Size(110, 45);
            lblBaslikPuan.TabIndex = 2;
            lblBaslikPuan.Text = "PUAN";
            lblBaslikPuan.Click += lblBaslikPuan_Click;
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSure.ForeColor = Color.FromArgb(76, 99, 82);
            lblSure.Location = new Point(32, 71);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(101, 45);
            lblSure.TabIndex = 1;
            lblSure.Text = "00:00";
            // 
            // lblSureBaslik
            // 
            lblSureBaslik.AutoSize = true;
            lblSureBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSureBaslik.ForeColor = Color.FromArgb(52, 70, 56);
            lblSureBaslik.Location = new Point(32, 26);
            lblSureBaslik.Name = "lblSureBaslik";
            lblSureBaslik.Size = new Size(99, 45);
            lblSureBaslik.TabIndex = 0;
            lblSureBaslik.Text = "SÜRE";
            // 
            // tblSudoku
            // 
            tblSudoku.ColumnCount = 9;
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.1111107F));
            tblSudoku.Location = new Point(75, 210);
            tblSudoku.Name = "tblSudoku";
            tblSudoku.RowCount = 9;
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111116F));
            tblSudoku.Size = new Size(495, 495);
            tblSudoku.TabIndex = 5;
            // 
            // lblOyunAltBaslik
            // 
            lblOyunAltBaslik.Font = new Font("Segoe UI Semibold", 10.125F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblOyunAltBaslik.ForeColor = Color.FromArgb(100, 120, 100);
            lblOyunAltBaslik.Location = new Point(138, 74);
            lblOyunAltBaslik.Name = "lblOyunAltBaslik";
            lblOyunAltBaslik.Size = new Size(999, 35);
            lblOyunAltBaslik.TabIndex = 1;
            lblOyunAltBaslik.Text = "SUDOKU OYUN EKRANI";
            lblOyunAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOyunBaslik
            // 
            lblOyunBaslik.Font = new Font("Georgia", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOyunBaslik.ForeColor = Color.FromArgb(65, 95, 72);
            lblOyunBaslik.Location = new Point(138, 15);
            lblOyunBaslik.Name = "lblOyunBaslik";
            lblOyunBaslik.Size = new Size(999, 59);
            lblOyunBaslik.TabIndex = 0;
            lblOyunBaslik.Text = "SUDOKU MASTER";
            lblOyunBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tmrOyun
            // 
            tmrOyun.Interval = 1000;
            tmrOyun.Tick += tmrOyun_Tick;
            // 
            // OyunForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1424, 804);
            Controls.Add(pnlOyun);
            Name = "OyunForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sudoku Master-Yeni Oyun";
            Load += OyunForm_Load;
            pnlOyun.ResumeLayout(false);
            pnlOyun.PerformLayout();
            pnlOyunBilgileri.ResumeLayout(false);
            pnlOyunBilgileri.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlOyun;
        private Label lblOyunAltBaslik;
        private Label lblOyunBaslik;
        private TableLayoutPanel tblSudoku;
        private Panel pnlOyunBilgileri;
        private Label lblPuan;
        private Label lblBaslikPuan;
        private Label lblSure;
        private Label lblSureBaslik;
        private Button btnOyunuBitir;
        private Button btnIpucu;
        private Button btnKontrolEt;
        private Label lblSeviye;
        private System.Windows.Forms.Timer tmrOyun;
    }
}