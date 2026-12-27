namespace SudokuMaster.Forms
{
    partial class GirisForm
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
            pnlGiris = new Panel();
            chkSifreGoster = new CheckBox();
            btnKayitOl = new Button();
            lblKayitBilgi = new Label();
            btnGirisYap = new Button();
            txtSifre = new TextBox();
            lblSifre = new Label();
            txtKullaniciAdi = new TextBox();
            lblKullaniciAdi = new Label();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            pnlGiris.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGiris
            // 
            pnlGiris.BackColor = Color.FromArgb(247, 245, 235);
            pnlGiris.BorderStyle = BorderStyle.FixedSingle;
            pnlGiris.Controls.Add(chkSifreGoster);
            pnlGiris.Controls.Add(btnKayitOl);
            pnlGiris.Controls.Add(lblKayitBilgi);
            pnlGiris.Controls.Add(btnGirisYap);
            pnlGiris.Controls.Add(txtSifre);
            pnlGiris.Controls.Add(lblSifre);
            pnlGiris.Controls.Add(txtKullaniciAdi);
            pnlGiris.Controls.Add(lblKullaniciAdi);
            pnlGiris.Controls.Add(lblAltBaslik);
            pnlGiris.Controls.Add(lblBaslik);
            pnlGiris.Location = new Point(670, 50);
            pnlGiris.Name = "pnlGiris";
            pnlGiris.Size = new Size(620, 630);
            pnlGiris.TabIndex = 0;
            pnlGiris.Paint += pnlGiris_Paint;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.ForeColor = Color.FromArgb(46, 64, 51);
            chkSifreGoster.Location = new Point(90, 346);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(188, 36);
            chkSifreGoster.TabIndex = 9;
            chkSifreGoster.Text = "Şifreyi Göster";
            chkSifreGoster.UseVisualStyleBackColor = true;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.FromArgb(52, 70, 56);
            btnKayitOl.FlatAppearance.BorderSize = 0;
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(90, 513);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(455, 50);
            btnKayitOl.TabIndex = 8;
            btnKayitOl.Text = "KAYIT OL";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // lblKayitBilgi
            // 
            lblKayitBilgi.BackColor = Color.Transparent;
            lblKayitBilgi.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblKayitBilgi.ForeColor = Color.FromArgb(89, 102, 83);
            lblKayitBilgi.Location = new Point(90, 459);
            lblKayitBilgi.Name = "lblKayitBilgi";
            lblKayitBilgi.Size = new Size(448, 30);
            lblKayitBilgi.TabIndex = 7;
            lblKayitBilgi.Text = "Hesabın yok mu? Kayıt ol!";
            lblKayitBilgi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.FromArgb(163, 177, 138);
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(90, 388);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(455, 50);
            btnGirisYap.TabIndex = 6;
            btnGirisYap.Text = "GİRİŞ YAP";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.White;
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifre.ForeColor = Color.FromArgb(52, 70, 56);
            txtSifre.Location = new Point(90, 290);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(455, 50);
            txtSifre.TabIndex = 5;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.BackColor = Color.Transparent;
            lblSifre.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSifre.ForeColor = Color.FromArgb(89, 102, 83);
            lblSifre.Location = new Point(90, 233);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(76, 37);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre";
            lblSifre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.White;
            txtKullaniciAdi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtKullaniciAdi.ForeColor = Color.FromArgb(52, 70, 56);
            txtKullaniciAdi.Location = new Point(90, 180);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(455, 50);
            txtKullaniciAdi.TabIndex = 3;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.BackColor = Color.Transparent;
            lblKullaniciAdi.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKullaniciAdi.ForeColor = Color.FromArgb(89, 102, 83);
            lblKullaniciAdi.Location = new Point(90, 130);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(350, 30);
            lblKullaniciAdi.TabIndex = 2;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            lblKullaniciAdi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAltBaslik.ForeColor = Color.FromArgb(89, 102, 83);
            lblAltBaslik.Location = new Point(90, 95);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(455, 35);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Hesabına Giriş Yap";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(52, 70, 56);
            lblBaslik.Location = new Point(90, 35);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(455, 50);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "SUDOKU MASTER";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(163, 177, 138);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(50, 50);
            panel1.Name = "panel1";
            panel1.Size = new Size(620, 630);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(39, 234);
            label1.Name = "label1";
            label1.Size = new Size(538, 92);
            label1.TabIndex = 0;
            label1.Text = "HOŞ GELDİNİZ!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.FromArgb(232, 240, 234);
            label2.Location = new Point(98, 326);
            label2.Name = "label2";
            label2.Size = new Size(395, 40);
            label2.TabIndex = 1;
            label2.Text = "\"Mantık ve Strateji Bulmacası\"";
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(233, 232, 220);
            ClientSize = new Size(1340, 697);
            Controls.Add(panel1);
            Controls.Add(pnlGiris);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sudoku Master-Giriş";
            pnlGiris.ResumeLayout(false);
            pnlGiris.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGiris;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGirisYap;
        private Label lblKayitBilgi;
        private Button btnKayitOl;
        private Panel panel1;
        private CheckBox chkSifreGoster;
        private Label label2;
        private Label label1;
    }
}