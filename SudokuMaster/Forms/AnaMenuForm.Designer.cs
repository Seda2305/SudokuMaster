namespace SudokuMaster.Forms
{
    partial class AnaMenuForm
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
            pnlAnaMenu = new Panel();
            lblHosgeldin = new Label();
            btnCikis = new Button();
            btnIstatistikler = new Button();
            btnYeniOyun = new Button();
            lblBaslik = new Label();
            menuStrip1 = new MenuStrip();
            oyunToolStripMenuItem = new ToolStripMenuItem();
            yeniOyunToolStripMenuItem = new ToolStripMenuItem();
            istatistiklerToolStripMenuItem = new ToolStripMenuItem();
            çıkışToolStripMenuItem = new ToolStripMenuItem();
            yardımToolStripMenuItem = new ToolStripMenuItem();
            sudokuKurallarıToolStripMenuItem = new ToolStripMenuItem();
            hakkındaToolStripMenuItem = new ToolStripMenuItem();
            pnlAnaMenu.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlAnaMenu
            // 
            pnlAnaMenu.BackColor = Color.FromArgb(220, 229, 215);
            pnlAnaMenu.Controls.Add(lblHosgeldin);
            pnlAnaMenu.Controls.Add(btnCikis);
            pnlAnaMenu.Controls.Add(btnIstatistikler);
            pnlAnaMenu.Controls.Add(btnYeniOyun);
            pnlAnaMenu.Controls.Add(lblBaslik);
            pnlAnaMenu.Location = new Point(284, 12);
            pnlAnaMenu.Name = "pnlAnaMenu";
            pnlAnaMenu.Size = new Size(800, 680);
            pnlAnaMenu.TabIndex = 0;
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblHosgeldin.ForeColor = Color.FromArgb(83, 107, 85);
            lblHosgeldin.Location = new Point(50, 184);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(700, 50);
            lblHosgeldin.TabIndex = 5;
            lblHosgeldin.Text = "Hoş Geldin!";
            lblHosgeldin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(168, 185, 159);
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Georgia", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCikis.ForeColor = Color.FromArgb(64, 87, 70);
            btnCikis.Location = new Point(200, 487);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(400, 70);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "ÇIKIŞ";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // btnIstatistikler
            // 
            btnIstatistikler.BackColor = Color.FromArgb(168, 185, 159);
            btnIstatistikler.FlatAppearance.BorderSize = 0;
            btnIstatistikler.FlatStyle = FlatStyle.Flat;
            btnIstatistikler.Font = new Font("Georgia", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnIstatistikler.ForeColor = Color.FromArgb(64, 87, 70);
            btnIstatistikler.Location = new Point(200, 386);
            btnIstatistikler.Name = "btnIstatistikler";
            btnIstatistikler.Size = new Size(400, 70);
            btnIstatistikler.TabIndex = 2;
            btnIstatistikler.Text = "İSTATİSTİKLER";
            btnIstatistikler.UseVisualStyleBackColor = false;
            btnIstatistikler.Click += btnIstatistikler_Click;
            // 
            // btnYeniOyun
            // 
            btnYeniOyun.BackColor = Color.FromArgb(168, 185, 159);
            btnYeniOyun.FlatAppearance.BorderSize = 0;
            btnYeniOyun.FlatStyle = FlatStyle.Flat;
            btnYeniOyun.Font = new Font("Georgia", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYeniOyun.ForeColor = Color.FromArgb(64, 87, 70);
            btnYeniOyun.Location = new Point(200, 285);
            btnYeniOyun.Name = "btnYeniOyun";
            btnYeniOyun.Size = new Size(400, 70);
            btnYeniOyun.TabIndex = 1;
            btnYeniOyun.Text = "YENİ OYUN";
            btnYeniOyun.UseVisualStyleBackColor = false;
            btnYeniOyun.Click += btnYeniOyun_Click;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Georgia", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(64, 87, 70);
            lblBaslik.Location = new Point(50, 84);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(700, 75);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "SUDOKU MASTER";
            lblBaslik.TextAlign = ContentAlignment.TopCenter;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { oyunToolStripMenuItem, yardımToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1340, 40);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // oyunToolStripMenuItem
            // 
            oyunToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yeniOyunToolStripMenuItem, istatistiklerToolStripMenuItem, çıkışToolStripMenuItem });
            oyunToolStripMenuItem.Name = "oyunToolStripMenuItem";
            oyunToolStripMenuItem.Size = new Size(92, 36);
            oyunToolStripMenuItem.Text = "Oyun";
            // 
            // yeniOyunToolStripMenuItem
            // 
            yeniOyunToolStripMenuItem.Name = "yeniOyunToolStripMenuItem";
            yeniOyunToolStripMenuItem.Size = new Size(359, 44);
            yeniOyunToolStripMenuItem.Text = "Yeni Oyun";
            yeniOyunToolStripMenuItem.Click += yeniOyunToolStripMenuItem_Click;
            // 
            // istatistiklerToolStripMenuItem
            // 
            istatistiklerToolStripMenuItem.Name = "istatistiklerToolStripMenuItem";
            istatistiklerToolStripMenuItem.Size = new Size(359, 44);
            istatistiklerToolStripMenuItem.Text = "İstatistikler";
            istatistiklerToolStripMenuItem.Click += istatistiklerToolStripMenuItem_Click;
            // 
            // çıkışToolStripMenuItem
            // 
            çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            çıkışToolStripMenuItem.Size = new Size(359, 44);
            çıkışToolStripMenuItem.Text = "Çıkış";
            çıkışToolStripMenuItem.Click += çıkışToolStripMenuItem_Click;
            // 
            // yardımToolStripMenuItem
            // 
            yardımToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sudokuKurallarıToolStripMenuItem, hakkındaToolStripMenuItem });
            yardımToolStripMenuItem.Name = "yardımToolStripMenuItem";
            yardımToolStripMenuItem.Size = new Size(106, 36);
            yardımToolStripMenuItem.Text = "Yardım";
            // 
            // sudokuKurallarıToolStripMenuItem
            // 
            sudokuKurallarıToolStripMenuItem.Name = "sudokuKurallarıToolStripMenuItem";
            sudokuKurallarıToolStripMenuItem.Size = new Size(359, 44);
            sudokuKurallarıToolStripMenuItem.Text = "Sudoku Kuralları";
            sudokuKurallarıToolStripMenuItem.Click += sudokuKurallarıToolStripMenuItem_Click;
            // 
            // hakkındaToolStripMenuItem
            // 
            hakkındaToolStripMenuItem.Name = "hakkındaToolStripMenuItem";
            hakkındaToolStripMenuItem.Size = new Size(359, 44);
            hakkındaToolStripMenuItem.Text = "Hakkında";
            hakkındaToolStripMenuItem.Click += hakkındaToolStripMenuItem_Click;
            // 
            // AnaMenuForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 240, 230);
            ClientSize = new Size(1340, 697);
            Controls.Add(pnlAnaMenu);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "AnaMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sudoku Master-Ana Menü";
            Load += AnaMenuForm_Load;
            pnlAnaMenu.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlAnaMenu;
        private Button btnIstatistikler;
        private Button btnYeniOyun;
        private Label lblBaslik;
        private Button btnCikis;
        private Label lblHosgeldin;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem oyunToolStripMenuItem;
        private ToolStripMenuItem yeniOyunToolStripMenuItem;
        private ToolStripMenuItem istatistiklerToolStripMenuItem;
        private ToolStripMenuItem çıkışToolStripMenuItem;
        private ToolStripMenuItem yardımToolStripMenuItem;
        private ToolStripMenuItem sudokuKurallarıToolStripMenuItem;
        private ToolStripMenuItem hakkındaToolStripMenuItem;
    }
}