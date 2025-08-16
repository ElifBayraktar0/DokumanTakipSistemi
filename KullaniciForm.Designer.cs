namespace DokumanTakipSistemi
{
    partial class KullaniciForm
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
            this.txtDosyaAdi = new System.Windows.Forms.TextBox();
            this.btnDosyaSec = new System.Windows.Forms.Button();
            this.lblSecilenDosya = new System.Windows.Forms.Label();
            this.btnYukle = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.dgvVersiyonlar = new System.Windows.Forms.DataGridView();
            this.cmbDokumanlar = new System.Windows.Forms.ComboBox();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnIndir = new System.Windows.Forms.Button();
            this.txtDosyaAra = new System.Windows.Forms.TextBox();
            this.cmbYukleyenler = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtBaslangic = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtBitis = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAra = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiyonlar)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDosyaAdi
            // 
            this.txtDosyaAdi.Location = new System.Drawing.Point(23, 36);
            this.txtDosyaAdi.Name = "txtDosyaAdi";
            this.txtDosyaAdi.Size = new System.Drawing.Size(158, 20);
            this.txtDosyaAdi.TabIndex = 0;
            this.txtDosyaAdi.Text = "Doküman ismini elle gir";
            // 
            // btnDosyaSec
            // 
            this.btnDosyaSec.Location = new System.Drawing.Point(227, 36);
            this.btnDosyaSec.Name = "btnDosyaSec";
            this.btnDosyaSec.Size = new System.Drawing.Size(75, 23);
            this.btnDosyaSec.TabIndex = 1;
            this.btnDosyaSec.Text = "Dosya Seç";
            this.btnDosyaSec.UseVisualStyleBackColor = true;
            this.btnDosyaSec.Click += new System.EventHandler(this.btnDosyaSec_Click);
            // 
            // lblSecilenDosya
            // 
            this.lblSecilenDosya.AutoSize = true;
            this.lblSecilenDosya.Location = new System.Drawing.Point(68, 84);
            this.lblSecilenDosya.Name = "lblSecilenDosya";
            this.lblSecilenDosya.Size = new System.Drawing.Size(113, 13);
            this.lblSecilenDosya.TabIndex = 2;
            this.lblSecilenDosya.Text = "Seçilen Dosyanın Yolu";
            // 
            // btnYukle
            // 
            this.btnYukle.Location = new System.Drawing.Point(227, 79);
            this.btnYukle.Name = "btnYukle";
            this.btnYukle.Size = new System.Drawing.Size(75, 23);
            this.btnYukle.TabIndex = 3;
            this.btnYukle.Text = "Yükle";
            this.btnYukle.UseVisualStyleBackColor = true;
            this.btnYukle.Click += new System.EventHandler(this.btnYukle_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // dgvVersiyonlar
            // 
            this.dgvVersiyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVersiyonlar.Location = new System.Drawing.Point(227, 122);
            this.dgvVersiyonlar.Name = "dgvVersiyonlar";
            this.dgvVersiyonlar.Size = new System.Drawing.Size(421, 158);
            this.dgvVersiyonlar.TabIndex = 4;
            // 
            // cmbDokumanlar
            // 
            this.cmbDokumanlar.FormattingEnabled = true;
            this.cmbDokumanlar.Location = new System.Drawing.Point(26, 122);
            this.cmbDokumanlar.Name = "cmbDokumanlar";
            this.cmbDokumanlar.Size = new System.Drawing.Size(155, 21);
            this.cmbDokumanlar.TabIndex = 5;
            this.cmbDokumanlar.Text = "Dokuman Adını Listele";
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(43, 162);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(138, 23);
            this.btnListele.TabIndex = 6;
            this.btnListele.Text = "Versiyonları Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // btnIndir
            // 
            this.btnIndir.Location = new System.Drawing.Point(43, 205);
            this.btnIndir.Name = "btnIndir";
            this.btnIndir.Size = new System.Drawing.Size(138, 23);
            this.btnIndir.TabIndex = 7;
            this.btnIndir.Text = "Seçilen Dosyayı Aç";
            this.btnIndir.UseVisualStyleBackColor = true;
            this.btnIndir.Click += new System.EventHandler(this.btnIndir_Click);
            // 
            // txtDosyaAra
            // 
            this.txtDosyaAra.Location = new System.Drawing.Point(227, 318);
            this.txtDosyaAra.Name = "txtDosyaAra";
            this.txtDosyaAra.Size = new System.Drawing.Size(155, 20);
            this.txtDosyaAra.TabIndex = 8;
            // 
            // cmbYukleyenler
            // 
            this.cmbYukleyenler.FormattingEnabled = true;
            this.cmbYukleyenler.Location = new System.Drawing.Point(227, 356);
            this.cmbYukleyenler.Name = "cmbYukleyenler";
            this.cmbYukleyenler.Size = new System.Drawing.Size(155, 21);
            this.cmbYukleyenler.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 321);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Dosya adına göre arama yap";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(74, 359);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Yükleyen kullanıcıyı seç";
            // 
            // dtBaslangic
            // 
            this.dtBaslangic.Location = new System.Drawing.Point(227, 404);
            this.dtBaslangic.Name = "dtBaslangic";
            this.dtBaslangic.Size = new System.Drawing.Size(200, 20);
            this.dtBaslangic.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(115, 410);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Başlangıç tarihi";
            // 
            // dtBitis
            // 
            this.dtBitis.Location = new System.Drawing.Point(227, 445);
            this.dtBitis.Name = "dtBitis";
            this.dtBitis.Size = new System.Drawing.Size(200, 20);
            this.dtBitis.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(142, 451);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Bitiş tarihi";
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(227, 499);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(118, 23);
            this.btnAra.TabIndex = 16;
            this.btnAra.Text = "Filtrelemeyi başlat";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // KullaniciForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(968, 609);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtBitis);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtBaslangic);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbYukleyenler);
            this.Controls.Add(this.txtDosyaAra);
            this.Controls.Add(this.btnIndir);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.cmbDokumanlar);
            this.Controls.Add(this.dgvVersiyonlar);
            this.Controls.Add(this.btnYukle);
            this.Controls.Add(this.lblSecilenDosya);
            this.Controls.Add(this.btnDosyaSec);
            this.Controls.Add(this.txtDosyaAdi);
            this.Name = "KullaniciForm";
            this.Text = "KullaniciForm";
            this.Load += new System.EventHandler(this.KullaniciForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiyonlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDosyaAdi;
        private System.Windows.Forms.Button btnDosyaSec;
        private System.Windows.Forms.Label lblSecilenDosya;
        private System.Windows.Forms.Button btnYukle;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.DataGridView dgvVersiyonlar;
        private System.Windows.Forms.ComboBox cmbDokumanlar;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnIndir;
        private System.Windows.Forms.TextBox txtDosyaAra;
        private System.Windows.Forms.ComboBox cmbYukleyenler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtBaslangic;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtBitis;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAra;
    }
}