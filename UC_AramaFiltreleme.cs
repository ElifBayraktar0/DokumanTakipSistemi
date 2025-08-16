using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace DokumanTakipSistemi
{
    public partial class UC_AramaFiltreleme : UserControl
    {
        public UC_AramaFiltreleme()
        {
            InitializeComponent();
           this.Load += UC_AramaFiltreleme_Load;
        }

        private void UC_AramaFiltreleme_Load(object sender, System.EventArgs e)
        {
            DBHelper.BaglantiyiTemizle();

            // Yükleyen kullanıcı listesini doldur
            string sql = "SELECT Id, KullaniciAdi FROM Kullanici";
            SqlDataAdapter da = new SqlDataAdapter(sql, DBHelper.conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbYukleyenler.DataSource = dt;
            cmbYukleyenler.DisplayMember = "KullaniciAdi";
            cmbYukleyenler.ValueMember = "Id";
            cmbYukleyenler.SelectedIndex = -1; // Başlangıçta boş gelsin
        }

        private void btnAra_Click(object sender, System.EventArgs e)
        {
            DBHelper.BaglantiyiTemizle();

            int kullaniciId = Program.GirisYapanKullaniciId; // Giriş yapan kullanıcı
            string dosyaAdi = txtDosyaAra.Text.Trim();

            string query = @"
            SELECT v.Id AS VersiyonID, 
            d.DokumanAdi AS Dokuman, 
            v.VersiyonNo AS Versiyon, 
            v.DosyaYolu AS DosyaYolu, 
            v.YüklemeTarihi AS YuklemeTarihi, 
            k.KullaniciAdi AS Yukleyen
            FROM Versiyon v
            INNER JOIN Dokuman d ON v.DokumanId = d.Id
            INNER JOIN Yetki y ON d.Id = y.DokumanId
            INNER JOIN Kullanici k ON d.YukleyenId = k.Id
            WHERE y.KullaniciId = @kid";

            SqlCommand cmd = new SqlCommand();
            cmd.Parameters.AddWithValue("@kid", kullaniciId);

            // Doküman adına göre filtre
            if (!string.IsNullOrEmpty(dosyaAdi))
            {
                query += " AND d.DokumanAdi LIKE @adi";
                cmd.Parameters.AddWithValue("@adi", "%" + dosyaAdi + "%");
            }

            // Yükleyen kullanıcıya göre filtre
            if (cmbYukleyenler.SelectedIndex != -1)
            {
                query += " AND d.YukleyenId = @yukleyen";
                cmd.Parameters.AddWithValue("@yukleyen", cmbYukleyenler.SelectedValue);
            }

            // Tarih aralığı filtresi
            if (dtBaslangic.Checked)
            {
                query += " AND v.YüklemeTarihi >= @bas";
                cmd.Parameters.AddWithValue("@bas", dtBaslangic.Value.Date);
            }

            if (dtBitis.Checked)
            {
                query += " AND v.YüklemeTarihi <= @bit";
                cmd.Parameters.AddWithValue("@bit", dtBitis.Value.Date.AddDays(1));
            }

            cmd.CommandText = query;
            cmd.Connection = DBHelper.conn;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvVersiyonlar.DataSource = dt;
        }        
    }
}






