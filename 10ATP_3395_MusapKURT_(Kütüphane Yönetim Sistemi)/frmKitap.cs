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
    public partial class frmKitap : Form
    {
        classBaglanti bgl = new classBaglanti();
        int secilenKitapID = -1;

        public frmKitap()
        {
            InitializeComponent();
        }

        void SutunDuzenle()
        {
            if (dgvKitaplar.Columns.Count > 0)
            {
                dgvKitaplar.Columns[0].Visible = false;
                dgvKitaplar.Columns[1].HeaderText = "Kitap Adı";
                dgvKitaplar.Columns[2].HeaderText = "Yazar";
                dgvKitaplar.Columns[3].HeaderText = "Yayınevi";
                dgvKitaplar.Columns[4].HeaderText = "Tür";
                dgvKitaplar.Columns[5].HeaderText = "Raf No";
                dgvKitaplar.Columns[6].HeaderText = "Durum";
                dgvKitaplar.Columns[7].HeaderText = "ISBN No";
                dgvKitaplar.Columns[8].HeaderText = "Baskı Sayısı";
                dgvKitaplar.Columns[9].HeaderText = "Basım Yeri";
                dgvKitaplar.Columns[10].HeaderText = "Basım Tarihi";
                dgvKitaplar.Columns[11].HeaderText = "Stok Adedi";
            }
        }

        void KitapListele()
        {
            try
            {
                string sorgu = @"SELECT tblKitaplar.KitapID,   
                               tblKitapAdlari.KitapAdi,  
                               tblYazarlar.YazarAdi,   
                               tblYayinevleri.YayineviAdi,  
                               tblTurler.TurAdi,   
                               tblRaflar.RafNo,   
                               IIF(tblStok.Adet > 0, 'Mevcut', 'Ödünçte') AS Durum,
                               tblBasimBilgileri.ISBN,  
                               tblBasimBilgileri.BaskiSayisi,  
                               tblBasimBilgileri.BasimYeri,  
                               tblBasimBilgileri.BasimTarihi,
                               tblStok.Adet
                        FROM (((((((tblKitaplar 
                        INNER JOIN tblKitapAdlari ON tblKitaplar.KitapAdiID = tblKitapAdlari.tblKitapID) 
                        INNER JOIN tblYazarlar ON tblKitaplar.YazarID = tblYazarlar.YazarID) 
                        INNER JOIN tblYayinevleri ON tblKitaplar.YayineviID = tblYayinevleri.YayineviID) 
                        INNER JOIN tblTurler ON tblKitaplar.TurID = tblTurler.TurID) 
                        INNER JOIN tblRaflar ON tblKitaplar.RafID = tblRaflar.RafID) 
                        INNER JOIN tblStok ON tblKitaplar.KitapID = tblStok.KitapID)
                        INNER JOIN tblBasimBilgileri ON tblKitaplar.BasimID = tblBasimBilgileri.BasimID)";

                OleDbDataAdapter da = new OleDbDataAdapter(sorgu, bgl.baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKitaplar.DataSource = dt;

                SutunDuzenle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar Listelenirken Hata Oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void TurleriGetir()
        {
            try
            {
                OleDbDataAdapter daTur = new OleDbDataAdapter("SELECT TurID, TurAdi FROM tblTurler", bgl.baglanti);
                DataTable dtTur = new DataTable();
                daTur.Fill(dtTur);

                cmbTur.DataSource = dtTur;
                cmbTur.DisplayMember = "TurAdi";
                cmbTur.ValueMember = "TurID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tür listesi yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void RaflariGetir()
        {
            try
            {
                OleDbDataAdapter daRaf = new OleDbDataAdapter("SELECT RafID, RafNo FROM tblRaflar", bgl.baglanti);
                DataTable dtRaf = new DataTable();
                daRaf.Fill(dtRaf);

                cmbRafNo.DataSource = dtRaf;
                cmbRafNo.DisplayMember = "RafNo";
                cmbRafNo.ValueMember = "RafID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Raf listesi yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmKitap_Load(object sender, EventArgs e)
        {
            KitapListele();
            TurleriGetir();
            RaflariGetir();
            dgvKitaplar.ReadOnly = true;
            dgvKitaplar.AllowUserToAddRows = false;
            dgvKitaplar.AllowUserToDeleteRows = false;
            dgvKitaplar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) ||
                string.IsNullOrWhiteSpace(txtYazar.Text) ||
                string.IsNullOrWhiteSpace(txtYayinevi.Text) ||
                string.IsNullOrWhiteSpace(txtISBN.Text) ||
                string.IsNullOrWhiteSpace(txtBaskiSayisi.Text) ||
                string.IsNullOrWhiteSpace(txtBasimYeri.Text) ||
                cmbTur.SelectedValue == null ||
                cmbRafNo.SelectedValue == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun! Boş alan bırakılarak kitap eklenemez.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBaskiSayisi.Text.Trim(), out int baskiSayisi))
            {
                MessageBox.Show("Baskı sayısı sadece rakamlardan oluşmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // DÜZELTME: Stok Adedi 0 veya daha küçükse kaydetmeyi engelle
            if (nudStok.Value <= 0)
            {
                MessageBox.Show("Yeni eklenecek bir kitabın stok adedi 0 olamaz! Lütfen en az 1 adet stok girin.", "Stok Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudStok.Focus();
                return;
            }

            try
            {
                if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();

                // Kitap Adı Kontrolü
                string yeniKitapAdi = txtKitapAdi.Text.Trim();
                int kAdiID = -1;
                OleDbCommand cmdLookKA = new OleDbCommand("SELECT tblKitapID FROM tblKitapAdlari WHERE KitapAdi = ?", bgl.baglanti);
                cmdLookKA.Parameters.AddWithValue("?", yeniKitapAdi);
                object resKA = cmdLookKA.ExecuteScalar();
                if (resKA != null) { kAdiID = Convert.ToInt32(resKA); }
                else
                {
                    OleDbCommand cmdInsKA = new OleDbCommand("INSERT INTO tblKitapAdlari (KitapAdi) VALUES (?)", bgl.baglanti);
                    cmdInsKA.Parameters.AddWithValue("?", yeniKitapAdi);
                    cmdInsKA.ExecuteNonQuery();
                    cmdLookKA.CommandText = "SELECT @@IDENTITY";
                    kAdiID = Convert.ToInt32(cmdLookKA.ExecuteScalar());
                }

                // Yazar Kontrolü
                string yeniYazar = txtYazar.Text.Trim();
                int yazarID = -1;
                OleDbCommand cmdLookY = new OleDbCommand("SELECT YazarID FROM tblYazarlar WHERE YazarAdi = ?", bgl.baglanti);
                cmdLookY.Parameters.AddWithValue("?", yeniYazar);
                object resY = cmdLookY.ExecuteScalar();
                if (resY != null) { yazarID = Convert.ToInt32(resY); }
                else
                {
                    OleDbCommand cmdInsY = new OleDbCommand("INSERT INTO tblYazarlar (YazarAdi) VALUES (?)", bgl.baglanti);
                    cmdInsY.Parameters.AddWithValue("?", yeniYazar);
                    cmdInsY.ExecuteNonQuery();
                    cmdLookY.CommandText = "SELECT @@IDENTITY";
                    yazarID = Convert.ToInt32(cmdLookY.ExecuteScalar());
                }

                // Yayınevi Kontrolü
                string yeniYayinevi = txtYayinevi.Text.Trim();
                int yayineviID = -1;
                OleDbCommand cmdLookYE = new OleDbCommand("SELECT YayineviID FROM tblYayinevleri WHERE YayineviAdi = ?", bgl.baglanti);
                cmdLookYE.Parameters.AddWithValue("?", yeniYayinevi);
                object resYE = cmdLookYE.ExecuteScalar();
                if (resYE != null) { yayineviID = Convert.ToInt32(resYE); }
                else
                {
                    OleDbCommand cmdInsYE = new OleDbCommand("INSERT INTO tblYayinevleri (YayineviAdi) VALUES (?)", bgl.baglanti);
                    cmdInsYE.Parameters.AddWithValue("?", yeniYayinevi);
                    cmdInsYE.ExecuteNonQuery();
                    cmdLookYE.CommandText = "SELECT @@IDENTITY";
                    yayineviID = Convert.ToInt32(cmdLookYE.ExecuteScalar());
                }

                // Basım Bilgileri Kontrolü (ISBN Çakışma Önlemeli)
                string arananISBN = txtISBN.Text.Trim();
                int basimID = -1;
                OleDbCommand cmdLookISBN = new OleDbCommand("SELECT BasimID FROM tblBasimBilgileri WHERE ISBN = ?", bgl.baglanti);
                cmdLookISBN.Parameters.AddWithValue("?", arananISBN);
                object resISBN = cmdLookISBN.ExecuteScalar();

                if (resISBN != null)
                {
                    basimID = Convert.ToInt32(resISBN);
                }
                else
                {
                    string insBasim = "INSERT INTO tblBasimBilgileri (ISBN, BaskiSayisi, BasimYeri, BasimTarihi) VALUES (?, ?, ?, ?)";
                    OleDbCommand cmdB = new OleDbCommand(insBasim, bgl.baglanti);
                    cmdB.Parameters.AddWithValue("?", arananISBN);
                    cmdB.Parameters.AddWithValue("?", baskiSayisi);
                    cmdB.Parameters.AddWithValue("?", txtBasimYeri.Text.Trim());
                    cmdB.Parameters.AddWithValue("?", dtpBasimTarihi.Value.Date);
                    cmdB.ExecuteNonQuery();

                    cmdB.CommandText = "SELECT @@IDENTITY";
                    basimID = Convert.ToInt32(cmdB.ExecuteScalar());
                }

                // Ana Kitap Kaydı
                string insKitap = "INSERT INTO tblKitaplar (KitapAdiID, YazarID, YayineviID, TurID, RafID, BasimID) VALUES (?, ?, ?, ?, ?, ?)";
                OleDbCommand cmdK = new OleDbCommand(insKitap, bgl.baglanti);
                cmdK.Parameters.AddWithValue("?", kAdiID);
                cmdK.Parameters.AddWithValue("?", yazarID);
                cmdK.Parameters.AddWithValue("?", yayineviID);
                cmdK.Parameters.AddWithValue("?", Convert.ToInt32(cmbTur.SelectedValue));
                cmdK.Parameters.AddWithValue("?", Convert.ToInt32(cmbRafNo.SelectedValue));
                cmdK.Parameters.AddWithValue("?", basimID);
                cmdK.ExecuteNonQuery();

                cmdK.CommandText = "SELECT @@IDENTITY";
                int yeniKitapID = Convert.ToInt32(cmdK.ExecuteScalar());

                // Stok Tablosuna Kayıt
                string insStok = "INSERT INTO tblStok (KitapID, Adet) VALUES (?, ?)";
                OleDbCommand cmdStok = new OleDbCommand(insStok, bgl.baglanti);
                cmdStok.Parameters.AddWithValue("?", yeniKitapID);
                cmdStok.Parameters.AddWithValue("?", Convert.ToInt32(nudStok.Value));
                cmdStok.ExecuteNonQuery();

                MessageBox.Show("Yeni kitap başarıyla sisteme eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KitapListele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme Hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Projenin patlamaması için her koşulda bağlantıyı kapatıyoruz
            finally
            {
                if (bgl.baglanti.State == ConnectionState.Open) bgl.baglanti.Close();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenKitapID == -1)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz kitabı tablodan seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) ||
                string.IsNullOrWhiteSpace(txtYazar.Text) ||
                string.IsNullOrWhiteSpace(txtYayinevi.Text) ||
                string.IsNullOrWhiteSpace(txtISBN.Text) ||
                string.IsNullOrWhiteSpace(txtBaskiSayisi.Text) ||
                string.IsNullOrWhiteSpace(txtBasimYeri.Text) ||
                cmbTur.SelectedValue == null ||
                cmbRafNo.SelectedValue == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun! Boş alan bırakılamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBaskiSayisi.Text.Trim(), out int baskiSayisi))
            {
                MessageBox.Show("Baskı sayısı sadece rakamlardan oluşmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();

                // 1. ADIM: Kitap Adı ID'sini bul veya ekle
                string yeniKitapAdi = txtKitapAdi.Text.Trim();
                int kAdiID = -1;
                OleDbCommand cmdLookKA = new OleDbCommand("SELECT tblKitapID FROM tblKitapAdlari WHERE KitapAdi = ?", bgl.baglanti);
                cmdLookKA.Parameters.AddWithValue("?", yeniKitapAdi);
                object resKA = cmdLookKA.ExecuteScalar();
                if (resKA != null) { kAdiID = Convert.ToInt32(resKA); }
                else
                {
                    OleDbCommand cmdInsKA = new OleDbCommand("INSERT INTO tblKitapAdlari (KitapAdi) VALUES (?)", bgl.baglanti);
                    cmdInsKA.Parameters.AddWithValue("?", yeniKitapAdi);
                    cmdInsKA.ExecuteNonQuery();
                    cmdLookKA.CommandText = "SELECT @@IDENTITY";
                    kAdiID = Convert.ToInt32(cmdLookKA.ExecuteScalar());
                }

                // 2. ADIM: Yazar ID'sini bul veya ekle
                string yeniYazar = txtYazar.Text.Trim();
                int yazarID = -1;
                OleDbCommand cmdLookY = new OleDbCommand("SELECT YazarID FROM tblYazarlar WHERE YazarAdi = ?", bgl.baglanti);
                cmdLookY.Parameters.AddWithValue("?", yeniYazar);
                object resY = cmdLookY.ExecuteScalar();
                if (resY != null) { yazarID = Convert.ToInt32(resY); }
                else
                {
                    OleDbCommand cmdInsY = new OleDbCommand("INSERT INTO tblYazarlar (YazarAdi) VALUES (?)", bgl.baglanti);
                    cmdInsY.Parameters.AddWithValue("?", yeniYazar);
                    cmdInsY.ExecuteNonQuery();
                    cmdLookY.CommandText = "SELECT @@IDENTITY";
                    yazarID = Convert.ToInt32(cmdLookY.ExecuteScalar());
                }

                // 3. ADIM: Yayınevi ID'sini bul veya ekle
                string yeniYayinevi = txtYayinevi.Text.Trim();
                int yayineviID = -1;
                OleDbCommand cmdLookYE = new OleDbCommand("SELECT YayineviID FROM tblYayinevleri WHERE YayineviAdi = ?", bgl.baglanti);
                cmdLookYE.Parameters.AddWithValue("?", yeniYayinevi);
                object resYE = cmdLookYE.ExecuteScalar();
                if (resYE != null) { yayineviID = Convert.ToInt32(resYE); }
                else
                {
                    OleDbCommand cmdInsYE = new OleDbCommand("INSERT INTO tblYayinevleri (YayineviAdi) VALUES (?)", bgl.baglanti);
                    cmdInsYE.Parameters.AddWithValue("?", yeniYayinevi);
                    cmdInsYE.ExecuteNonQuery();
                    cmdLookYE.CommandText = "SELECT @@IDENTITY";
                    yayineviID = Convert.ToInt32(cmdLookYE.ExecuteScalar());
                }

                // 4. ADIM: ISBN Çakışmasını Önleme ve Basım Bilgilerini Güncelleme
                string arananISBN = txtISBN.Text.Trim();
                int basimID = -1;
                OleDbCommand cmdLookISBN = new OleDbCommand("SELECT BasimID FROM tblBasimBilgileri WHERE ISBN = ?", bgl.baglanti);
                cmdLookISBN.Parameters.AddWithValue("?", arananISBN);
                object resISBN = cmdLookISBN.ExecuteScalar();

                if (resISBN != null)
                {
                    basimID = Convert.ToInt32(resISBN);
                    string upBasim = "UPDATE tblBasimBilgileri SET BaskiSayisi = ?, BasimYeri = ?, BasimTarihi = ? WHERE BasimID = ?";
                    OleDbCommand cmdB = new OleDbCommand(upBasim, bgl.baglanti);
                    cmdB.Parameters.AddWithValue("?", baskiSayisi);
                    cmdB.Parameters.AddWithValue("?", txtBasimYeri.Text.Trim());
                    cmdB.Parameters.AddWithValue("?", dtpBasimTarihi.Value.Date);
                    cmdB.Parameters.AddWithValue("?", basimID);
                    cmdB.ExecuteNonQuery();
                }
                else
                {
                    string insBasim = "INSERT INTO tblBasimBilgileri (ISBN, BaskiSayisi, BasimYeri, BasimTarihi) VALUES (?, ?, ?, ?)";
                    OleDbCommand cmdB = new OleDbCommand(insBasim, bgl.baglanti);
                    cmdB.Parameters.AddWithValue("?", arananISBN);
                    cmdB.Parameters.AddWithValue("?", baskiSayisi);
                    cmdB.Parameters.AddWithValue("?", txtBasimYeri.Text.Trim());
                    cmdB.Parameters.AddWithValue("?", dtpBasimTarihi.Value.Date);
                    cmdB.ExecuteNonQuery();

                    cmdB.CommandText = "SELECT @@IDENTITY";
                    basimID = Convert.ToInt32(cmdB.ExecuteScalar());
                }

                // 5. ADIM: tblKitaplar Tablosunu Güncelle
                string upKitap = "UPDATE tblKitaplar SET KitapAdiID = ?, YazarID = ?, YayineviID = ?, TurID = ?, RafID = ?, BasimID = ? WHERE KitapID = ?";
                OleDbCommand cmdK = new OleDbCommand(upKitap, bgl.baglanti);
                cmdK.Parameters.AddWithValue("?", kAdiID);
                cmdK.Parameters.AddWithValue("?", yazarID);
                cmdK.Parameters.AddWithValue("?", yayineviID);
                cmdK.Parameters.AddWithValue("?", Convert.ToInt32(cmbTur.SelectedValue));
                cmdK.Parameters.AddWithValue("?", Convert.ToInt32(cmbRafNo.SelectedValue));
                cmdK.Parameters.AddWithValue("?", basimID);
                cmdK.Parameters.AddWithValue("?", secilenKitapID);
                cmdK.ExecuteNonQuery();

                // 6. ADIM: tblStok tablosundaki adedi ayrı bir sorguyla güncelle
                string upStok = "UPDATE tblStok SET Adet = ? WHERE KitapID = ?";
                OleDbCommand cmdStok = new OleDbCommand(upStok, bgl.baglanti);
                cmdStok.Parameters.AddWithValue("?", Convert.ToInt32(nudStok.Value));
                cmdStok.Parameters.AddWithValue("?", secilenKitapID);
                cmdStok.ExecuteNonQuery();

                MessageBox.Show("Kitap bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KitapListele();
                FormuTemizle();
                secilenKitapID = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme Hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (bgl.baglanti.State == ConnectionState.Open) bgl.baglanti.Close();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenKitapID == -1)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kitabı tablodan seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Bu kitabı ve tüm basım/stok kayıtlarını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();

                    string bulBasimID = "SELECT BasimID FROM tblKitaplar WHERE KitapID = ?";
                    OleDbCommand cmdBul = new OleDbCommand(bulBasimID, bgl.baglanti);
                    cmdBul.Parameters.AddWithValue("?", secilenKitapID);
                    int basimID = Convert.ToInt32(cmdBul.ExecuteScalar());

                    OleDbCommand cmdStokSil = new OleDbCommand("DELETE FROM tblStok WHERE KitapID = ?", bgl.baglanti);
                    cmdStokSil.Parameters.AddWithValue("?", secilenKitapID);
                    cmdStokSil.ExecuteNonQuery();

                    OleDbCommand cmdKitapSil = new OleDbCommand("DELETE FROM tblKitaplar WHERE KitapID = ?", bgl.baglanti);
                    cmdKitapSil.Parameters.AddWithValue("?", secilenKitapID);
                    cmdKitapSil.ExecuteNonQuery();

                    OleDbCommand cmdBasimSil = new OleDbCommand("DELETE FROM tblBasimBilgileri WHERE BasimID = ?", bgl.baglanti);
                    cmdBasimSil.Parameters.AddWithValue("?", basimID);
                    cmdBasimSil.ExecuteNonQuery();

                    MessageBox.Show("Kitap başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    KitapListele();
                    FormuTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme Hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (bgl.baglanti.State == ConnectionState.Open) bgl.baglanti.Close();
                }
            }
        }

        void FormuTemizle()
        {
            txtKitapAdi.Clear();
            txtYazar.Clear();
            txtYayinevi.Clear();
            txtISBN.Clear();
            txtBaskiSayisi.Clear();
            txtBasimYeri.Clear();
            dtpBasimTarihi.Value = DateTime.Now;
            nudStok.Value = 0;
            cmbTur.SelectedIndex = -1;
            cmbRafNo.SelectedIndex = -1;
            secilenKitapID = -1;
            txtKitapAdi.Focus();
        }

        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKitaplar.Rows[e.RowIndex];

                secilenKitapID = Convert.ToInt32(satir.Cells[0].Value);
                txtKitapAdi.Text = satir.Cells[1].Value.ToString().Trim();
                txtYazar.Text = satir.Cells[2].Value.ToString().Trim();
                txtYayinevi.Text = satir.Cells[3].Value.ToString().Trim();

                string gelenTurAdi = satir.Cells[4].Value.ToString().Trim();
                cmbTur.SelectedIndex = cmbTur.FindStringExact(gelenTurAdi);

                string gelenRafNo = satir.Cells[5].Value.ToString().Trim();
                cmbRafNo.SelectedIndex = cmbRafNo.FindStringExact(gelenRafNo);

                txtISBN.Text = satir.Cells[7].Value.ToString().Trim();
                txtBaskiSayisi.Text = satir.Cells[8].Value.ToString().Trim();
                txtBasimYeri.Text = satir.Cells[9].Value.ToString().Trim();
                dtpBasimTarihi.Value = Convert.ToDateTime(satir.Cells[10].Value);
                nudStok.Value = Convert.ToInt32(satir.Cells[11].Value);
            }
        }

        private void cmbRafNo_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e) { }
        private void frmKitap_FormClosed(object sender, FormClosedEventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void txtISBN_TextChanged(object sender, EventArgs e) { }
        private void dgvKitaplar_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (nudStok.Value <= 0)
            {
                nudStok.Focus();
            }
        }

        private void txtBaskiSayisi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtISBN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }
    }
}