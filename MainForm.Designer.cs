namespace DokumanTakipSistemi
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.girişToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kayıtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dokümanYükleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.versiyonTakibiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.erişimYetkilendirmeVeLoglamaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aramaVeFiltrelemeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.girişToolStripMenuItem,
            this.kayıtToolStripMenuItem,
            this.dokümanYükleToolStripMenuItem,
            this.versiyonTakibiToolStripMenuItem,
            this.erişimYetkilendirmeVeLoglamaToolStripMenuItem,
            this.aramaVeFiltrelemeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1109, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // girişToolStripMenuItem
            // 
            this.girişToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.girişToolStripMenuItem.Name = "girişToolStripMenuItem";
            this.girişToolStripMenuItem.Size = new System.Drawing.Size(51, 23);
            this.girişToolStripMenuItem.Text = "Giriş";
            this.girişToolStripMenuItem.Click += new System.EventHandler(this.girişToolStripMenuItem_Click);
            // 
            // kayıtToolStripMenuItem
            // 
            this.kayıtToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.kayıtToolStripMenuItem.Name = "kayıtToolStripMenuItem";
            this.kayıtToolStripMenuItem.Size = new System.Drawing.Size(55, 23);
            this.kayıtToolStripMenuItem.Text = "Kayıt";
            this.kayıtToolStripMenuItem.Click += new System.EventHandler(this.kayıtToolStripMenuItem_Click);
            // 
            // dokümanYükleToolStripMenuItem
            // 
            this.dokümanYükleToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dokümanYükleToolStripMenuItem.Name = "dokümanYükleToolStripMenuItem";
            this.dokümanYükleToolStripMenuItem.Size = new System.Drawing.Size(125, 23);
            this.dokümanYükleToolStripMenuItem.Text = "Doküman Yükle";
            this.dokümanYükleToolStripMenuItem.Click += new System.EventHandler(this.dokümanYükleToolStripMenuItem_Click);
            // 
            // versiyonTakibiToolStripMenuItem
            // 
            this.versiyonTakibiToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.versiyonTakibiToolStripMenuItem.Name = "versiyonTakibiToolStripMenuItem";
            this.versiyonTakibiToolStripMenuItem.Size = new System.Drawing.Size(122, 23);
            this.versiyonTakibiToolStripMenuItem.Text = "Versiyon Takibi";
            this.versiyonTakibiToolStripMenuItem.Click += new System.EventHandler(this.versiyonTakibiToolStripMenuItem_Click);
            // 
            // erişimYetkilendirmeVeLoglamaToolStripMenuItem
            // 
            this.erişimYetkilendirmeVeLoglamaToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.erişimYetkilendirmeVeLoglamaToolStripMenuItem.Name = "erişimYetkilendirmeVeLoglamaToolStripMenuItem";
            this.erişimYetkilendirmeVeLoglamaToolStripMenuItem.Size = new System.Drawing.Size(240, 23);
            this.erişimYetkilendirmeVeLoglamaToolStripMenuItem.Text = "Erişim Yetkilendirme ve Loglama";
            this.erişimYetkilendirmeVeLoglamaToolStripMenuItem.Click += new System.EventHandler(this.erişimYetkilendirmeVeLoglamaToolStripMenuItem_Click);
            // 
            // aramaVeFiltrelemeToolStripMenuItem
            // 
            this.aramaVeFiltrelemeToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.aramaVeFiltrelemeToolStripMenuItem.Name = "aramaVeFiltrelemeToolStripMenuItem";
            this.aramaVeFiltrelemeToolStripMenuItem.Size = new System.Drawing.Size(157, 23);
            this.aramaVeFiltrelemeToolStripMenuItem.Text = "Arama ve Filtreleme";
            this.aramaVeFiltrelemeToolStripMenuItem.Click += new System.EventHandler(this.aramaVeFiltrelemeToolStripMenuItem_Click);
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.Location = new System.Drawing.Point(13, 49);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(1084, 622);
            this.pnlIcerik.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1109, 717);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem girişToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kayıtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dokümanYükleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem versiyonTakibiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem erişimYetkilendirmeVeLoglamaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aramaVeFiltrelemeToolStripMenuItem;
        private System.Windows.Forms.Panel pnlIcerik;
    }
}