using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SudokuMaster.Algorithms;
using SudokuMaster.Data;

namespace SudokuMaster.Forms
{
    public partial class OyunForm : Form
    {
        private int kullaniciId;
        private string kullaniciAdi;
        private string secilenSeviye;
        private TextBox[,] hucreler = new TextBox[9, 9];

        private SudokuEngine oyunMotoru = new SudokuEngine();
        private int[,] mevcutTahta = new int[9, 9];
        private int gecenSaniye = 0;
        private int puan = 200;
        private TextBox? seciliKutu = null;
        public OyunForm(int id, string ad, string seviye)
        {
            InitializeComponent();
            kullaniciId = id;
            kullaniciAdi = ad;
            secilenSeviye = seviye;
            lblSeviye.Text = $"Seviye: {secilenSeviye}";
            lblPuan.Text = puan.ToString();

            SudokuTahtasiniOlustur();
            YeniOyunuBaslat();
        }

        private void SudokuTahtasiniOlustur()
        {
            tblSudoku.Controls.Clear();
            tblSudoku.Padding = new Padding(2);
            tblSudoku.BackColor = Color.FromArgb(76, 99, 82);
            tblSudoku.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            Color blokRengi = Color.FromArgb(76, 99, 82);

            for (int satir = 0; satir < 9; satir++)
            {
                for (int sutun = 0; sutun < 9; sutun++)
                {
                    int sagKalinlik = (sutun % 3 == 2 && sutun != 8) ? 3 : 0;
                    int altKalinlik = (satir % 3 == 2 && satir != 8) ? 3 : 0;

                    Panel hucrePaneli = new Panel();

                    hucrePaneli.Dock = DockStyle.Fill;
                    hucrePaneli.Margin = new Padding(0);
                    hucrePaneli.BackColor = blokRengi;
                    hucrePaneli.Padding = new Padding(0, 0, sagKalinlik, altKalinlik);

                    TextBox hucre = new TextBox();

                    hucre.Multiline = true;
                    hucre.Dock = DockStyle.Fill;
                    hucre.TextAlign = HorizontalAlignment.Center;
                    hucre.MaxLength = 1;
                    hucre.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                    hucre.BorderStyle = BorderStyle.None;
                    hucre.BackColor = Color.White;

                    hucreler[satir, sutun] = hucre;

                    hucrePaneli.Controls.Add(hucre);

                    tblSudoku.Controls.Add(hucrePaneli, sutun, satir);
                }
            }
        }
        private void YeniOyunuBaslat()
        {
            gecenSaniye = 0;
            puan = 200;
            lblSeviye.Text = "Seviye: " + secilenSeviye;
            lblSure.Text = "00:00";
            lblPuan.Text = "200";
            tmrOyun.Start();
            mevcutTahta = oyunMotoru.BulmacaUret(secilenSeviye);

            for (int satir = 0; satir < 9; satir++)
            {
                for (int sutun = 0; sutun < 9; sutun++)
                {
                    int deger = mevcutTahta[satir, sutun];
                    TextBox kutu = hucreler[satir, sutun];

                    if (deger != 0)
                    {
                        kutu.Text = deger.ToString();
                        kutu.ReadOnly = true;
                        kutu.ForeColor = Color.FromArgb(46, 64, 51);
                        kutu.BackColor = Color.FromArgb(232, 240, 234);
                    }
                    else
                    {
                        kutu.Text = "";
                        kutu.ReadOnly = false;
                        kutu.ForeColor = Color.FromArgb(0, 110, 180);
                        kutu.BackColor = Color.White;
                        kutu.Enter += Kutu_Enter;
                        kutu.KeyPress += Kutu_KeyPress;
                    }
                }
            }
        }
        private void Kutu_Enter(object? sender, EventArgs e)
        {
            seciliKutu = sender as TextBox;
        }
        private void Kutu_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '1' || e.KeyChar > '9'))
            {
                e.Handled = true;
            }
        }

        private void OyunForm_Load(object sender, EventArgs e)
        {

        }

        private void lblBaslikPuan_Click(object sender, EventArgs e)
        {

        }

        private void btnKontrolEt_Click(object sender, EventArgs e)
        {
            int hataliSayisi = 0;
            int bosSayisi = 0;
            int dogruSayisi = 0;

            for (int satir  = 0; satir < 9; satir++)
            {
                for (int sutun = 0; sutun < 9; sutun++)
                {
                    TextBox kutu = hucreler[satir, sutun];
                    if (kutu.ReadOnly) continue;

                    if (string.IsNullOrWhiteSpace(kutu.Text))
                    {
                        bosSayisi++;
                        kutu.BackColor = Color.White;
                    }
                    else if (int.Parse(kutu.Text) == oyunMotoru.CozumTahtasi[satir, sutun])
                    {
                        dogruSayisi++;
                        kutu.BackColor = Color.FromArgb(225, 245, 230);
                    }
                    else
                    {
                        hataliSayisi++;
                        kutu.BackColor = Color.MistyRose;
                    }
                }
            }
            if (hataliSayisi > 0)
            {
                puan = Math.Max(0, puan - (hataliSayisi * 5));
                lblPuan.Text = puan.ToString();
                MessageBox.Show($"Tahtada {hataliSayisi} adet hatalı sayı var! kırmızı kutuları düzeltin.", "Kontrol Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if ( bosSayisi > 0)
            {
                puan += dogruSayisi * 10;
                lblPuan.Text = puan.ToString();
                MessageBox.Show($"Şu ana kadarki girişlerin doğru! Kalan boş kutu sayısı: {bosSayisi}", "İyi gidiyorsun", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                tmrOyun.Stop();
                puan += (dogruSayisi * 10) + 50;
                lblPuan.Text = puan.ToString();
                DatabaseManager.OyunSonucuKaydet(kullaniciId, secilenSeviye, puan, gecenSaniye);
                MessageBox.Show($"Tebrikler {kullaniciAdi}! Sudoku'yu {lblSure.Text} sürede ve {puan} puanla tamamladın!", "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnKontrolEt.Enabled = false;
                btnIpucu.Enabled = false;
            }
        }

        private void btnIpucu_Click(object sender, EventArgs e)
        {
            if (seciliKutu == null || seciliKutu.ReadOnly)
            {
                MessageBox.Show("Lütfen ipucu almak için önce boş bir kutuya tıklayın!", "İpucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            for (int satir = 0; satir < 9; satir++)
            {
                for (int sutun  = 0; sutun < 9; sutun++)
                {
                    if (hucreler[satir, sutun] == seciliKutu)
                    {
                        seciliKutu.Text = oyunMotoru.CozumTahtasi[satir, sutun].ToString();
                        seciliKutu.ReadOnly = true;
                        seciliKutu.BackColor = Color.FromArgb(220, 245, 225);
                        seciliKutu.ForeColor = Color.DarkGreen;

                        puan = Math.Max(0, puan - 15);
                        lblPuan.Text = puan.ToString();
                        return;
                    }
                }
            }
        }

        private void btnOyunuBitir_Click(object sender, EventArgs e)
        {
            tmrOyun.Stop();
            this.Close();
        }

        private void tmrOyun_Tick(object sender, EventArgs e)
        {
            gecenSaniye++;
            int dakika = gecenSaniye / 60;
            int saniye = gecenSaniye % 60;
            lblSure.Text = dakika.ToString("00") + ":" + saniye.ToString("00");
        }
    }
}
