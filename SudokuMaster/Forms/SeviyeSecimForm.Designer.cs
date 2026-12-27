namespace SudokuMaster.Forms
{
    partial class SeviyeSecimForm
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
            label1 = new Label();
            lblLogo = new Label();
            lblBaslik = new Label();
            label4 = new Label();
            pnlKolay = new Panel();
            label2 = new Label();
            btnKolay = new Button();
            lblKolay = new Label();
            pnlOrta = new Panel();
            label3 = new Label();
            btnOrta = new Button();
            lblOrta = new Label();
            pnlZor = new Panel();
            label5 = new Label();
            btnZor = new Button();
            lblZor = new Label();
            btnBasla = new Button();
            button1 = new Button();
            pnlKolay.SuspendLayout();
            pnlOrta.SuspendLayout();
            pnlZor.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(621, 81);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Georgia", 22.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblLogo.ForeColor = Color.FromArgb(49, 92, 69);
            lblLogo.Location = new Point(365, 58);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(598, 67);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "SUDOKU MASTER";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(49, 92, 69);
            lblBaslik.Location = new Point(403, 144);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(513, 71);
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Zorluk Seviyeni Seç";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.FromArgb(100, 110, 95);
            label4.Location = new Point(403, 240);
            label4.Name = "label4";
            label4.Size = new Size(524, 40);
            label4.TabIndex = 3;
            label4.Text = "Sana uygun seviyeyi seç ve oyuna başla!";
            // 
            // pnlKolay
            // 
            pnlKolay.BackColor = Color.FromArgb(213, 224, 200);
            pnlKolay.Controls.Add(label2);
            pnlKolay.Controls.Add(btnKolay);
            pnlKolay.Controls.Add(lblKolay);
            pnlKolay.Location = new Point(77, 316);
            pnlKolay.Name = "pnlKolay";
            pnlKolay.Size = new Size(344, 200);
            pnlKolay.TabIndex = 4;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.FromArgb(70, 90, 61);
            label2.Location = new Point(20, 86);
            label2.Name = "label2";
            label2.Size = new Size(304, 39);
            label2.TabIndex = 2;
            label2.Text = "Hemen başla!";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnKolay
            // 
            btnKolay.BackColor = Color.FromArgb(185, 154, 123);
            btnKolay.FlatAppearance.BorderSize = 0;
            btnKolay.FlatStyle = FlatStyle.Flat;
            btnKolay.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKolay.ForeColor = Color.White;
            btnKolay.Location = new Point(20, 128);
            btnKolay.Name = "btnKolay";
            btnKolay.Size = new Size(304, 46);
            btnKolay.TabIndex = 1;
            btnKolay.Text = "SEÇ";
            btnKolay.UseVisualStyleBackColor = false;
            btnKolay.Click += btnKolay_Click;
            // 
            // lblKolay
            // 
            lblKolay.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKolay.ForeColor = Color.White;
            lblKolay.Location = new Point(20, 22);
            lblKolay.Name = "lblKolay";
            lblKolay.Size = new Size(304, 64);
            lblKolay.TabIndex = 0;
            lblKolay.Text = "KOLAY";
            lblKolay.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlOrta
            // 
            pnlOrta.BackColor = Color.FromArgb(232, 217, 185);
            pnlOrta.Controls.Add(label3);
            pnlOrta.Controls.Add(btnOrta);
            pnlOrta.Controls.Add(lblOrta);
            pnlOrta.Location = new Point(492, 316);
            pnlOrta.Name = "pnlOrta";
            pnlOrta.Size = new Size(344, 200);
            pnlOrta.TabIndex = 5;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.FromArgb(70, 90, 61);
            label3.Location = new Point(20, 86);
            label3.Name = "label3";
            label3.Size = new Size(304, 42);
            label3.TabIndex = 2;
            label3.Text = "Biraz düşün!";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnOrta
            // 
            btnOrta.BackColor = Color.FromArgb(185, 154, 123);
            btnOrta.FlatAppearance.BorderSize = 0;
            btnOrta.FlatStyle = FlatStyle.Flat;
            btnOrta.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnOrta.ForeColor = Color.White;
            btnOrta.Location = new Point(20, 131);
            btnOrta.Name = "btnOrta";
            btnOrta.Size = new Size(304, 46);
            btnOrta.TabIndex = 1;
            btnOrta.Text = "SEÇ";
            btnOrta.UseVisualStyleBackColor = false;
            btnOrta.Click += btnOrta_Click;
            // 
            // lblOrta
            // 
            lblOrta.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOrta.ForeColor = Color.White;
            lblOrta.Location = new Point(20, 22);
            lblOrta.Name = "lblOrta";
            lblOrta.Size = new Size(304, 64);
            lblOrta.TabIndex = 0;
            lblOrta.Text = "ORTA";
            lblOrta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlZor
            // 
            pnlZor.BackColor = Color.FromArgb(89, 102, 83);
            pnlZor.Controls.Add(label5);
            pnlZor.Controls.Add(btnZor);
            pnlZor.Controls.Add(lblZor);
            pnlZor.Location = new Point(904, 316);
            pnlZor.Name = "pnlZor";
            pnlZor.Size = new Size(344, 200);
            pnlZor.TabIndex = 6;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label5.ForeColor = Color.FromArgb(245, 238, 220);
            label5.Location = new Point(22, 86);
            label5.Name = "label5";
            label5.Size = new Size(304, 39);
            label5.TabIndex = 2;
            label5.Text = "Meydan oku!";
            label5.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnZor
            // 
            btnZor.BackColor = Color.FromArgb(185, 154, 123);
            btnZor.FlatAppearance.BorderSize = 0;
            btnZor.FlatStyle = FlatStyle.Flat;
            btnZor.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnZor.ForeColor = Color.White;
            btnZor.Location = new Point(22, 130);
            btnZor.Name = "btnZor";
            btnZor.Size = new Size(304, 46);
            btnZor.TabIndex = 1;
            btnZor.Text = "SEÇ";
            btnZor.UseVisualStyleBackColor = false;
            btnZor.Click += btnZor_Click;
            // 
            // lblZor
            // 
            lblZor.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblZor.ForeColor = Color.White;
            lblZor.Location = new Point(22, 22);
            lblZor.Name = "lblZor";
            lblZor.Size = new Size(304, 64);
            lblZor.TabIndex = 0;
            lblZor.Text = "ZOR";
            lblZor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBasla
            // 
            btnBasla.BackColor = Color.FromArgb(163, 177, 138);
            btnBasla.FlatAppearance.BorderSize = 0;
            btnBasla.FlatStyle = FlatStyle.Flat;
            btnBasla.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBasla.ForeColor = Color.White;
            btnBasla.Location = new Point(365, 546);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(598, 79);
            btnBasla.TabIndex = 7;
            btnBasla.Text = "OYUNA BAŞLA";
            btnBasla.UseVisualStyleBackColor = false;
            btnBasla.Click += btnBasla_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(233, 232, 220);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.FromArgb(52, 70, 56);
            button1.Location = new Point(365, 644);
            button1.Name = "button1";
            button1.Size = new Size(598, 46);
            button1.TabIndex = 8;
            button1.Text = "ANA MENÜYE DÖN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // SeviyeSecimForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 240, 230);
            ClientSize = new Size(1330, 702);
            Controls.Add(button1);
            Controls.Add(btnBasla);
            Controls.Add(pnlZor);
            Controls.Add(pnlOrta);
            Controls.Add(pnlKolay);
            Controls.Add(label4);
            Controls.Add(lblBaslik);
            Controls.Add(lblLogo);
            Controls.Add(label1);
            Name = "SeviyeSecimForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SeviyeSecimForm";
            Load += SeviyeSecimForm_Load;
            pnlKolay.ResumeLayout(false);
            pnlOrta.ResumeLayout(false);
            pnlZor.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblLogo;
        private Label lblBaslik;
        private Label label4;
        private Panel pnlKolay;
        private Panel pnlOrta;
        private Panel pnlZor;
        private Label lblKolay;
        private Label lblOrta;
        private Label lblZor;
        private Button btnKolay;
        private Button btnOrta;
        private Button btnZor;
        private Button btnBasla;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label5;
    }
}