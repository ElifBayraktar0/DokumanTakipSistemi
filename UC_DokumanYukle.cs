using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DokumanTakipSistemi
{
    public partial class UC_DokumanYukle : UserControl
    {
        public UC_DokumanYukle()
        {
            InitializeComponent();
        }

        private void btnYukle_Click(object sender, EventArgs e)
        {
            string dosyaAdi = txtDosyaAdi.Text.Trim();
            string kaynakYol = lblSecilenDosya.Text;

            if (string.IsNullOrEmpty(dosyaAdi) || string.IsNullOrEmpty(kaynakYol))
            {
                MessageBox.Show("Dosya adı girin ve bir dosya seçin.");
                return;
            }

            string hedefKlasor = Application.StartupPath + @"\Dokumanlar\";
            string hedefDosyaYolu = hedefKlasor + dosyaAdi;

            if (!Directory.Exists(hedefKlasor))
                Directory.CreateDirectory(hedefKlasor);

            SqlCommand cmd = new SqlCommand("SELECT Id FROM Dokuman WHERE DokumanAdi=@adi", DBHelper.conn);
            cmd.Parameters.AddWithValue("@adi", dosyaAdi);

            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();
            object dokumanIdObj = cmd.ExecuteScalar();
            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();

            int versiyonNo = 1;
            int dokumanId = 0;

            if (dokumanIdObj == null)
            {
                SqlCommand insertCmd = new SqlCommand("INSERT INTO Dokuman (DokumanAdi, YukleyenId, YüklemeTarihi) VALUES (@ad, @uid, @tarih); SELECT SCOPE_IDENTITY();", DBHelper.conn);
                insertCmd.Parameters.AddWithValue("@ad", dosyaAdi);
                insertCmd.Parameters.AddWithValue("@uid", Program.GirisYapanKullaniciId);
                insertCmd.Parameters.AddWithValue("@tarih", DateTime.Now);

                if (DBHelper.conn.State != ConnectionState.Open)
                    DBHelper.conn.Open();
                dokumanId = Convert.ToInt32(insertCmd.ExecuteScalar());
                if (DBHelper.conn.State == ConnectionState.Open)
                    DBHelper.conn.Close();
            }
            else
            {
                dokumanId = Convert.ToInt32(dokumanIdObj);
                SqlCommand versiyonCmd = new SqlCommand("SELECT MAX(VersiyonNo) FROM Versiyon WHERE DokumanId=@did", DBHelper.conn);
                versiyonCmd.Parameters.AddWithValue("@did", dokumanId);

                if (DBHelper.conn.State != ConnectionState.Open)
                    DBHelper.conn.Open();
                object maxVersiyon = versiyonCmd.ExecuteScalar();
                if (DBHelper.conn.State == ConnectionState.Open)
                    DBHelper.conn.Close();

                versiyonNo = (maxVersiyon != DBNull.Value) ? Convert.ToInt32(maxVersiyon) + 1 : 1;
            }

            string uzanti = Path.GetExtension(kaynakYol);
            string versiyonluDosyaAdi = $"{dosyaAdi}_v{versiyonNo}{uzanti}";
            string kopyalanacakYol = Path.Combine(hedefKlasor, versiyonluDosyaAdi);

            File.Copy(kaynakYol, kopyalanacakYol, true);

            SqlCommand verCmd = new SqlCommand("INSERT INTO Versiyon (DokumanId, VersiyonNo, DosyaYolu, YüklemeTarihi) VALUES (@did, @vno, @yol, @tarih)", DBHelper.conn);
            verCmd.Parameters.AddWithValue("@did", dokumanId);
            verCmd.Parameters.AddWithValue("@vno", versiyonNo);
            verCmd.Parameters.AddWithValue("@yol", versiyonluDosyaAdi);
            verCmd.Parameters.AddWithValue("@tarih", DateTime.Now);

            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();
            verCmd.ExecuteNonQuery();
            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();

            DBHelper.LogYaz(Program.GirisYapanKullaniciId, $"Doküman yüklendi: {dosyaAdi}, Versiyon: v{versiyonNo}");
            MessageBox.Show($"Yükleme başarılı! Versiyon: v{versiyonNo}");
        }

        private void btnDosyaSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                lblSecilenDosya.Text = ofd.FileName;
            }
        }

        
    }
}
