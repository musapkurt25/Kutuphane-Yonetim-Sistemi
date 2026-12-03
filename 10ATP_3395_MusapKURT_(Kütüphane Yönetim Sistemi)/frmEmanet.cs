using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10ATP_3395_MusapKURT__Kütüphane_Yönetim_Sistemi_
{
    public partial class frmEmanet : Form
    {
        classBaglanti bgl = new classBaglanti();
        int secilenEmanetID = -1;

        public frmEmanet()
        {
            InitializeComponent();
        }

        private void frmEmanet_Load(object sender, EventArgs e)
        {
            cmbZiyaretci.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKitap.DropDownStyle = ComboBoxStyle.DropDownList;

            // --- DATAGRIDVIEW AYARLARI ---
            dgvEmanetler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmanetler.ReadOnly = true;
            dgvEmanetler.AllowUserToAddRows = false;
            dgvEmanetler.AllowUserToDeleteRows = false;
            dgvEmanetler.MultiSelect = false;
            dgvEmanetler.RowHeadersVisible = false;
            dgvEmanetler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ComboDoldur();
            EmanetListele();
        }

        void ComboDoldur()
        {
            try
            {
                DataTable dtZ = new DataTable();
                OleDbDataAdapter daZ = new OleDbDataAdapter("SELECT ZiyaretciID, (Ad & ' ' & Soyad) AS AdSoyad FROM [tblZiyaretciler]", bgl.baglanti);
                daZ.Fill(dtZ);
                cmbZiyaretci.DataSource = dtZ;
                cmbZiyaretci.ValueMember = "ZiyaretciID";
                cmbZiyaretci.DisplayMember = "AdSoyad";

                DataTable dtK = new DataTable();
                OleDbDataAdapter daK = new OleDbDataAdapter("SELECT tblKitapID, KitapAdi FROM [tblKitapAdlari]", bgl.baglanti);
                daK.Fill(dtK);
                cmbKitap.DataSource = dtK;
                cmbKitap.ValueMember = "tblKitapID";
                cmbKitap.DisplayMember = "KitapAdi";
            }
            catch (Exception ex) { MessageBox.Show("Combo Yükleme Hatası: " + ex.Message); }
        }

        void EmanetListele()
        {
            try
            {
                string sorgu = "SELECT E.EmanetID, E.ZiyaretciID, E.KitapID, (Z.Ad & ' ' & Z.Soyad) AS Ziyaretci, K.KitapAdi, E.AlisTarihi, E.BeklenenTeslim " +
                               "FROM (([tblEmanetler] AS E " +
                               "INNER JOIN [tblZiyaretciler] AS Z ON E.ZiyaretciID = Z.ZiyaretciID) " +
                               "INNER JOIN [tblKitapAdlari] AS K ON E.KitapID = K.tblKitapID)";

                OleDbDataAdapter da = new OleDbDataAdapter(sorgu, bgl.baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // 1. DataTable'a "Durum" isimli yeni bir sütun ekle
                dt.Columns.Add("Durum", typeof(string));

                // 2. Verileri döngüyle bu sütuna yaz
                foreach (DataRow row in dt.Rows)
                {
                    DateTime teslimTarihi = Convert.ToDateTime(row["BeklenenTeslim"]);
                    if (teslimTarihi < DateTime.Now.Date)
                        row["Durum"] = "Teslim Edilmedi";
                    else
                        row["Durum"] = "Devam Ediyor";
                }

                // 3. DataSource'u bağla
                dgvEmanetler.DataSource = dt;

                // 4. Sütun ayarları
                dgvEmanetler.Columns["EmanetID"].Visible = false;
                dgvEmanetler.Columns["ZiyaretciID"].Visible = false;
                dgvEmanetler.Columns["KitapID"].Visible = false;

                // Tabloyu zorla yenile
                dgvEmanetler.Refresh();
            }
            catch (Exception ex) { MessageBox.Show("Listeleme hatası: " + ex.Message); }

        }

        private void dgvEmanetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmanetler.Rows[e.RowIndex];
                secilenEmanetID = Convert.ToInt32(row.Cells["EmanetID"].Value);

                if (row.Cells["ZiyaretciID"].Value != DBNull.Value)
                    cmbZiyaretci.SelectedValue = row.Cells["ZiyaretciID"].Value;

                if (row.Cells["KitapID"].Value != DBNull.Value)
                    cmbKitap.SelectedValue = row.Cells["KitapID"].Value;

                if (row.Cells["AlisTarihi"].Value != DBNull.Value)
                    dtpAlis.Value = Convert.ToDateTime(row.Cells["AlisTarihi"].Value);

                if (row.Cells["BeklenenTeslim"].Value != DBNull.Value)
                    dtpTeslim.Value = Convert.ToDateTime(row.Cells["BeklenenTeslim"].Value);
            }
        }

        // --- EMANET VERME VE STOKTAN (ADET) DÜŞME İŞLEMİ ---
        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (cmbKitap.SelectedValue == null)
            {
                MessageBox.Show("Lütfen ödünç vermek için bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();

                int secilenKitapID = Convert.ToInt32(cmbKitap.SelectedValue);

                // 1. Güncel Adet durumunu tblStok tablosundan kontrol et
                OleDbCommand cmdStokKontrol = new OleDbCommand("SELECT [Adet] FROM [tblStok] WHERE [KitapID]=?", bgl.baglanti);
                cmdStokKontrol.Parameters.Clear();
                cmdStokKontrol.Parameters.Add("?", OleDbType.Integer).Value = secilenKitapID;
                object adetObj = cmdStokKontrol.ExecuteScalar();

                int mevcutAdet = (adetObj != null && adetObj != DBNull.Value) ? Convert.ToInt32(adetObj) : 0;

                // Kitap adedi 0 veya altındaysa ödünç vermeyi kesinlikle engelle
                if (mevcutAdet <= 0)
                {
                    MessageBox.Show("Bu kitabın stoğu kalmamıştır (Mevcut Adet: 0)! Ödünç verilemez.", "Stok Yetersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Adet yeterliyse emanet kaydını ekle
                OleDbCommand cmd = new OleDbCommand("INSERT INTO [tblEmanetler] (ZiyaretciID, KitapID, AlisTarihi, BeklenenTeslim) VALUES (?, ?, ?, ?)", bgl.baglanti);
                cmd.Parameters.Clear();
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbZiyaretci.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.Integer).Value = secilenKitapID;
                cmd.Parameters.Add("?", OleDbType.Date).Value = dtpAlis.Value.Date;
                cmd.Parameters.Add("?", OleDbType.Date).Value = dtpTeslim.Value.Date;
                cmd.ExecuteNonQuery();

                // 3. Kitabın adedini tblStok tablosunda 1 eksilt
                OleDbCommand cmdStokDus = new OleDbCommand("UPDATE [tblStok] SET [Adet] = [Adet] - 1 WHERE [KitapID]=?", bgl.baglanti);
                cmdStokDus.Parameters.Clear();
                cmdStokDus.Parameters.Add("?", OleDbType.Integer).Value = secilenKitapID;
                cmdStokDus.ExecuteNonQuery();

                MessageBox.Show("Ödünç verme başarılı. Kitap adedi 1 azaltıldı.\nYeni Adet: " + (mevcutAdet - 1), "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EmanetListele();
            }
            catch (Exception ex) { MessageBox.Show("Ödünç Verme Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { bgl.baglanti.Close(); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenEmanetID == -1)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE [tblEmanetler] SET [ZiyaretciID]=?, [KitapID]=?, [AlisTarihi]=?, [BeklenenTeslim]=? WHERE [EmanetID]=?", bgl.baglanti);
                cmd.Parameters.Clear();
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbZiyaretci.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.Integer).Value = Convert.ToInt32(cmbKitap.SelectedValue);
                cmd.Parameters.Add("?", OleDbType.Date).Value = dtpAlis.Value.Date;
                cmd.Parameters.Add("?", OleDbType.Date).Value = dtpTeslim.Value.Date;
                cmd.Parameters.Add("?", OleDbType.Integer).Value = secilenEmanetID;
                cmd.ExecuteNonQuery();
                MessageBox.Show("Güncelleme başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EmanetListele();
            }
            catch (Exception ex) { MessageBox.Show("Güncelleme Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { bgl.baglanti.Close(); }
        }

        // --- EMANET SİLİNDİĞİNDE ADETİ GERİ ARTTIRMA ---
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenEmanetID == -1)
            {
                MessageBox.Show("Lütfen silmek için listeden bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Emanet kaydını silmek istiyor musunuz? (Kitap adedi geri arttırılacaktır.)", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();

                    // 1. Silinecek emanet kaydındaki KitapID'yi çekiyoruz
                    OleDbCommand cmdKitapBul = new OleDbCommand("SELECT [KitapID] FROM [tblEmanetler] WHERE [EmanetID]=?", bgl.baglanti);
                    cmdKitapBul.Parameters.Clear();
                    cmdKitapBul.Parameters.Add("?", OleDbType.Integer).Value = secilenEmanetID;
                    object kitapIdObj = cmdKitapBul.ExecuteScalar();

                    if (kitapIdObj != null && kitapIdObj != DBNull.Value)
                    {
                        int kitapID = Convert.ToInt32(kitapIdObj);

                        // 2. Emanet kaydını sil
                        OleDbCommand cmdSil = new OleDbCommand("DELETE FROM [tblEmanetler] WHERE [EmanetID]=?", bgl.baglanti);
                        cmdSil.Parameters.Clear();
                        cmdSil.Parameters.Add("?", OleDbType.Integer).Value = secilenEmanetID;
                        cmdSil.ExecuteNonQuery();

                        // 3. Kitabın Adet sayısını tblStok tablosunda 1 arttır
                        OleDbCommand cmdStokArttir = new OleDbCommand("UPDATE [tblStok] SET [Adet] = [Adet] + 1 WHERE [KitapID]=?", bgl.baglanti);
                        cmdStokArttir.Parameters.Clear();
                        cmdStokArttir.Parameters.Add("?", OleDbType.Integer).Value = kitapID;
                        cmdStokArttir.ExecuteNonQuery();

                        MessageBox.Show("Kayıt başarıyla silindi ve kitap adedi geri yüklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Seçilen emanet kaydına ait geçerli bir Kitap bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    secilenEmanetID = -1; // Seçimi temizle
                    EmanetListele();
                }
                catch (Exception ex) { MessageBox.Show("Silme Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally { bgl.baglanti.Close(); }
            }
        }

        // --- EMANET TESLİM ALINDIĞINDA ADETİ GERİ ARTTIRMA ---
        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (secilenEmanetID == -1)
            {
                MessageBox.Show("Lütfen iade almak istediğiniz emanet kaydını listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();

                // 1. İade edilecek kitabın ID'sini öğreniyoruz
                OleDbCommand cmdKitapBul = new OleDbCommand("SELECT [KitapID] FROM [tblEmanetler] WHERE [EmanetID]=?", bgl.baglanti);
                cmdKitapBul.Parameters.Clear();
                cmdKitapBul.Parameters.Add("?", OleDbType.Integer).Value = secilenEmanetID;
                object kitapIdObj = cmdKitapBul.ExecuteScalar();

                if (kitapIdObj != null && kitapIdObj != DBNull.Value)
                {
                    int kitapID = Convert.ToInt32(kitapIdObj);

                    // 2. Emanet kaydını sil (Kitap kütüphaneye geri döndüğü için işlem tamamlanıyor)
                    OleDbCommand cmdSil = new OleDbCommand("DELETE FROM [tblEmanetler] WHERE [EmanetID]=?", bgl.baglanti);
                    cmdSil.Parameters.Clear();
                    cmdSil.Parameters.Add("?", OleDbType.Integer).Value = secilenEmanetID;
                    cmdSil.ExecuteNonQuery();

                    // 3. Kitap geri geldiği için tblStok tablosunda [Adet] sütununu 1 arttırıyoruz
                    OleDbCommand cmdStokArttir = new OleDbCommand("UPDATE [tblStok] SET [Adet] = [Adet] + 1 WHERE [KitapID]=?", bgl.baglanti);
                    cmdStokArttir.Parameters.Clear();
                    cmdStokArttir.Parameters.Add("?", OleDbType.Integer).Value = kitapID;
                    cmdStokArttir.ExecuteNonQuery();

                    MessageBox.Show("Kitap başarıyla teslim alındı ve stok adedi güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Bu emanet kaydına ait geçerli bir kitap kimliği bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                secilenEmanetID = -1; // Seçimi temizle
                EmanetListele();
            }
            catch (Exception ex) { MessageBox.Show("Emanet Teslim Alma Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { bgl.baglanti.Close(); }
        }

        private void dgvEmanetler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // "Durum" sütununun indeksini kontrol edelim 
            if (dgvEmanetler.Columns[e.ColumnIndex].Name == "Durum")
            {
                if (e.Value != null && e.Value.ToString() == "Teslim Edilmedi")
                {
                    dgvEmanetler.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dgvEmanetler.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }
        
        
        
        
    }
}