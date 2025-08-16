namespace DokumanTakipSistemi
{
    partial class UC_DokumanYukle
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
            this.btnYukle = new System.Windows.Forms.Button();
            this.lblSecilenDosya = new System.Windows.Forms.Label();
            this.btnDosyaSec = new System.Windows.Forms.Button();
            this.txtDosyaAdi = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnYukle
            // 
            this.btnYukle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnYukle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYukle.Location = new System.Drawing.Point(446, 307);
            this.btnYukle.Name = "btnYukle";
            this.btnYukle.Size = new System.Drawing.Size(219, 39);
            this.btnYukle.TabIndex = 7;
            this.btnYukle.Text = "Yükle";
            this.btnYukle.UseVisualStyleBackColor = false;
            this.btnYukle.Click += new System.EventHandler(this.btnYukle_Click);
            // 
            // lblSecilenDosya
            // 
            this.lblSecilenDosya.AutoSize = true;
            this.lblSecilenDosya.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSecilenDosya.Location = new System.Drawing.Point(117, 307);
            this.lblSecilenDosya.Name = "lblSecilenDosya";
            this.lblSecilenDosya.Size = new System.Drawing.Size(208, 25);
            this.lblSecilenDosya.TabIndex = 6;
            this.lblSecilenDosya.Text = "Seçilen Dosyanın Yolu";
            // 
            // btnDosyaSec
            // 
            this.btnDosyaSec.BackColor = System.Drawing.Color.SteelBlue;
            this.btnDosyaSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDosyaSec.Location = new System.Drawing.Point(446, 242);
            this.btnDosyaSec.Name = "btnDosyaSec";
            this.btnDosyaSec.Size = new System.Drawing.Size(219, 39);
            this.btnDosyaSec.TabIndex = 5;
            this.btnDosyaSec.Text = "Dosya Seç";
            this.btnDosyaSec.UseVisualStyleBackColor = false;
            this.btnDosyaSec.Click += new System.EventHandler(this.btnDosyaSec_Click);
            // 
            // txtDosyaAdi
            // 
            this.txtDosyaAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDosyaAdi.Location = new System.Drawing.Point(122, 242);
            this.txtDosyaAdi.Multiline = true;
            this.txtDosyaAdi.Name = "txtDosyaAdi";
            this.txtDosyaAdi.Size = new System.Drawing.Size(203, 39);
            this.txtDosyaAdi.TabIndex = 4;
            this.txtDosyaAdi.Text = "Doküman ismini yazınız";
            // 
            // UC_DokumanYukle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnYukle);
            this.Controls.Add(this.lblSecilenDosya);
            this.Controls.Add(this.btnDosyaSec);
            this.Controls.Add(this.txtDosyaAdi);
            this.Name = "UC_DokumanYukle";
            this.Size = new System.Drawing.Size(821, 560);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnYukle;
        private System.Windows.Forms.Label lblSecilenDosya;
        private System.Windows.Forms.Button btnDosyaSec;
        private System.Windows.Forms.TextBox txtDosyaAdi;
    }
}
