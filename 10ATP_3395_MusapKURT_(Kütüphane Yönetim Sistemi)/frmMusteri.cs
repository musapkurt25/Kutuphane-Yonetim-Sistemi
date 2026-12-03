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
    public partial class frmZiyaretçiler : Form
    {
        classBaglanti bgl = new classBaglanti();
        int secilenZiyaretciID = -1;

        public frmZiyaretçiler()
        {
            InitializeComponent();
        }

        private void frmZiyaretçiler_Load(object sender, EventArgs e)
        {
            dgvZiyaretciler.ReadOnly = true;
            dgvZiyaretciler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvZiyaretciler.AllowUserToAddRows = false;
            dgvZiyaretciler.AllowUserToDeleteRows = false;
            dgvZiyaretciler.MultiSelect = false;

            ZiyaretciListele();

            dgvZiyaretciler.Size = new System.Drawing.Size(1413, 361);
            dgvZiyaretciler.RowTemplate.Height = 40;
            dgvZiyaretciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        void ZiyaretciListele()
        {
            try
            {
                string sorgu = "SELECT * FROM tblZiyaretciler";
                OleDbDataAdapter da = new OleDbDataAdapter(sorgu, bgl.baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvZiyaretciler.DataSource = dt;

                if (dgvZiyaretciler.Columns.Count > 0) dgvZiyaretciler.Columns[0].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvZiyaretciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvZiyaretciler.Rows[e.RowIndex];
                secilenZiyaretciID = Convert.ToInt32(row.Cells[0].Value);
                txtAd.Text = row.Cells[1].Value.ToString();
                txtSoyad.Text = row.Cells[2].Value.ToString();
                txtTelefon.Text = row.Cells[3].Value.ToString();
                txtEposta.Text = row.Cells[4].Value.ToString();
            }
        }

        private void btnZiyaretciEkle_Click(object sender, EventArgs e)
        {
          
        }

        private void btnZiyaretciGuncelle_Click(object sender, EventArgs e)
        {
            
        }

        private void btnZiyaretciSil_Click(object sender, EventArgs e)
        {
           
        }

        void FormuTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            secilenZiyaretciID = -1;
        }

        private void btnZiyaretciEkle_Click_1(object sender, EventArgs e)
        {
            if (txtTelefon.Text.Length < 10)
            {
                MessageBox.Show("Telefon numarası 10 haneli olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // İşlemi burada durdur
            }
            try
            {
                if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("INSERT INTO tblZiyaretciler (Ad, Soyad, Telefon, Eposta) VALUES (?, ?, ?, ?)", bgl.baglanti);
                cmd.Parameters.AddWithValue("?", txtAd.Text);
                cmd.Parameters.AddWithValue("?", txtSoyad.Text);
                cmd.Parameters.AddWithValue("?", txtTelefon.Text);
                cmd.Parameters.AddWithValue("?", txtEposta.Text);

                cmd.ExecuteNonQuery();
                bgl.baglanti.Close();

                MessageBox.Show("Ziyaretçi başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ZiyaretciListele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                if (bgl.baglanti.State == ConnectionState.Open) bgl.baglanti.Close();
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnZiyaretciSil_Click_1(object sender, EventArgs e)
        {
            if (secilenZiyaretciID == -1) { MessageBox.Show("Lütfen silinecek ziyaretçiyi listeden seçin!"); return; }

            if (MessageBox.Show("Seçilen ziyaretçiyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();
                    OleDbCommand cmd = new OleDbCommand("DELETE FROM tblZiyaretciler WHERE ZiyaretciID=?", bgl.baglanti);
                    cmd.Parameters.AddWithValue("?", secilenZiyaretciID);

                    cmd.ExecuteNonQuery();
                    bgl.baglanti.Close();

                    MessageBox.Show("Ziyaretçi başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ZiyaretciListele();
                    FormuTemizle();
                }
                catch (Exception ex)
                {
                    if (bgl.baglanti.State == ConnectionState.Open) bgl.baglanti.Close();
                    MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnZiyaretciGuncelle_Click_1(object sender, EventArgs e)
        {
            if (secilenZiyaretciID == -1) { MessageBox.Show("Lütfen listeden bir ziyaretçi seçin!"); return; }

            try
            {
                if (bgl.baglanti.State == ConnectionState.Closed) bgl.baglanti.Open();
                OleDbCommand cmd = new OleDbCommand("UPDATE tblZiyaretciler SET Ad=?, Soyad=?, Telefon=?, Eposta=? WHERE ZiyaretciID=?", bgl.baglanti);
                cmd.Parameters.AddWithValue("?", txtAd.Text);
                cmd.Parameters.AddWithValue("?", txtSoyad.Text);
                cmd.Parameters.AddWithValue("?", txtTelefon.Text);
                cmd.Parameters.AddWithValue("?", txtEposta.Text);
                cmd.Parameters.AddWithValue("?", secilenZiyaretciID); // Sıralama çok önemli!

                cmd.ExecuteNonQuery();
                bgl.baglanti.Close();

                MessageBox.Show("Ziyaretçi başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ZiyaretciListele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                if (bgl.baglanti.State == ConnectionState.Open) bgl.baglanti.Close();
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sadece rakamlara izin ver, Backspace (silme) tuşuna izin ver
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
