using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DokumanTakipSistemi
{
    public class DBHelper
    {
        public static SqlConnection conn = new SqlConnection(@"Server=ELIF;Database=DokumanTakipDB;Trusted_Connection=True;");


        public static void BaglantiyiTemizle()
        {
            if (conn.State == System.Data.ConnectionState.Open)
            {
                try
                {
                    // Reader açık mı diye kontrol et
                    using (SqlCommand cmd = new SqlCommand("SELECT 1", conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (!reader.IsClosed)
                            reader.Close();
                    }
                }
                catch
                {
                    // hata varsa sessiz geç
                }

                conn.Close(); // bağlantıyı kapat
            }
        }

        public static void LogYaz(int kullaniciId, string islem)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Log (KullaniciId, Islem) VALUES (@kid, @islem)", conn);
                cmd.Parameters.AddWithValue("@kid", kullaniciId);
                cmd.Parameters.AddWithValue("@islem", islem);

                if (conn.State != System.Data.ConnectionState.Open)
                    conn.Open();

                cmd.ExecuteNonQuery();

                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
            }
            catch
            {
                // log yazılamazsa bile hata vermesin
            }
        }
    }
}