namespace DokumanTakipSistemi
{
    partial class UC_AramaFiltreleme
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAra = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dtBitis = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtBaslangic = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbYukleyenler = new System.Windows.Forms.ComboBox();
            this.txtDosyaAra = new System.Windows.Forms.TextBox();
            this.dgvVersiyonlar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiyonlar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAra.Location = new System.Drawing.Point(314, 285);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(249, 43);
            this.btnAra.TabIndex = 25;
            this.btnAra.Text = "Filtrelemeyi başlat";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(140, 215);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 25);
            this.label4.TabIndex = 24;
            this.label4.Text = "Bitiş tarihi";
            // 
            // dtBitis
            // 
            this.dtBitis.Location = new System.Drawing.Point(462, 220);
            this.dtBitis.Name = "dtBitis";
            this.dtBitis.Size = new System.Drawing.Size(200, 20);
            this.dtBitis.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(140, 169);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 25);
            this.label3.TabIndex = 22;
            this.label3.Text = "Başlangıç tarihi";
            // 
            // dtBaslangic
            // 
            this.dtBaslangic.Location = new System.Drawing.Point(462, 172);
            this.dtBaslangic.Name = "dtBaslangic";
            this.dtBaslangic.Size = new System.Drawing.Size(200, 20);
            this.dtBaslangic.TabIndex = 21;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(140, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(217, 25);
            this.label2.TabIndex = 20;
            this.label2.Text = "Yükleyen kullanıcıyı seç";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(140, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 25);
            this.label1.TabIndex = 19;
            this.label1.Text = "Dosya adına göre arama yap";
            // 
            // cmbYukleyenler
            // 
            this.cmbYukleyenler.FormattingEnabled = true;
            this.cmbYukleyenler.Location = new System.Drawing.Point(462, 129);
            this.cmbYukleyenler.Name = "cmbYukleyenler";
            this.cmbYukleyenler.Size = new System.Drawing.Size(200, 21);
            this.cmbYukleyenler.TabIndex = 18;
            // 
            // txtDosyaAra
            // 
            this.txtDosyaAra.Location = new System.Drawing.Point(462, 83);
            this.txtDosyaAra.Name = "txtDosyaAra";
            this.txtDosyaAra.Size = new System.Drawing.Size(200, 20);
            this.txtDosyaAra.TabIndex = 17;
            // 
            // dgvVersiyonlar
            // 
            this.dgvVersiyonlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVersiyonlar.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvVersiyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVersiyonlar.Location = new System.Drawing.Point(58, 357);
            this.dgvVersiyonlar.Name = "dgvVersiyonlar";
            this.dgvVersiyonlar.Size = new System.Drawing.Size(800, 243);
            this.dgvVersiyonlar.TabIndex = 26;
            // 
            // UC_AramaFiltreleme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvVersiyonlar);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtBitis);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtBaslangic);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbYukleyenler);
            this.Controls.Add(this.txtDosyaAra);
            this.Name = "UC_AramaFiltreleme";
            this.Size = new System.Drawing.Size(939, 703);
            this.Load += new System.EventHandler(this.UC_AramaFiltreleme_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiyonlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtBitis;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtBaslangic;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbYukleyenler;
        private System.Windows.Forms.TextBox txtDosyaAra;
        private System.Windows.Forms.DataGridView dgvVersiyonlar;
    }
}
