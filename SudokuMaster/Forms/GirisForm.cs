using SudokuMaster.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SudokuMaster.Forms
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        private void pnlGiris_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.");
                return;
            }

            int kullaniciId;
            string kayitliHash;
            byte[] kayitliTuz;

            bool kullaniciBulundu = DatabaseManager.KullaniciBilgileriniGetir(kullaniciAdi, out kullaniciId, out kayitliHash, out kayitliTuz);
            if (!kullaniciBulundu)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                return;
            }
            bool sifreDogru = DatabaseManager.SifreKontrolEt(sifre, kayitliHash, kayitliTuz);
            if (sifreDogru)
            {
                MessageBox.Show("Giriş başarılı!");

                AnaMenuForm anaMenu = new AnaMenuForm(kullaniciId, kullaniciAdi);
                this.Hide();
                anaMenu.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            KayitForm kayitForm = new KayitForm();

            kayitForm.ShowDialog();

        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }
    }
}
