namespace DokumanTakipSistemi
{
    partial class UC_AdminPanel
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
            this.btnLoglariGoster = new System.Windows.Forms.Button();
            this.dgvLoglar = new System.Windows.Forms.DataGridView();
            this.btnYetkiVer = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbDokumanlar = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbKullanicilar = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoglariGoster
            // 
            this.btnLoglariGoster.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLoglariGoster.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLoglariGoster.Location = new System.Drawing.Point(534, 253);
            this.btnLoglariGoster.Name = "btnLoglariGoster";
            this.btnLoglariGoster.Size = new System.Drawing.Size(169, 46);
            this.btnLoglariGoster.TabIndex = 14;
            this.btnLoglariGoster.Text = "Logları Göster";
            this.btnLoglariGoster.UseVisualStyleBackColor = false;
            this.btnLoglariGoster.Click += new System.EventHandler(this.btnLoglariGoster_Click_1);
            // 
            // dgvLoglar
            // 
            this.dgvLoglar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoglar.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvLoglar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoglar.Location = new System.Drawing.Point(79, 342);
            this.dgvLoglar.Name = "dgvLoglar";
            this.dgvLoglar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLoglar.Size = new System.Drawing.Size(867, 266);
            this.dgvLoglar.TabIndex = 13;
            // 
            // btnYetkiVer
            // 
            this.btnYetkiVer.BackColor = System.Drawing.Color.SteelBlue;
            this.btnYetkiVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYetkiVer.Location = new System.Drawing.Point(336, 253);
            this.btnYetkiVer.Name = "btnYetkiVer";
            this.btnYetkiVer.Size = new System.Drawing.Size(169, 46);
            this.btnYetkiVer.TabIndex = 12;
            this.btnYetkiVer.Text = "Yetki Ver";
            this.btnYetkiVer.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(196, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 25);
            this.label2.TabIndex = 11;
            this.label2.Text = "Dokümanları Listele:";
            // 
            // cmbDokumanlar
            // 
            this.cmbDokumanlar.FormattingEnabled = true;
            this.cmbDokumanlar.Location = new System.Drawing.Point(406, 168);
            this.cmbDokumanlar.Name = "cmbDokumanlar";
            this.cmbDokumanlar.Size = new System.Drawing.Size(165, 21);
            this.cmbDokumanlar.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(196, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "Kullanıcıları Listele:";
            // 
            // cmbKullanicilar
            // 
            this.cmbKullanicilar.FormattingEnabled = true;
            this.cmbKullanicilar.Location = new System.Drawing.Point(406, 108);
            this.cmbKullanicilar.Name = "cmbKullanicilar";
            this.cmbKullanicilar.Size = new System.Drawing.Size(165, 21);
            this.cmbKullanicilar.TabIndex = 8;
            // 
            // UC_AdminPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnLoglariGoster);
            this.Controls.Add(this.dgvLoglar);
            this.Controls.Add(this.btnYetkiVer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbDokumanlar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbKullanicilar);
            this.Name = "UC_AdminPanel";
            this.Size = new System.Drawing.Size(1075, 778);
            this.Load += new System.EventHandler(this.UC_AdminPanel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoglariGoster;
        private System.Windows.Forms.DataGridView dgvLoglar;
        private System.Windows.Forms.Button btnYetkiVer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDokumanlar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbKullanicilar;
    }
}
