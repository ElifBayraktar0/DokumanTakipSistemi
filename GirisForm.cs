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
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            KayitForm kayitForm = new KayitForm();
            kayitForm.Show();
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
                DBHelper.LogYaz(Program.GirisYapanKullaniciId, "Giriş yaptı");


                int rolId = Convert.ToInt32(dr["RolId"]);
                int kullaniciId = Convert.ToInt32(dr["Id"]);
                string ad = dr["KullaniciAdi"].ToString();

                MessageBox.Show("Giriş Başarılı! Rol ID: " + rolId);
                this.Hide();

                if (rolId == 1)
                {
                    AdminForm adminForm = new AdminForm();
                    adminForm.Show();
                }
                else
                {
                    KullaniciForm kullaniciForm = new KullaniciForm();
                    kullaniciForm.Show();
                }
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
            }
            dr.Close();

            if (DBHelper.conn.State == ConnectionState.Open)
                DBHelper.conn.Close();
        }
    }
}
  