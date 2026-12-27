using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SudokuMaster.Data;

namespace SudokuMaster.Forms
{
    public partial class KayitForm : Form
    {
        public KayitForm()
        {
            InitializeComponent();
        }

        private void KayitForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlKayit_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(sifreTekrar))
            {
                MessageBox.Show("Lütfen bütün alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (kullaniciAdi.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az üç karakter olmalıdır.");
                return;
            }
            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.");
                return;
            }
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler birbiriyle eşleşmiyor!");
                txtSifreTekrar.Clear();
                txtSifreTekrar.Focus();
                return;
            }
            if (DatabaseManager.KullaniciAdiVarMi(kullaniciAdi))
            {
                MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor!");
                txtKullaniciAdi.Focus();
                return;
            }
            bool kayitBasarili = DatabaseManager.KullaniciEkle(kullaniciAdi, sifre);
            if (kayitBasarili)
            {
                MessageBox.Show("Kayıt başarıyla tamamlandı!", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu.", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
