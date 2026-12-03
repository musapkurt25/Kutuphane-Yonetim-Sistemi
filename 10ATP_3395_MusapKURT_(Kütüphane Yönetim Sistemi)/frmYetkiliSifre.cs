using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace _10ATP_3395_MusapKURT__Kütüphane_Yönetim_Sistemi_
{
    public partial class frmYetkiliSifre : Form
    {
        classBaglanti bgl = new classBaglanti();
        public frmYetkiliSifre()
        {
            InitializeComponent();
            
            // Alt+Tab listesinde ve görev çubuğunda görünmesin
            this.ShowInTaskbar = false;
        }

        private void frmYetkiliSifre_Load(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = true;
        }
        
        private void btnGiris_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı boş mu kontrol edilir.
            if (txtKullaniciAdi.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Lütfen kullanıcı adını giriniz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtKullaniciAdi.Focus();

                return;
            }

            // Şifre boş mu kontrol edilir.
            if (txtSifre.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Lütfen şifreyi giriniz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSifre.Focus();

                return;
            }

            // Veritabanı bağlantısı açılır.
            bgl.baglanti.Open();

            // Kullanıcı adı ve şifreyi kontrol eden sorgu hazırlanır.
            OleDbCommand komut = new OleDbCommand(
                "SELECT * FROM tblYetkililer WHERE KullaniciAdi=? AND Sifre=?",
                bgl.baglanti);

            // Kullanıcı adı parametresi gönderilir.
            komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);

            // Şifre parametresi gönderilir.
            komut.Parameters.AddWithValue("@p2", txtSifre.Text);

            // Sorgu çalıştırılır.
            OleDbDataReader dr = komut.ExecuteReader();

            if (dr.Read())
            {
                // 1. ADIM: Formun zaten açık olup olmadığını kontrol et
                Form yetkiliForm = Application.OpenForms["frmYetkili"];

                if (yetkiliForm != null)
                {
                    // Eğer form açıksa, onu öne getir ve odaklan
                    yetkiliForm.Focus();
                }
                else
                {
                    // Eğer açık değilse, yeni bir tane oluştur ve göster
                    frmYetkili frmY = new frmYetkili();
                    frmY.Show();
                }

                this.Hide(); // Giriş ekranını gizle
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSifre.Clear();
                txtKullaniciAdi.Focus();
            }

            bgl.baglanti.Close();
        }
        

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Şifre şu anda gizliyse
            if (txtSifre.UseSystemPasswordChar == true)
            {
                // Şifreyi görünür yap
                txtSifre.UseSystemPasswordChar = false;

                // Buton yazısını değiştir
                btnSifreGoster.Text = "Gizle";
            }
            else
            {
                // Şifreyi tekrar gizle
                txtSifre.UseSystemPasswordChar = true;

                // Buton yazısını değiştir
                btnSifreGoster.Text = "Göster";
            }
        }
    }
}
