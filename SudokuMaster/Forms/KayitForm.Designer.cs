namespace SudokuMaster.Forms
{
    partial class KayitForm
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
            lblBaslik = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnKayitOl = new Button();
            btnGeri = new Button();
            pnlKayit = new Panel();
            txtSifreTekrar = new TextBox();
            lblSifreTekrar = new Label();
            lblAltBaslik = new Label();
            pnlKayit.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(52, 70, 56);
            lblBaslik.Location = new Point(41, 28);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(508, 67);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "SUDOKU MASTER";
            lblBaslik.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKullaniciAdi.ForeColor = Color.FromArgb(89, 102, 83);
            lblKullaniciAdi.Location = new Point(70, 140);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(196, 40);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı ";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.White;
            txtKullaniciAdi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtKullaniciAdi.ForeColor = Color.FromArgb(52, 70, 56);
            txtKullaniciAdi.Location = new Point(70, 183);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(479, 50);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSifre.ForeColor = Color.FromArgb(89, 102, 83);
            lblSifre.Location = new Point(70, 249);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(88, 40);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre ";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.White;
            txtSifre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifre.ForeColor = Color.FromArgb(52, 70, 56);
            txtSifre.Location = new Point(70, 301);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(479, 50);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.FromArgb(163, 177, 138);
            btnKayitOl.FlatAppearance.BorderSize = 0;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(70, 495);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(479, 50);
            btnKayitOl.TabIndex = 5;
            btnKayitOl.Text = "KAYIT OL";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.FromArgb(218, 215, 197);
            btnGeri.FlatAppearance.BorderSize = 0;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGeri.ForeColor = Color.FromArgb(52, 70, 56);
            btnGeri.Location = new Point(70, 551);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(479, 50);
            btnGeri.TabIndex = 6;
            btnGeri.Text = "GERİ DÖN";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // pnlKayit
            // 
            pnlKayit.BackColor = Color.FromArgb(247, 245, 235);
            pnlKayit.BorderStyle = BorderStyle.FixedSingle;
            pnlKayit.Controls.Add(txtSifreTekrar);
            pnlKayit.Controls.Add(btnGeri);
            pnlKayit.Controls.Add(lblSifreTekrar);
            pnlKayit.Controls.Add(lblAltBaslik);
            pnlKayit.Controls.Add(lblBaslik);
            pnlKayit.Controls.Add(lblKullaniciAdi);
            pnlKayit.Controls.Add(btnKayitOl);
            pnlKayit.Controls.Add(txtKullaniciAdi);
            pnlKayit.Controls.Add(txtSifre);
            pnlKayit.Controls.Add(lblSifre);
            pnlKayit.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            pnlKayit.Location = new Point(383, 36);
            pnlKayit.Name = "pnlKayit";
            pnlKayit.Size = new Size(620, 630);
            pnlKayit.TabIndex = 7;
            pnlKayit.Paint += pnlKayit_Paint;
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.BackColor = Color.White;
            txtSifreTekrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifreTekrar.ForeColor = Color.FromArgb(52, 70, 56);
            txtSifreTekrar.Location = new Point(70, 424);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(479, 50);
            txtSifreTekrar.TabIndex = 9;
            txtSifreTekrar.UseSystemPasswordChar = true;
            // 
            // lblSifreTekrar
            // 
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSifreTekrar.ForeColor = Color.FromArgb(89, 102, 83);
            lblSifreTekrar.Location = new Point(70, 370);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Size = new Size(182, 40);
            lblSifreTekrar.TabIndex = 8;
            lblSifreTekrar.Text = "Şifre Tekrar ";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAltBaslik.ForeColor = Color.FromArgb(89, 102, 83);
            lblAltBaslik.Location = new Point(103, 82);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(382, 41);
            lblAltBaslik.TabIndex = 7;
            lblAltBaslik.Text = "Yeni Hesap Oluştur";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // KayitForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(233, 232, 220);
            ClientSize = new Size(1340, 697);
            Controls.Add(pnlKayit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "KayitForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sudoku Master-Kayıt";
            Load += KayitForm_Load;
            pnlKayit.ResumeLayout(false);
            pnlKayit.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnKayitOl;
        private Button btnGeri;
        private Panel pnlKayit;
        private Label lblAltBaslik;
        private Label lblSifreTekrar;
        private TextBox txtSifreTekrar;
    }
}