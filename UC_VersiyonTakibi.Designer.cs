namespace DokumanTakipSistemi
{
    partial class UC_VersiyonTakibi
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
            this.btnIndir = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.cmbDokumanlar = new System.Windows.Forms.ComboBox();
            this.dgvVersiyonlar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiyonlar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnIndir
            // 
            this.btnIndir.BackColor = System.Drawing.Color.SteelBlue;
            this.btnIndir.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndir.Location = new System.Drawing.Point(551, 208);
            this.btnIndir.Name = "btnIndir";
            this.btnIndir.Size = new System.Drawing.Size(264, 38);
            this.btnIndir.TabIndex = 11;
            this.btnIndir.Text = "Seçilen Dosyayı Aç";
            this.btnIndir.UseVisualStyleBackColor = false;
            this.btnIndir.Click += new System.EventHandler(this.btnIndir_Click);
            // 
            // btnListele
            // 
            this.btnListele.BackColor = System.Drawing.Color.SteelBlue;
            this.btnListele.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListele.Location = new System.Drawing.Point(215, 209);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(264, 37);
            this.btnListele.TabIndex = 10;
            this.btnListele.Text = "Versiyonları Listele";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // cmbDokumanlar
            // 
            this.cmbDokumanlar.FormattingEnabled = true;
            this.cmbDokumanlar.IntegralHeight = false;
            this.cmbDokumanlar.ItemHeight = 13;
            this.cmbDokumanlar.Location = new System.Drawing.Point(445, 130);
            this.cmbDokumanlar.Name = "cmbDokumanlar";
            this.cmbDokumanlar.Size = new System.Drawing.Size(155, 21);
            this.cmbDokumanlar.TabIndex = 9;
            this.cmbDokumanlar.Text = "Dokuman Adını Listele";
            // 
            // dgvVersiyonlar
            // 
            this.dgvVersiyonlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVersiyonlar.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvVersiyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVersiyonlar.Location = new System.Drawing.Point(117, 282);
            this.dgvVersiyonlar.Name = "dgvVersiyonlar";
            this.dgvVersiyonlar.Size = new System.Drawing.Size(773, 222);
            this.dgvVersiyonlar.TabIndex = 8;
            // 
            // UC_VersiyonTakibi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnIndir);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.cmbDokumanlar);
            this.Controls.Add(this.dgvVersiyonlar);
            this.Name = "UC_VersiyonTakibi";
            this.Size = new System.Drawing.Size(983, 633);
            this.Load += new System.EventHandler(this.UC_VersiyonTakibi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiyonlar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnIndir;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.ComboBox cmbDokumanlar;
        private System.Windows.Forms.DataGridView dgvVersiyonlar;
    }
}
