namespace SudokuMaster.Forms
{
    partial class IstatistikForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            pnlUstBaslik = new Panel();
            lblPanelAdi = new Label();
            lblLogo = new Label();
            lblIstatistiklerim = new Label();
            lblAltBaslik = new Label();
            pnlToplamOyun = new Panel();
            lblToplamOyunBaslik = new Label();
            lblToplamOyun = new Label();
            pnlToplamPuan = new Panel();
            lblToplamPuanBaslik = new Label();
            lblToplamPuan = new Label();
            pnlBasariOrani = new Panel();
            lblBasariBaslik = new Label();
            lblBasariOrani = new Label();
            pnlOrtalamaSure = new Panel();
            lblSureBaslik = new Label();
            lblOrtalamaSure = new Label();
            pnlLiderlikTablosu = new Panel();
            dgvLiderlik = new DataGridView();
            lblLiderlikAciklama = new Label();
            lblLiderlikBaslik = new Label();
            pnlGrafik1 = new Panel();
            chartSeviyeDagilimi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblGrafikBaslik = new Label();
            pnlGrafik2 = new Panel();
            chartBasariOrani = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblGrafik2Baslik = new Label();
            pnlSonOyunlar = new Panel();
            dgvGecmis = new DataGridView();
            lblSonOyunlarBaslik = new Label();
            pnlDosya = new Panel();
            btnMenu = new Button();
            btnTXT = new Button();
            btnCSV = new Button();
            lblDosyaBaslik = new Label();
            pnlUstBaslik.SuspendLayout();
            pnlToplamOyun.SuspendLayout();
            pnlToplamPuan.SuspendLayout();
            pnlBasariOrani.SuspendLayout();
            pnlOrtalamaSure.SuspendLayout();
            pnlLiderlikTablosu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiderlik).BeginInit();
            pnlGrafik1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSeviyeDagilimi).BeginInit();
            pnlGrafik2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartBasariOrani).BeginInit();
            pnlSonOyunlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            pnlDosya.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUstBaslik
            // 
            pnlUstBaslik.Controls.Add(lblPanelAdi);
            pnlUstBaslik.Controls.Add(lblLogo);
            pnlUstBaslik.Location = new Point(0, 0);
            pnlUstBaslik.Name = "pnlUstBaslik";
            pnlUstBaslik.Size = new Size(1414, 75);
            pnlUstBaslik.TabIndex = 0;
            // 
            // lblPanelAdi
            // 
            lblPanelAdi.AutoSize = true;
            lblPanelAdi.ForeColor = Color.FromArgb(113, 134, 108);
            lblPanelAdi.Location = new Point(1224, 30);
            lblPanelAdi.Name = "lblPanelAdi";
            lblPanelAdi.Size = new Size(177, 32);
            lblPanelAdi.TabIndex = 1;
            lblPanelAdi.Text = "İstatistik  Paneli";
            lblPanelAdi.Click += lblPanelAdi_Click;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblLogo.ForeColor = Color.FromArgb(53, 75, 61);
            lblLogo.Location = new Point(31, 9);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(387, 59);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "SUDOKU MASTER";
            // 
            // lblIstatistiklerim
            // 
            lblIstatistiklerim.AutoSize = true;
            lblIstatistiklerim.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblIstatistiklerim.ForeColor = Color.FromArgb(53, 75, 61);
            lblIstatistiklerim.Location = new Point(31, 78);
            lblIstatistiklerim.Name = "lblIstatistiklerim";
            lblIstatistiklerim.Size = new Size(262, 50);
            lblIstatistiklerim.TabIndex = 1;
            lblIstatistiklerim.Text = "İstatistiklerim";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.ForeColor = Color.FromArgb(129, 134, 117);
            lblAltBaslik.Location = new Point(31, 118);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(460, 32);
            lblAltBaslik.TabIndex = 2;
            lblAltBaslik.Text = "Oyun performansını ve gelişimini takip et.";
            // 
            // pnlToplamOyun
            // 
            pnlToplamOyun.BackColor = Color.FromArgb(250, 249, 241);
            pnlToplamOyun.Controls.Add(lblToplamOyunBaslik);
            pnlToplamOyun.Controls.Add(lblToplamOyun);
            pnlToplamOyun.Location = new Point(25, 153);
            pnlToplamOyun.Name = "pnlToplamOyun";
            pnlToplamOyun.Size = new Size(285, 105);
            pnlToplamOyun.TabIndex = 3;
            // 
            // lblToplamOyunBaslik
            // 
            lblToplamOyunBaslik.AutoSize = true;
            lblToplamOyunBaslik.ForeColor = Color.FromArgb(113, 134, 108);
            lblToplamOyunBaslik.Location = new Point(25, 55);
            lblToplamOyunBaslik.Name = "lblToplamOyunBaslik";
            lblToplamOyunBaslik.Size = new Size(177, 32);
            lblToplamOyunBaslik.TabIndex = 1;
            lblToplamOyunBaslik.Text = "TOPLAM OYUN";
            // 
            // lblToplamOyun
            // 
            lblToplamOyun.AutoSize = true;
            lblToplamOyun.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamOyun.ForeColor = Color.FromArgb(53, 75, 61);
            lblToplamOyun.Location = new Point(25, 15);
            lblToplamOyun.Name = "lblToplamOyun";
            lblToplamOyun.Size = new Size(43, 50);
            lblToplamOyun.TabIndex = 0;
            lblToplamOyun.Text = "0";
            // 
            // pnlToplamPuan
            // 
            pnlToplamPuan.BackColor = Color.FromArgb(250, 249, 241);
            pnlToplamPuan.Controls.Add(lblToplamPuanBaslik);
            pnlToplamPuan.Controls.Add(lblToplamPuan);
            pnlToplamPuan.Location = new Point(748, 154);
            pnlToplamPuan.Name = "pnlToplamPuan";
            pnlToplamPuan.Size = new Size(285, 105);
            pnlToplamPuan.TabIndex = 4;
            // 
            // lblToplamPuanBaslik
            // 
            lblToplamPuanBaslik.AutoSize = true;
            lblToplamPuanBaslik.ForeColor = Color.FromArgb(113, 134, 108);
            lblToplamPuanBaslik.Location = new Point(25, 55);
            lblToplamPuanBaslik.Name = "lblToplamPuanBaslik";
            lblToplamPuanBaslik.Size = new Size(174, 32);
            lblToplamPuanBaslik.TabIndex = 1;
            lblToplamPuanBaslik.Text = "TOPLAM PUAN";
            // 
            // lblToplamPuan
            // 
            lblToplamPuan.AutoSize = true;
            lblToplamPuan.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamPuan.ForeColor = Color.FromArgb(53, 75, 61);
            lblToplamPuan.Location = new Point(25, 15);
            lblToplamPuan.Name = "lblToplamPuan";
            lblToplamPuan.Size = new Size(43, 50);
            lblToplamPuan.TabIndex = 0;
            lblToplamPuan.Text = "0";
            lblToplamPuan.Click += lblToplamPuan_Click;
            // 
            // pnlBasariOrani
            // 
            pnlBasariOrani.BackColor = Color.FromArgb(250, 249, 241);
            pnlBasariOrani.Controls.Add(lblBasariBaslik);
            pnlBasariOrani.Controls.Add(lblBasariOrani);
            pnlBasariOrani.Location = new Point(375, 153);
            pnlBasariOrani.Name = "pnlBasariOrani";
            pnlBasariOrani.Size = new Size(285, 105);
            pnlBasariOrani.TabIndex = 5;
            // 
            // lblBasariBaslik
            // 
            lblBasariBaslik.AutoSize = true;
            lblBasariBaslik.ForeColor = Color.FromArgb(113, 134, 108);
            lblBasariBaslik.Location = new Point(25, 55);
            lblBasariBaslik.Name = "lblBasariBaslik";
            lblBasariBaslik.Size = new Size(169, 32);
            lblBasariBaslik.TabIndex = 1;
            lblBasariBaslik.Text = "BAŞARI ORANI";
            // 
            // lblBasariOrani
            // 
            lblBasariOrani.AutoSize = true;
            lblBasariOrani.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBasariOrani.ForeColor = Color.FromArgb(53, 75, 61);
            lblBasariOrani.Location = new Point(25, 15);
            lblBasariOrani.Name = "lblBasariOrani";
            lblBasariOrani.Size = new Size(75, 50);
            lblBasariOrani.TabIndex = 0;
            lblBasariOrani.Text = "%0";
            // 
            // pnlOrtalamaSure
            // 
            pnlOrtalamaSure.BackColor = Color.FromArgb(250, 249, 241);
            pnlOrtalamaSure.Controls.Add(lblSureBaslik);
            pnlOrtalamaSure.Controls.Add(lblOrtalamaSure);
            pnlOrtalamaSure.Location = new Point(1094, 153);
            pnlOrtalamaSure.Name = "pnlOrtalamaSure";
            pnlOrtalamaSure.Size = new Size(285, 105);
            pnlOrtalamaSure.TabIndex = 6;
            // 
            // lblSureBaslik
            // 
            lblSureBaslik.AutoSize = true;
            lblSureBaslik.ForeColor = Color.FromArgb(113, 134, 108);
            lblSureBaslik.Location = new Point(25, 55);
            lblSureBaslik.Name = "lblSureBaslik";
            lblSureBaslik.Size = new Size(197, 32);
            lblSureBaslik.TabIndex = 1;
            lblSureBaslik.Text = "ORTALAMA SÜRE";
            // 
            // lblOrtalamaSure
            // 
            lblOrtalamaSure.AutoSize = true;
            lblOrtalamaSure.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOrtalamaSure.ForeColor = Color.FromArgb(53, 75, 61);
            lblOrtalamaSure.Location = new Point(25, 15);
            lblOrtalamaSure.Name = "lblOrtalamaSure";
            lblOrtalamaSure.Size = new Size(97, 50);
            lblOrtalamaSure.TabIndex = 0;
            lblOrtalamaSure.Text = "0 dk";
            // 
            // pnlLiderlikTablosu
            // 
            pnlLiderlikTablosu.BackColor = Color.FromArgb(113, 134, 108);
            pnlLiderlikTablosu.BorderStyle = BorderStyle.FixedSingle;
            pnlLiderlikTablosu.Controls.Add(dgvLiderlik);
            pnlLiderlikTablosu.Controls.Add(lblLiderlikAciklama);
            pnlLiderlikTablosu.Controls.Add(lblLiderlikBaslik);
            pnlLiderlikTablosu.ForeColor = Color.White;
            pnlLiderlikTablosu.Location = new Point(25, 264);
            pnlLiderlikTablosu.Name = "pnlLiderlikTablosu";
            pnlLiderlikTablosu.Size = new Size(700, 260);
            pnlLiderlikTablosu.TabIndex = 7;
            // 
            // dgvLiderlik
            // 
            dgvLiderlik.AllowUserToAddRows = false;
            dgvLiderlik.AllowUserToResizeRows = false;
            dgvLiderlik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLiderlik.BackgroundColor = Color.FromArgb(250, 249, 241);
            dgvLiderlik.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(113, 134, 108);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvLiderlik.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvLiderlik.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(250, 249, 241);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(181, 196, 170);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(53, 75, 61);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvLiderlik.DefaultCellStyle = dataGridViewCellStyle4;
            dgvLiderlik.EnableHeadersVisualStyles = false;
            dgvLiderlik.GridColor = Color.FromArgb(217, 220, 204);
            dgvLiderlik.Location = new Point(20, 80);
            dgvLiderlik.Name = "dgvLiderlik";
            dgvLiderlik.ReadOnly = true;
            dgvLiderlik.RowHeadersVisible = false;
            dgvLiderlik.RowHeadersWidth = 82;
            dgvLiderlik.RowTemplate.Height = 45;
            dgvLiderlik.Size = new Size(658, 155);
            dgvLiderlik.TabIndex = 2;
            // 
            // lblLiderlikAciklama
            // 
            lblLiderlikAciklama.AutoSize = true;
            lblLiderlikAciklama.ForeColor = Color.FromArgb(230, 235, 221);
            lblLiderlikAciklama.Location = new Point(20, 45);
            lblLiderlikAciklama.Name = "lblLiderlikAciklama";
            lblLiderlikAciklama.Size = new Size(327, 32);
            lblLiderlikAciklama.TabIndex = 1;
            lblLiderlikAciklama.Text = "En başarılı Sudoku oyuncuları";
            // 
            // lblLiderlikBaslik
            // 
            lblLiderlikBaslik.AutoSize = true;
            lblLiderlikBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblLiderlikBaslik.Location = new Point(15, 0);
            lblLiderlikBaslik.Name = "lblLiderlikBaslik";
            lblLiderlikBaslik.Size = new Size(305, 45);
            lblLiderlikBaslik.TabIndex = 0;
            lblLiderlikBaslik.Text = "LİDERLİK TABLOSU";
            // 
            // pnlGrafik1
            // 
            pnlGrafik1.BackColor = Color.FromArgb(250, 249, 241);
            pnlGrafik1.BorderStyle = BorderStyle.FixedSingle;
            pnlGrafik1.Controls.Add(chartSeviyeDagilimi);
            pnlGrafik1.Controls.Add(lblGrafikBaslik);
            pnlGrafik1.Location = new Point(25, 530);
            pnlGrafik1.Name = "pnlGrafik1";
            pnlGrafik1.Size = new Size(700, 278);
            pnlGrafik1.TabIndex = 8;
            // 
            // chartSeviyeDagilimi
            // 
            chartArea3.Name = "ChartArea1";
            chartSeviyeDagilimi.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chartSeviyeDagilimi.Legends.Add(legend3);
            chartSeviyeDagilimi.Location = new Point(3, 45);
            chartSeviyeDagilimi.Name = "chartSeviyeDagilimi";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartSeviyeDagilimi.Series.Add(series3);
            chartSeviyeDagilimi.Size = new Size(692, 228);
            chartSeviyeDagilimi.TabIndex = 1;
            chartSeviyeDagilimi.Text = "chart1";
            // 
            // lblGrafikBaslik
            // 
            lblGrafikBaslik.AutoSize = true;
            lblGrafikBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGrafikBaslik.ForeColor = Color.FromArgb(53, 75, 61);
            lblGrafikBaslik.Location = new Point(15, 10);
            lblGrafikBaslik.Name = "lblGrafikBaslik";
            lblGrafikBaslik.Size = new Size(339, 32);
            lblGrafikBaslik.TabIndex = 0;
            lblGrafikBaslik.Text = "SEVİYELERE GÖRE OYUNLAR";
            // 
            // pnlGrafik2
            // 
            pnlGrafik2.BackColor = Color.FromArgb(250, 249, 241);
            pnlGrafik2.BorderStyle = BorderStyle.FixedSingle;
            pnlGrafik2.Controls.Add(chartBasariOrani);
            pnlGrafik2.Controls.Add(lblGrafik2Baslik);
            pnlGrafik2.Location = new Point(748, 530);
            pnlGrafik2.Name = "pnlGrafik2";
            pnlGrafik2.Size = new Size(635, 278);
            pnlGrafik2.TabIndex = 9;
            // 
            // chartBasariOrani
            // 
            chartBasariOrani.BackColor = Color.FromArgb(250, 249, 241);
            chartBasariOrani.BorderlineColor = Color.FromArgb(217, 220, 204);
            chartBasariOrani.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea4.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
            chartArea4.Name = "ChartArea1";
            chartBasariOrani.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            chartBasariOrani.Legends.Add(legend4);
            chartBasariOrani.Location = new Point(7, 45);
            chartBasariOrani.Name = "chartBasariOrani";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            chartBasariOrani.Series.Add(series4);
            chartBasariOrani.Size = new Size(623, 228);
            chartBasariOrani.TabIndex = 1;
            chartBasariOrani.Text = "chart1";
            // 
            // lblGrafik2Baslik
            // 
            lblGrafik2Baslik.AutoSize = true;
            lblGrafik2Baslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblGrafik2Baslik.ForeColor = Color.FromArgb(53, 75, 61);
            lblGrafik2Baslik.Location = new Point(15, 10);
            lblGrafik2Baslik.Name = "lblGrafik2Baslik";
            lblGrafik2Baslik.Size = new Size(185, 32);
            lblGrafik2Baslik.TabIndex = 0;
            lblGrafik2Baslik.Text = "BAŞARI ORANI";
            // 
            // pnlSonOyunlar
            // 
            pnlSonOyunlar.BackColor = Color.FromArgb(250, 249, 241);
            pnlSonOyunlar.BorderStyle = BorderStyle.FixedSingle;
            pnlSonOyunlar.Controls.Add(dgvGecmis);
            pnlSonOyunlar.Controls.Add(lblSonOyunlarBaslik);
            pnlSonOyunlar.Location = new Point(748, 265);
            pnlSonOyunlar.Name = "pnlSonOyunlar";
            pnlSonOyunlar.Size = new Size(635, 259);
            pnlSonOyunlar.TabIndex = 10;
            // 
            // dgvGecmis
            // 
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.BackgroundColor = Color.FromArgb(250, 249, 241);
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Location = new Point(5, 45);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.RowHeadersWidth = 82;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.Size = new Size(625, 189);
            dgvGecmis.TabIndex = 1;
            // 
            // lblSonOyunlarBaslik
            // 
            lblSonOyunlarBaslik.AutoSize = true;
            lblSonOyunlarBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSonOyunlarBaslik.ForeColor = Color.FromArgb(53, 75, 61);
            lblSonOyunlarBaslik.Location = new Point(15, 10);
            lblSonOyunlarBaslik.Name = "lblSonOyunlarBaslik";
            lblSonOyunlarBaslik.Size = new Size(217, 32);
            lblSonOyunlarBaslik.TabIndex = 0;
            lblSonOyunlarBaslik.Text = "SON OYUNLARIM";
            // 
            // pnlDosya
            // 
            pnlDosya.BackColor = Color.FromArgb(250, 249, 241);
            pnlDosya.BorderStyle = BorderStyle.FixedSingle;
            pnlDosya.Controls.Add(btnMenu);
            pnlDosya.Controls.Add(btnTXT);
            pnlDosya.Controls.Add(btnCSV);
            pnlDosya.Controls.Add(lblDosyaBaslik);
            pnlDosya.Location = new Point(25, 814);
            pnlDosya.Name = "pnlDosya";
            pnlDosya.Size = new Size(1358, 132);
            pnlDosya.TabIndex = 11;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.FromArgb(52, 70, 56);
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMenu.ForeColor = Color.FromArgb(218, 215, 197);
            btnMenu.Location = new Point(931, 60);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(389, 46);
            btnMenu.TabIndex = 3;
            btnMenu.Text = "Ana Menüye Dön";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // btnTXT
            // 
            btnTXT.BackColor = Color.FromArgb(218, 215, 197);
            btnTXT.FlatAppearance.BorderSize = 0;
            btnTXT.FlatStyle = FlatStyle.Flat;
            btnTXT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnTXT.ForeColor = Color.FromArgb(52, 70, 56);
            btnTXT.Location = new Point(488, 60);
            btnTXT.Name = "btnTXT";
            btnTXT.Size = new Size(387, 46);
            btnTXT.TabIndex = 2;
            btnTXT.Text = "TXT Olarak Kaydet";
            btnTXT.UseVisualStyleBackColor = false;
            btnTXT.Click += btnTXT_Click;
            // 
            // btnCSV
            // 
            btnCSV.BackColor = Color.FromArgb(163, 177, 138);
            btnCSV.FlatAppearance.BorderSize = 0;
            btnCSV.FlatStyle = FlatStyle.Flat;
            btnCSV.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCSV.ForeColor = Color.FromArgb(52, 70, 56);
            btnCSV.Location = new Point(15, 60);
            btnCSV.Name = "btnCSV";
            btnCSV.Size = new Size(385, 46);
            btnCSV.TabIndex = 1;
            btnCSV.Text = "Excel/CSV Olarak Kaydet";
            btnCSV.UseVisualStyleBackColor = false;
            btnCSV.Click += btnCSV_Click;
            // 
            // lblDosyaBaslik
            // 
            lblDosyaBaslik.AutoSize = true;
            lblDosyaBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDosyaBaslik.ForeColor = Color.FromArgb(53, 75, 61);
            lblDosyaBaslik.Location = new Point(15, 10);
            lblDosyaBaslik.Name = "lblDosyaBaslik";
            lblDosyaBaslik.Size = new Size(218, 32);
            lblDosyaBaslik.TabIndex = 0;
            lblDosyaBaslik.Text = "DOSYA İŞLEMLERİ";
            // 
            // IstatistikForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 235, 221);
            ClientSize = new Size(1413, 977);
            Controls.Add(pnlDosya);
            Controls.Add(pnlSonOyunlar);
            Controls.Add(pnlGrafik2);
            Controls.Add(pnlGrafik1);
            Controls.Add(pnlLiderlikTablosu);
            Controls.Add(pnlOrtalamaSure);
            Controls.Add(pnlBasariOrani);
            Controls.Add(pnlToplamPuan);
            Controls.Add(pnlToplamOyun);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblIstatistiklerim);
            Controls.Add(pnlUstBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "IstatistikForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sudoku Master-İstatistikler";
            pnlUstBaslik.ResumeLayout(false);
            pnlUstBaslik.PerformLayout();
            pnlToplamOyun.ResumeLayout(false);
            pnlToplamOyun.PerformLayout();
            pnlToplamPuan.ResumeLayout(false);
            pnlToplamPuan.PerformLayout();
            pnlBasariOrani.ResumeLayout(false);
            pnlBasariOrani.PerformLayout();
            pnlOrtalamaSure.ResumeLayout(false);
            pnlOrtalamaSure.PerformLayout();
            pnlLiderlikTablosu.ResumeLayout(false);
            pnlLiderlikTablosu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiderlik).EndInit();
            pnlGrafik1.ResumeLayout(false);
            pnlGrafik1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartSeviyeDagilimi).EndInit();
            pnlGrafik2.ResumeLayout(false);
            pnlGrafik2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartBasariOrani).EndInit();
            pnlSonOyunlar.ResumeLayout(false);
            pnlSonOyunlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            pnlDosya.ResumeLayout(false);
            pnlDosya.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUstBaslik;
        private Label lblPanelAdi;
        private Label lblLogo;
        private Label lblIstatistiklerim;
        private Label lblAltBaslik;
        private Panel pnlToplamOyun;
        private Panel pnlToplamPuan;
        private Panel pnlBasariOrani;
        private Panel pnlOrtalamaSure;
        private Label lblToplamOyun;
        private Label lblToplamOyunBaslik;
        private Label lblToplamPuanBaslik;
        private Label lblToplamPuan;
        private Label lblBasariBaslik;
        private Label lblBasariOrani;
        private Label lblSureBaslik;
        private Label lblOrtalamaSure;
        private Panel pnlLiderlikTablosu;
        private Label lblLiderlikBaslik;
        private Label lblLiderlikAciklama;
        private DataGridView dgvLiderlikTablosu;
        private DataGridViewTextBoxColumn Sira;
        private DataGridViewTextBoxColumn OyuncuAdi;
        private DataGridViewTextBoxColumn ToplamPuan;
        private Panel pnlGrafik1;
        private Panel pnlGrafik2;
        private Label lblGrafikBaslik;
        private Label lblGrafik2Baslik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBasariOrani;
        private Panel pnlSonOyunlar;
        private Label lblSonOyunlarBaslik;
        private DataGridView dgvGecmis;
        private DataGridView dgvLiderlik;
        private Panel pnlDosya;
        private Button btnMenu;
        private Button btnTXT;
        private Button btnCSV;
        private Label lblDosyaBaslik;
        private DataGridViewTextBoxColumn Seviye;
        private DataGridViewTextBoxColumn Puan;
        private DataGridViewTextBoxColumn Sure;
        private DataGridViewTextBoxColumn Tarih;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSeviyeDagilimi;
    }
}