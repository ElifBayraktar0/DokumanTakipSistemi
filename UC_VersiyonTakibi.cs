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
    public partial class UC_VersiyonTakibi : UserControl
    {
        public UC_VersiyonTakibi()
        {
            InitializeComponent();
            this.Load += UC_VersiyonTakibi_Load;
        }

        private void UC_VersiyonTakibi_Load(object sender, EventArgs e)
        {
            // 1. Dokümanları alacağız
            SqlCommand cmd = new SqlCommand("SELECT Id, DokumanAdi FROM Dokuman", DBHelper.conn);

            // 2. Bağlantıyı aç
            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();

            // 3. Sorguyu çalıştır
            SqlDataReader dr = cmd.ExecuteReader();

            // 4. Dokümanları geçici olarak tutmak için Dictionary
            Dictionary<int, string> dokumanlar = new Dictionary<int, string>();

            while (dr.Read())
            {
                int id = Convert.ToInt32(dr["Id"]);
                string ad = dr["DokumanAdi"].ToString();
                dokumanlar.Add(id, ad);  // örn: 3 → "Motor Dosyası"
            }

            dr.Close();
            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();

            // 5. ComboBox'a yükle
            cmbDokumanlar.DataSource = new BindingSource(dokumanlar, null);
            cmbDokumanlar.DisplayMember = "Value";  // ekranda görünen
            cmbDokumanlar.ValueMember = "Key";      // seçildiğinde alınan (ID)
          
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            if (cmbDokumanlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir doküman seçin.");
                return;
            }

            int dokumanId = ((KeyValuePair<int, string>)cmbDokumanlar.SelectedItem).Key;

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT VersiyonNo, DosyaYolu, YüklemeTarihi FROM Versiyon WHERE DokumanId = @did ORDER BY VersiyonNo DESC",
                DBHelper.conn);

            da.SelectCommand.Parameters.AddWithValue("@did", dokumanId);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvVersiyonlar.DataSource = dt;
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
    }
}
