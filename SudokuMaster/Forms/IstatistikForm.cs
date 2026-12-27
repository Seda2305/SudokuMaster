using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using SudokuMaster.Data;

namespace SudokuMaster.Forms
{
    public partial class IstatistikForm : Form
    {
        private int kullaniciId;
        private string kullaniciAdi;
        private DataTable gecmisTablosu = new DataTable();
        public IstatistikForm(int id, string ad)
        {
            InitializeComponent();
            kullaniciId = id;
            kullaniciAdi = ad;

            this.Shown += (s, e) => VerileriYukle();
        }
        private void VerileriYukle()
        {
            using (SQLiteConnection baglanti = DatabaseManager.BaglantiOlustur())
            {
                baglanti.Open();

                string gecmisSorgu = "SELECT Seviye, Puan, Sure AS 'Süre (sn)', Tarih FROM OyunGecmisi WHERE KullaniciId = @id ORDER BY Id DESC";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(gecmisSorgu, baglanti))
                {
                    da.SelectCommand.Parameters.AddWithValue("@id", kullaniciId);
                    gecmisTablosu.Clear();
                    da.Fill(gecmisTablosu);
                    dgvGecmis.DataSource = gecmisTablosu;
                }
                string liderlikSorgu = @"
                    SELECT
                        k.KullaniciAdi AS 'Oyuncu Adı',
                        COUNT(o.Id) AS 'Oyun Sayısı',
                        IFNULL(SUM(o.Puan), 0) AS 'Toplam Puan',
                        IFNULL(MAX(o.Puan), 0) AS 'En Yüksek Puan'
                    FROM Kullanicilar k
                    LEFT JOIN OyunGecmisi o ON k.Id = o.KullaniciId
                    GROUP BY k.Id, k.KullaniciAdi
                    ORDER BY [Toplam Puan] DESC";
                using (SQLiteDataAdapter daLider = new SQLiteDataAdapter(liderlikSorgu, baglanti))
                {
                    DataTable liderTablo = new DataTable();
                    daLider.Fill(liderTablo);
                    dgvLiderlik.DataSource = liderTablo;
                    dgvLiderlik.DefaultCellStyle.ForeColor = Color.FromArgb(46, 64, 51);
                }
            }
            int toplamOyun = gecmisTablosu.Rows.Count;
            int toplamPuan = 0;
            int toplamSure = 0;

            foreach (DataRow satir in gecmisTablosu.Rows)
            {
                toplamPuan += Convert.ToInt32(satir["Puan"]);
                toplamSure += Convert.ToInt32(satir["Süre (sn)"]);
            }
            lblToplamOyun.Text = toplamOyun.ToString();
            lblToplamPuan.Text = toplamPuan.ToString();
            lblBasariOrani.Text = toplamOyun > 0 ? "%100" : "%0";
            lblOrtalamaSure.Text = toplamOyun > 0 ? Math.Round((toplamSure / 60.0) / toplamOyun, 1) + " dk" : "0 dk";

            GrafikleriOlustur();
        }
        private void GrafikleriOlustur()
        {
            int kolaySayi = 0, ortaSayi = 0,zorSayi = 0;
            foreach (DataRow satir in gecmisTablosu.Rows)
            {
                string seviye = satir["Seviye"].ToString() ?? "";
                if (seviye == "Kolay") kolaySayi++;
                else if (seviye == "Orta") ortaSayi++;
                else if (seviye == "Zor") zorSayi++;
            }
            chartSeviyeDagilimi.Series.Clear();
            chartSeviyeDagilimi.Legends.Clear();
            chartSeviyeDagilimi.ChartAreas.Clear();
            chartSeviyeDagilimi.ChartAreas.Add(new ChartArea("Alan1"));


            Series seriSeviye = new Series("Oyunlar");
            seriSeviye.ChartType = SeriesChartType.Pie;
            seriSeviye.IsValueShownAsLabel = true;
            seriSeviye["PointWidth"] = "0.45";
            if (kolaySayi > 0) seriSeviye.Points.AddXY("Kolay", kolaySayi);
            if (ortaSayi > 0) seriSeviye.Points.AddXY("Orta", ortaSayi);
            if (zorSayi > 0) seriSeviye.Points.AddXY("Zor", zorSayi);
            chartSeviyeDagilimi.Series.Add(seriSeviye);

            chartBasariOrani.Series.Clear();
            chartBasariOrani.Legends.Clear();
            chartBasariOrani.ChartAreas.Clear();

            ChartArea alan2 = new ChartArea("Alan2");
            alan2.AxisY2.Enabled = AxisEnabled.False;
            alan2.AxisX2.Enabled = AxisEnabled.False;
            alan2.AxisX.Interval = 1;
            alan2.AxisY.Interval = 250;
            alan2.AxisX.MajorGrid.Enabled = false;
            alan2.AxisY.MinorGrid.Enabled = false;
            alan2.AxisX.IsLabelAutoFit = false;
            alan2.AxisX.LabelStyle.Font = new Font("Segoe UI", 8f);
            chartBasariOrani.ChartAreas.Add(alan2);

            Series seriPuan = new Series("Puanlar");
            seriPuan.ChartType = SeriesChartType.Line;
            seriPuan.Color = Color.FromArgb(76, 99, 82);
            seriPuan.BorderWidth = 3;
            seriPuan.MarkerStyle = MarkerStyle.Circle;
            seriPuan.MarkerSize = 8;
            seriPuan.IsValueShownAsLabel = true;

            int oyunNo = 1;
            for (int i = gecmisTablosu.Rows.Count - 1; i >= 0; i--)
            {
                int puan = Convert.ToInt32(gecmisTablosu.Rows[i]["Puan"]);
                seriPuan.Points.AddXY(oyunNo, puan);
                oyunNo++;
            }
            chartBasariOrani.Series.Add(seriPuan);

        }


        private void lblPanelAdi_Click(object sender, EventArgs e)
        {

        }

        private void lblToplamPuan_Click(object sender, EventArgs e)
        {

        }

        private void btnCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = "CSV Dosyası (*.csv)|*.csv";
            kaydet.FileName = $"Sudoku_Gecmis_{kullaniciAdi}.csv";

            if (kaydet.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Seviye;Puan;Sure (sn);Tarih");

                foreach (DataRow satir in gecmisTablosu.Rows)
                {
                    sb.AppendLine($"{satir["Seviye"]};{satir["Puan"]};{satir["Süre (sn)"]};{satir["Tarih"]}");
                }

                File.WriteAllText(kaydet.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("CSV dosyası başarıyla kaydedildi!", "Dosya İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnTXT_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = "Metin Dosyası (*.txt)|*.txt";
            kaydet.FileName = $"Sudoku_Rapor_{kullaniciAdi}.txt";

            if (kaydet.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"SUDOKU MASTER - OYUN İSTATİSTİK RAPORU ({kullaniciAdi})");
                sb.AppendLine("Oluşturulma Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                sb.AppendLine("---------------------------------------------------");
                sb.AppendLine($"Toplam Oyun: {lblToplamOyun.Text} | Toplam Puan: {lblToplamPuan.Text} | Ort. Süre: {lblOrtalamaSure.Text}");
                sb.AppendLine("---------------------------------------------------");

                foreach (DataRow satir in gecmisTablosu.Rows)
                {
                    sb.AppendLine($"Seviye: {satir["Seviye"]} | Puan: {satir["Puan"]} | Süre: {satir["Süre (sn)"]} sn | Tarih: {satir["Tarih"]}");
                }

                File.WriteAllText(kaydet.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("TXT raporu başarıyla kaydedildi!", "Dosya İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
