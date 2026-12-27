using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SudokuMaster.Forms
{
    public partial class SeviyeSecimForm : Form
    {
        private int kullaniciId;
        private string kullaniciAdi;
        private string secilenSeviye = "";
        public SeviyeSecimForm(int id, string ad)
        {
            InitializeComponent();
            kullaniciId = id;
            kullaniciAdi = ad;
        }

        private void SeviyeSecimForm_Load(object sender, EventArgs e)
        {

        }

        private void btnKolay_Click(object sender, EventArgs e)
        {
            secilenSeviye = "Kolay";
            MessageBox.Show("Kolay seviye seçildi!", "Seviye Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOrta_Click(object sender, EventArgs e)
        {
            secilenSeviye = "Orta";
            MessageBox.Show("Orta seviye seçildi!", "Seviye Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnZor_Click(object sender, EventArgs e)
        {
            secilenSeviye = "Zor";
            MessageBox.Show("Zor seviye seçildi!", "Seviye Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            if (secilenSeviye == "")
            {
                MessageBox.Show("Lütfen önce bir zorluk seviyesi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OyunForm oyunEkrani = new OyunForm(kullaniciId, kullaniciAdi, secilenSeviye);
            this.Hide();
            oyunEkrani.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
