using DokumanTakipSistemi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DokumanTakipSistemi
{
    public partial class UC_AdminPanel : UserControl
    {
        public UC_AdminPanel()
        {
            InitializeComponent();
            this.Load += UC_AdminPanel_Load;  // Yani "Form Yüklenince" kodları buradan çalıştır
        }

        private void UC_AdminPanel_Load(object sender, EventArgs e)
        {
            DBHelper.BaglantiyiTemizle();

            // Kullanıcıları getir
            using (SqlDataAdapter da1 = new SqlDataAdapter("SELECT Id, KullaniciAdi FROM Kullanici WHERE RolId = 2", DBHelper.conn))
            {
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                cmbKullanicilar.DataSource = dt1;
                cmbKullanicilar.DisplayMember = "KullaniciAdi";
                cmbKullanicilar.ValueMember = "Id";
            }

            // Dokümanları getir
            using (SqlDataAdapter da2 = new SqlDataAdapter("SELECT Id, DokumanAdi FROM Dokuman", DBHelper.conn))
            {
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                cmbDokumanlar.DataSource = dt2;
                cmbDokumanlar.DisplayMember = "DokumanAdi";
                cmbDokumanlar.ValueMember = "Id";
            }
        }

        private void btnYetkiVer_Click(object sender, EventArgs e)
        {
            int kullaniciId = Convert.ToInt32(cmbKullanicilar.SelectedValue);
            int dokumanId = Convert.ToInt32(cmbDokumanlar.SelectedValue);

            SqlCommand kontrolCmd = new SqlCommand("SELECT COUNT(*) FROM Yetki WHERE KullaniciId=@kid AND DokumanId=@did", DBHelper.conn);
            kontrolCmd.Parameters.AddWithValue("@kid", kullaniciId);
            kontrolCmd.Parameters.AddWithValue("@did", dokumanId);

            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();

            int sayi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

            if (sayi == 0)
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Yetki (KullaniciId, DokumanId) VALUES (@kid, @did)", DBHelper.conn);
                cmd.Parameters.AddWithValue("@kid", kullaniciId);
                cmd.Parameters.AddWithValue("@did", dokumanId);
                cmd.ExecuteNonQuery();

                string logMetni = $"Kullanıcı ID {kullaniciId} için Doküman ID {dokumanId} yetkisi verildi.";
                DBHelper.LogYaz(Program.GirisYapanKullaniciId, logMetni);

                MessageBox.Show("Yetki başarıyla verildi.");
            }
            else
            {
                MessageBox.Show("Bu kullanıcı zaten bu dokümana yetkili.");
            }

            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();
        }

       

        private void btnLoglariGoster_Click_1(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Buton tıklandı, sorgu başlatılıyor...");

                using (SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT l.Id, k.KullaniciAdi, l.Islem, l.Tarih
            FROM Log l
            INNER JOIN Kullanici k ON l.KullaniciId = k.Id
            ORDER BY l.Tarih DESC", DBHelper.conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    MessageBox.Show($"Toplam {dt.Rows.Count} satır bulundu.");

                    if (dt.Rows.Count > 0)
                    {
                        dgvLoglar.AutoGenerateColumns = true; // Otomatik sütun oluştur
                        dgvLoglar.DataSource = null; // Önce temizle
                        dgvLoglar.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("Hiç log kaydı bulunamadı.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            
        }

    }

}



