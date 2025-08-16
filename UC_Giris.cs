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
    public partial class UC_Giris : UserControl
    {
        public event EventHandler GirisBasarili;

        public UC_Giris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;

            SqlCommand cmd = new SqlCommand("SELECT * FROM Kullanici WHERE KullaniciAdi=@ad AND Sifre=@sifre", DBHelper.conn);
            cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
            cmd.Parameters.AddWithValue("@sifre", sifre);

            if (DBHelper.conn.State != ConnectionState.Open)
                DBHelper.conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Program.GirisYapanKullaniciId = Convert.ToInt32(dr["Id"]);
                Program.GirisYapanKullaniciRolId = Convert.ToInt32(dr["RolId"]);

                DBHelper.LogYaz(Program.GirisYapanKullaniciId, "Giriş yaptı");

                MessageBox.Show("Giriş Başarılı!");

                // **Burada MainForm statik flag’ini set et**
                MainForm.SetLoginState(Program.GirisYapanKullaniciId);


                // **Event’i çağır ki MainForm dinleyip menüleri açsın ve paneli değiştirsin**
                GirisBasarili?.Invoke(this, EventArgs.Empty);


                // 🔥 Giriş başarılı, MainForm tarafında panel değiştirilecek (şimdilik burada sadece uyarı)
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
            }

            dr.Close();
            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            KayitForm kayitForm = new KayitForm();
            kayitForm.Show();
        }
    }
}
