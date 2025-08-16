namespace DokumanTakipSistemi
{
    partial class AdminForm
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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmbKullanicilar = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbDokumanlar = new System.Windows.Forms.ComboBox();
            this.btnYetkiVer = new System.Windows.Forms.Button();
            this.dgvLoglar = new System.Windows.Forms.DataGridView();
            this.btnLoglariGoster = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // cmbKullanicilar
            // 
            this.cmbKullanicilar.FormattingEnabled = true;
            this.cmbKullanicilar.Location = new System.Drawing.Point(284, 105);
            this.cmbKullanicilar.Name = "cmbKullanicilar";
            this.cmbKullanicilar.Size = new System.Drawing.Size(191, 21);
            this.cmbKullanicilar.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(83, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Kullanıcıları Listele:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(72, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Dokümanları Listele:";
            // 
            // cmbDokumanlar
            // 
            this.cmbDokumanlar.FormattingEnabled = true;
            this.cmbDokumanlar.Location = new System.Drawing.Point(284, 167);
            this.cmbDokumanlar.Name = "cmbDokumanlar";
            this.cmbDokumanlar.Size = new System.Drawing.Size(191, 21);
            this.cmbDokumanlar.TabIndex = 3;
            // 
            // btnYetkiVer
            // 
            this.btnYetkiVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYetkiVer.Location = new System.Drawing.Point(694, 315);
            this.btnYetkiVer.Name = "btnYetkiVer";
            this.btnYetkiVer.Size = new System.Drawing.Size(160, 43);
            this.btnYetkiVer.TabIndex = 5;
            this.btnYetkiVer.Text = "Yetki Ver";
            this.btnYetkiVer.UseVisualStyleBackColor = true;
            this.btnYetkiVer.Click += new System.EventHandler(this.btnYetkiVer_Click);
            // 
            // dgvLoglar
            // 
            this.dgvLoglar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoglar.Location = new System.Drawing.Point(42, 258);
            this.dgvLoglar.Name = "dgvLoglar";
            this.dgvLoglar.Size = new System.Drawing.Size(619, 236);
            this.dgvLoglar.TabIndex = 6;
            // 
            // btnLoglariGoster
            // 
            this.btnLoglariGoster.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLoglariGoster.Location = new System.Drawing.Point(694, 392);
            this.btnLoglariGoster.Name = "btnLoglariGoster";
            this.btnLoglariGoster.Size = new System.Drawing.Size(184, 43);
            this.btnLoglariGoster.TabIndex = 7;
            this.btnLoglariGoster.Text = "Logları Göster";
            this.btnLoglariGoster.UseVisualStyleBackColor = true;
            this.btnLoglariGoster.Click += new System.EventHandler(this.btnLoglariGoster_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 691);
            this.Controls.Add(this.btnLoglariGoster);
            this.Controls.Add(this.dgvLoglar);
            this.Controls.Add(this.btnYetkiVer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbDokumanlar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbKullanicilar);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminForm";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ComboBox cmbKullanicilar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDokumanlar;
        private System.Windows.Forms.Button btnYetkiVer;
        private System.Windows.Forms.DataGridView dgvLoglar;
        private System.Windows.Forms.Button btnLoglariGoster;
    }
}