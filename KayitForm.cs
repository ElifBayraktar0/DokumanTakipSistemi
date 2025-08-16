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
    public partial class KayitForm : Form
    {
        public KayitForm()
        {
            InitializeComponent();
        }

        private void KayitForm_Load(object sender, EventArgs e)
        { 
            cmbRol.Items.Add("Admin");
            cmbRol.Items.Add("Kullanici"); 
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;
            string rol = cmbRol.SelectedItem.ToString();

            int rolId = (rol == "Admin") ? 1 : 2;

            SqlCommand cmd = new SqlCommand("INSERT INTO Kullanici (KullaniciAdi, Sifre, RolId) VALUES (@ad, @sifre, @rol)", DBHelper.conn);
            cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
            cmd.Parameters.AddWithValue("@sifre", sifre);
            cmd.Parameters.AddWithValue("@rol", rolId);

            DBHelper.conn.Open();
            cmd.ExecuteNonQuery();
            DBHelper.conn.Close();

            MessageBox.Show("Kayıt başarılı!");
        }

        
    }
}
