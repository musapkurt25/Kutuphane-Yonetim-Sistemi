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
    public partial class frmGiris : Form
    {
        // Veritabanı bağlantısı
        classBaglanti bgl = new classBaglanti();

        public frmGiris()
        {
            InitializeComponent();
            
            // Alt+Tab listesinde ve görev çubuğunda görünmesin
            this.ShowInTaskbar = false;
        }

        // Ana sayfadaki kitapları listeler
        void KitapListele()
        {
            try
            {
                // ÇÖZÜM: tblStok.Adet yerine IIF fonksiyonu ile 'Mevcut' veya 'Ödünçte' yazdırıyoruz.
                string sorgu = @"SELECT tblKitaplar.KitapID, tblKitapAdlari.KitapAdi, tblYazarlar.YazarAdi, tblYayinevleri.YayineviAdi, tblTurler.TurAdi, tblRaflar.RafNo, IIF(tblStok.Adet > 0, 'Mevcut', 'Ödünçte') AS Durum 
                                 FROM (((((tblKitaplar 
                                 INNER JOIN tblKitapAdlari ON tblKitaplar.KitapAdiID = tblKitapAdlari.tblKitapID) 
                                 INNER JOIN tblYazarlar ON tblKitaplar.YazarID = tblYazarlar.YazarID) 
                                 INNER JOIN tblYayinevleri ON tblKitaplar.YayineviID = tblYayinevleri.YayineviID) 
                                 INNER JOIN tblTurler ON tblKitaplar.TurID = tblTurler.TurID) 
                                 INNER JOIN tblRaflar ON tblKitaplar.RafID = tblRaflar.RafID) 
                                 INNER JOIN tblStok ON tblKitaplar.KitapID = tblStok.KitapID";

                OleDbDataAdapter da = new OleDbDataAdapter(sorgu, bgl.baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKitaplar.DataSource = dt;

                SutunDuzenle(); // Sütun başlıklarını düzenleyen ortak metot
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme Hatası Detayı:\n" + ex.Message, "Hata Kuşağı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kitap adına göre filtreleme yapar
        void KitapAra()
        {
            // ÇÖZÜM: Arama sorgusunda da tblStok.Adet alanı IIF koşuluna bağlandı.
            string sorgu = @"SELECT tblKitaplar.KitapID, tblKitapAdlari.KitapAdi, tblYazarlar.YazarAdi, tblYayinevleri.YayineviAdi, tblTurler.TurAdi, tblRaflar.RafNo, IIF(tblStok.Adet > 0, 'Mevcut', 'Ödünçte') AS Durum 
                             FROM (((((tblKitaplar 
                             INNER JOIN tblKitapAdlari ON tblKitaplar.KitapAdiID = tblKitapAdlari.tblKitapID) 
                             INNER JOIN tblYazarlar ON tblKitaplar.YazarID = tblYazarlar.YazarID) 
                             INNER JOIN tblYayinevleri ON tblKitaplar.YayineviID = tblYayinevleri.YayineviID) 
                             INNER JOIN tblTurler ON tblKitaplar.TurID = tblTurler.TurID) 
                             INNER JOIN tblRaflar ON tblKitaplar.RafID = tblRaflar.RafID) 
                             INNER JOIN tblStok ON tblKitaplar.KitapID = tblStok.KitapID
                             WHERE tblKitapAdlari.KitapAdi LIKE ?";

            try
            {
                OleDbDataAdapter da = new OleDbDataAdapter(sorgu, bgl.baglanti);

                // % joker karakterleri C# tarafında parametreye eklendi.
                da.SelectCommand.Parameters.AddWithValue("?", "%" + txtAra.Text.Trim() + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKitaplar.DataSource = dt;

                SutunDuzenle(); // Arama yapılınca da sütun başlıkları düzgün kalsın
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama Hatası Detayı:\n" + ex.Message, "Hata Kuşağı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DataGridView Sütun Başlıklarını Düzenleyen Ortak Metot
        void SutunDuzenle()
        {
            if (dgvKitaplar.Columns.Count > 0)
            {
                dgvKitaplar.Columns[0].Visible = false; // KitapID Gizle
                dgvKitaplar.Columns[1].HeaderText = "Kitap Adı";
                dgvKitaplar.Columns[2].HeaderText = "Yazar";
                dgvKitaplar.Columns[3].HeaderText = "Yayınevi";
                dgvKitaplar.Columns[4].HeaderText = "Tür";
                dgvKitaplar.Columns[5].HeaderText = "Raf No";
                dgvKitaplar.Columns[6].HeaderText = "Durum"; // ÇÖZÜM: Sütun başlığı "Durum" olarak güncellendi.
            }
        }

        private void frmGiris_Load(object sender, EventArgs e)
        {
            // Sadece KitapListele() metodunun kalması form açılışında listelemeyi başlatır.
            KitapListele();

            // DataGridView Görsel Özellikleri
            dgvKitaplar.ReadOnly = true;
            dgvKitaplar.AllowUserToAddRows = false;
            dgvKitaplar.AllowUserToDeleteRows = false;
            dgvKitaplar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKitaplar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            // Kullanıcı kutuya yazı yazdıkça veya sildikçe filtreleme tetiklenir.
            KitapAra();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmYetkiliSifre frmY = new frmYetkiliSifre();
            frmY.Show();
        }

        private void btnYetkili_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}