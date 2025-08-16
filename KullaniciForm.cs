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
    public partial class KullaniciForm : Form
    {
        public KullaniciForm()
        {
            InitializeComponent();
        }

        private void btnDosyaSec_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Yüklenecek dosyayı seç";
            openFileDialog1.Filter = "Tüm Dosyalar|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                lblSecilenDosya.Text = openFileDialog1.FileName;
            }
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

            // Hedef klasör ve dosya yolu
            string hedefKlasor = Application.StartupPath + @"\Dokumanlar\";
            string hedefDosyaYolu = hedefKlasor + dosyaAdi;

            if (!Directory.Exists(hedefKlasor))
                Directory.CreateDirectory(hedefKlasor);

            // Aynı isimde dosya var mı kontrol et (veritabanından)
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
                // Yeni doküman
                SqlCommand insertCmd = new SqlCommand("INSERT INTO Dokuman (DokumanAdi, YukleyenId, YüklemeTarihi) VALUES (@ad, @uid, @tarih); SELECT SCOPE_IDENTITY();", DBHelper.conn);
                insertCmd.Parameters.AddWithValue("@ad", dosyaAdi);
                insertCmd.Parameters.AddWithValue("@uid", 1); // şimdilik 1 (test); ileride giriş yapan kullanıcının ID'si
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

                // Daha önce varsa kaç versiyon var ona bak
                SqlCommand versiyonCmd = new SqlCommand("SELECT MAX(VersiyonNo) FROM Versiyon WHERE DokumanId=@did", DBHelper.conn);
                versiyonCmd.Parameters.AddWithValue("@did", dokumanId);

                if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();
                object maxVersiyon = versiyonCmd.ExecuteScalar();
                if (DBHelper.conn.State == ConnectionState.Open)
                    DBHelper.conn.Close();

                versiyonNo = (maxVersiyon != DBNull.Value) ? Convert.ToInt32(maxVersiyon) + 1 : 1;
            }

            // Dosyayı klasöre kopyala (yeni isimle)
            string uzanti = Path.GetExtension(kaynakYol);
            string versiyonluDosyaAdi = $"{dosyaAdi}_v{versiyonNo}{uzanti}";
            string kopyalanacakYol = Path.Combine(hedefKlasor, versiyonluDosyaAdi);

            File.Copy(kaynakYol, kopyalanacakYol, true);

            // Versiyon tablosuna ekle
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

            MessageBox.Show($"Yükleme başarılı! Versiyon: v{versiyonNo}");
            DBHelper.LogYaz(Program.GirisYapanKullaniciId, $"Doküman yüklendi: {dosyaAdi}, Versiyon: v{versiyonNo}");
        }
         
        private void KullaniciForm_Load(object sender, EventArgs e)
        {

            int kullaniciId = Program.GirisYapanKullaniciId;

            DBHelper.BaglantiyiTemizle(); // Açık reader ve bağlantıyı temizler
            SqlCommand cmd = new SqlCommand("SELECT Id, DokumanAdi FROM Dokuman", DBHelper.conn);

            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();

            SqlDataReader dr = cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);

            Dictionary<int, string> dokumanlar = new Dictionary<int, string>();

            while (dr.Read())
            {
                dokumanlar.Add(Convert.ToInt32(dr["Id"]), dr["DokumanAdi"].ToString());
            }

            dr.Close(); // bu aynı anda bağlantıyı da kapatır

            cmbDokumanlar.DataSource = new BindingSource(dokumanlar, null);
            cmbDokumanlar.DisplayMember = "Value";
            cmbDokumanlar.ValueMember = "Key";



            // Kullanıcı listesini getir
            SqlDataAdapter da = new SqlDataAdapter("SELECT Id, KullaniciAdi FROM Kullanici", DBHelper.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbYukleyenler.DataSource = dt;
            cmbYukleyenler.DisplayMember = "KullaniciAdi";
            cmbYukleyenler.ValueMember = "Id";
            cmbYukleyenler.SelectedIndex = -1; // seçili olmasın
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            if (cmbDokumanlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir doküman seçin.");
                return;
            }

            int dokumanId = ((KeyValuePair<int, string>)cmbDokumanlar.SelectedItem).Key;

            SqlDataAdapter da = new SqlDataAdapter("SELECT Id, VersiyonNo, DosyaYolu, YüklemeTarihi FROM Versiyon WHERE DokumanId = @did", DBHelper.conn);
            da.SelectCommand.Parameters.AddWithValue("@did", dokumanId);

            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvVersiyonlar.DataSource = dt;
            dgvVersiyonlar.Columns["Id"].Visible = false;

            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();
        }

        private void btnIndir_Click(object sender, EventArgs e)
        {
            if (dgvVersiyonlar.CurrentRow != null)
            {
                string dosyaAdi = dgvVersiyonlar.CurrentRow.Cells["DosyaYolu"].Value.ToString();
                string tamYol = Path.Combine(Application.StartupPath, "Dokumanlar", dosyaAdi);

                if (File.Exists(tamYol))
                {
                    System.Diagnostics.Process.Start(tamYol); // Dosyayı açar
                }
                else
                {
                    MessageBox.Show("Dosya bulunamadı.");
                }
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            int kullaniciId = Program.GirisYapanKullaniciId;
            string dosyaAdi = txtDosyaAra.Text.Trim();
            string yukleyenId = cmbYukleyenler.SelectedValue?.ToString();
            DateTime? baslangic = dtBaslangic.Value.Date;
            DateTime? bitis = dtBitis.Value.Date.AddDays(1); // dahil etmek için

            // SQL sorgusu dinamik hazırlanacak
            string query = @"
        SELECT v.Id, d.DokumanAdi, v.VersiyonNo, v.DosyaYolu, v.YüklemeTarihi, k.KullaniciAdi 
        FROM Versiyon v
        INNER JOIN Dokuman d ON v.DokumanId = d.Id
        INNER JOIN Yetki y ON d.Id = y.DokumanId
        INNER JOIN Kullanici k ON d.YukleyenId = k.Id
        WHERE y.KullaniciId = @kid";

            SqlCommand cmd = new SqlCommand();
            cmd.Parameters.AddWithValue("@kid", kullaniciId);

            if (!string.IsNullOrEmpty(dosyaAdi))
            {
                query += " AND d.DokumanAdi LIKE @adi";
                cmd.Parameters.AddWithValue("@adi", "%" + dosyaAdi + "%");
            }

            if (!string.IsNullOrEmpty(yukleyenId))
            {
                query += " AND d.YukleyenId = @yukleyen";
                cmd.Parameters.AddWithValue("@yukleyen", yukleyenId);
            }

            if (dtBaslangic.Checked && dtBitis.Checked)
            {
                query += " AND v.YüklemeTarihi BETWEEN @bas AND @bit";
                cmd.Parameters.AddWithValue("@bas", baslangic);
                cmd.Parameters.AddWithValue("@bit", bitis);
            }

            cmd.CommandText = query;
            cmd.Connection = DBHelper.conn;

            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvVersiyonlar.DataSource = dt;

            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();
        }
    }
}
