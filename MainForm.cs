using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DokumanTakipSistemi
{
    public partial class MainForm : Form
    {


        // Giriş durumu ve opsiyonel kullanıcı id
        public static bool GirisYapildi { get; private set; } = false;
        public static int GirisYapanKullaniciId { get; private set; } = -1;


        public MainForm()
        {
            InitializeComponent();

            // Başlangıçta giriş yapılmamış: menüleri devre dışı bırak
            GirisYapildi = false;
            GirisYapanKullaniciId = -1;
            UpdateMenuState();
            

        }




        // Menü butonlarının aktif/pasif olması burada kontrol edilir
        public void UpdateMenuState()
        {
            // Giriş menüsü her zaman açık kalsın
            girişToolStripMenuItem.Enabled = true;

            // Diğer tüm bölümler giriş yapılınca açılacak
           // kayıtToolStripMenuItem.Enabled = GirisYapildi;
          //  dokümanYükleToolStripMenuItem.Enabled = GirisYapildi;
            //versiyonTakibiToolStripMenuItem.Enabled = GirisYapildi;
           // erişimYetkilendirmeVeLoglamaToolStripMenuItem.Enabled = GirisYapildi;
          //  aramaVeFiltrelemeToolStripMenuItem.Enabled = GirisYapildi;

            erişimYetkilendirmeVeLoglamaToolStripMenuItem.Enabled = true;
            kayıtToolStripMenuItem.Enabled = true;
            dokümanYükleToolStripMenuItem.Enabled = true;
            versiyonTakibiToolStripMenuItem.Enabled = true;
            aramaVeFiltrelemeToolStripMenuItem.Enabled = true;
        }

        // Panel içine bir UserControl gösterme yardımcı metodu
        private void ShowUC(UserControl uc)
        {
            pnlIcerik.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(uc);
        }

        // Eğer giriş yapılmamışsa önce giriş UC'yi aç; giriş başarılı olursa istenen UC'yi göster.
        // requestedUc null ise sadece giriş ekranı gösterilir.
        private void EnsureLoggedInAndShow(UserControl requestedUc)
        {
            /*
            if (GirisYapildi)
            {
                if (requestedUc != null) ShowUC(requestedUc);
                return;
            }
            */

            // Burada tipi UC_Giris olarak kullan
            UC_Giris girisUc = new UC_Giris();
            girisUc.GirisBasarili += (s, e) =>
            {
                UpdateMenuState();
                if (requestedUc != null)
                    ShowUC(requestedUc);
            };

            ShowUC(girisUc);
        }


        public static void SetLoginState(int kullaniciId)
        {
            GirisYapildi = true;
            GirisYapanKullaniciId = kullaniciId;
        }


        private void girişToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Giriş ekranını her zaman aç
            ShowUC(new UC_Giris());
            UC_Giris girisUc = new UC_Giris();
            girisUc.GirisBasarili += (s, args) =>
            {
                UpdateMenuState();
                MessageBox.Show("Menüler aktif oldu.");
                // Giriş sonrası otomatik açmak istediğin UserControl varsa burada açabilirsin
            };

            pnlIcerik.Controls.Clear();
          //  UC_Giris uc = new UC_Giris();
            pnlIcerik.Controls.Add(girisUc);
            girisUc.Dock = DockStyle.Fill;
        }

        private void kayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Giriş yapılmadan erişim olmasın -> EnsureLoggedInAndShow
            // EnsureLoggedInAndShow(new UC_Kayit());
            if (!MainForm.GirisYapildi)
            {
                MessageBox.Show("Lütfen önce giriş yapınız.");
                return;
            }


            KayitForm kayitForm = new KayitForm();
            kayitForm.Show();
        }

        private void dokümanYükleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnsureLoggedInAndShow(new UC_DokumanYukle());

            pnlIcerik.Controls.Clear();
            UC_DokumanYukle uc = new UC_DokumanYukle();
            pnlIcerik.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void versiyonTakibiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnsureLoggedInAndShow(new UC_VersiyonTakibi());

            pnlIcerik.Controls.Clear();
            UC_VersiyonTakibi uc = new UC_VersiyonTakibi();
            pnlIcerik.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void erişimYetkilendirmeVeLoglamaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnsureLoggedInAndShow(new UC_AdminPanel());

            pnlIcerik.Controls.Clear();
            UC_AdminPanel uc = new UC_AdminPanel();
            pnlIcerik.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
        }

        private void aramaVeFiltrelemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnsureLoggedInAndShow(new UC_AramaFiltreleme());

            pnlIcerik.Controls.Clear();
            UC_AramaFiltreleme uc = new UC_AramaFiltreleme();
            pnlIcerik.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;
            
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            erişimYetkilendirmeVeLoglamaToolStripMenuItem.Enabled = false;
            kayıtToolStripMenuItem.Enabled = false;
            dokümanYükleToolStripMenuItem.Enabled = false;
            versiyonTakibiToolStripMenuItem.Enabled = false;
            aramaVeFiltrelemeToolStripMenuItem.Enabled = false;
        }
    }
}
