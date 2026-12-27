using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SudokuMaster.Forms
{
    public partial class AnaMenuForm : Form
    {
        private int kullaniciId;
        private string kullaniciAdi;
        public AnaMenuForm(int id, string ad)
        {
            InitializeComponent();

            kullaniciId = id;
            kullaniciAdi = ad;

            lblHosgeldin.Text = "Hoş geldin," + kullaniciAdi + "!";

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnYeniOyun_Click(object sender, EventArgs e)
        {
            SeviyeSecimForm seviyeForm = new SeviyeSecimForm(kullaniciId, kullaniciAdi);
            this.Hide();
            seviyeForm.ShowDialog();
            this.Show();
        }

        private void btnIstatistikler_Click(object sender, EventArgs e)
        {
            IstatistikForm istatistikEkrani = new IstatistikForm(kullaniciId, kullaniciAdi);
            this.Hide();
            istatistikEkrani.ShowDialog();
            this.Show();
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {

        }

        private void AnaMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void yeniOyunToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SeviyeSecimForm seviyeForm = new SeviyeSecimForm(kullaniciId, kullaniciAdi);
            this.Hide();
            seviyeForm.ShowDialog();
            this.Show();
        }

        private void istatistiklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IstatistikForm istatistikEkrani = new IstatistikForm(kullaniciId, kullaniciAdi);
            this.Hide();
            istatistikEkrani.ShowDialog();
            this.Show();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void sudokuKurallarıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "SUDOKU KURALLARI:\n\n" +
                "1. Her satırda 1'den 9'a kadar rakamlar tekrarsız yer almalıdır.\n" +
                "2. Her sütunda 1'den 9'a kadar rakamlar tekrarsız yer almalıdır.\n" +
                "3. Her 3x3 kalın çizgili kutuda 1'den 9'a kadar rakamlar tekrarsız yer almalıdır.\n\n" +
                "PUANLAMA:\n" +
                "Başlangıç puanı: 200 Puan\n" +
                "Doğru kutu: +10 Puan | Hatalı kutu: -5 Puan | İpucu: -15 Puan | Tamamlama Bonus: +50 Puan",
                "Sukodu Kuralları ve Puanlama",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void hakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "SUDOKU MASTER v1.0\n\n" +
                "Görsel Programlama Dersi Dönem Projesi\n" +
                "Backtracking Algoritması & SQLite Veritabanı Tabanlı Masaüstü Uygulaması",
                "Uygulama Hakkında",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
