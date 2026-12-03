namespace _10ATP_3395_MusapKURT__Kütüphane_Yönetim_Sistemi_
{
    partial class frmZiyaretçiler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnZiyaretciEkle = new System.Windows.Forms.Button();
            this.btnZiyaretciGuncelle = new System.Windows.Forms.Button();
            this.btnZiyaretciSil = new System.Windows.Forms.Button();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvZiyaretciler = new System.Windows.Forms.DataGridView();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZiyaretciler)).BeginInit();
            this.SuspendLayout();
            // 
            // btnZiyaretciEkle
            // 
            this.btnZiyaretciEkle.Location = new System.Drawing.Point(440, 350);
            this.btnZiyaretciEkle.Margin = new System.Windows.Forms.Padding(4);
            this.btnZiyaretciEkle.Name = "btnZiyaretciEkle";
            this.btnZiyaretciEkle.Size = new System.Drawing.Size(213, 82);
            this.btnZiyaretciEkle.TabIndex = 26;
            this.btnZiyaretciEkle.Text = "Kaydet";
            this.btnZiyaretciEkle.UseVisualStyleBackColor = true;
            this.btnZiyaretciEkle.Click += new System.EventHandler(this.btnZiyaretciEkle_Click_1);
            // 
            // btnZiyaretciGuncelle
            // 
            this.btnZiyaretciGuncelle.Location = new System.Drawing.Point(1088, 350);
            this.btnZiyaretciGuncelle.Margin = new System.Windows.Forms.Padding(4);
            this.btnZiyaretciGuncelle.Name = "btnZiyaretciGuncelle";
            this.btnZiyaretciGuncelle.Size = new System.Drawing.Size(213, 82);
            this.btnZiyaretciGuncelle.TabIndex = 24;
            this.btnZiyaretciGuncelle.Text = "Güncelle";
            this.btnZiyaretciGuncelle.UseVisualStyleBackColor = true;
            this.btnZiyaretciGuncelle.Click += new System.EventHandler(this.btnZiyaretciGuncelle_Click_1);
            // 
            // btnZiyaretciSil
            // 
            this.btnZiyaretciSil.Location = new System.Drawing.Point(780, 350);
            this.btnZiyaretciSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnZiyaretciSil.Name = "btnZiyaretciSil";
            this.btnZiyaretciSil.Size = new System.Drawing.Size(213, 82);
            this.btnZiyaretciSil.TabIndex = 23;
            this.btnZiyaretciSil.Text = "Sil";
            this.btnZiyaretciSil.UseVisualStyleBackColor = true;
            this.btnZiyaretciSil.Click += new System.EventHandler(this.btnZiyaretciSil_Click_1);
            // 
            // txtTelefon
            // 
            this.txtTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTelefon.Location = new System.Drawing.Point(675, 226);
            this.txtTelefon.Margin = new System.Windows.Forms.Padding(4);
            this.txtTelefon.MaxLength = 10;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(443, 26);
            this.txtTelefon.TabIndex = 22;
            this.txtTelefon.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTelefon_KeyPress);
            // 
            // txtEposta
            // 
            this.txtEposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEposta.Location = new System.Drawing.Point(675, 286);
            this.txtEposta.Margin = new System.Windows.Forms.Padding(4);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(443, 26);
            this.txtEposta.TabIndex = 21;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSoyad.Location = new System.Drawing.Point(675, 170);
            this.txtSoyad.Margin = new System.Windows.Forms.Padding(4);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(443, 26);
            this.txtSoyad.TabIndex = 20;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(620, 42);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(473, 48);
            this.label6.TabIndex = 19;
            this.label6.Text = "Ziyaretçi Yönetim Paneli";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(493, 226);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 29);
            this.label5.TabIndex = 18;
            this.label5.Text = "Telefon:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(488, 286);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 29);
            this.label4.TabIndex = 17;
            this.label4.Text = "E-Posta:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(505, 170);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 29);
            this.label1.TabIndex = 16;
            this.label1.Text = "Soyad:";
            // 
            // dgvZiyaretciler
            // 
            this.dgvZiyaretciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvZiyaretciler.Location = new System.Drawing.Point(13, 453);
            this.dgvZiyaretciler.Margin = new System.Windows.Forms.Padding(4);
            this.dgvZiyaretciler.Name = "dgvZiyaretciler";
            this.dgvZiyaretciler.RowHeadersWidth = 51;
            this.dgvZiyaretciler.Size = new System.Drawing.Size(1413, 361);
            this.dgvZiyaretciler.TabIndex = 39;
            this.dgvZiyaretciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvZiyaretciler_CellClick);
            // 
            // txtAd
            // 
            this.txtAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAd.Location = new System.Drawing.Point(675, 123);
            this.txtAd.Margin = new System.Windows.Forms.Padding(4);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(443, 26);
            this.txtAd.TabIndex = 40;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(547, 118);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 29);
            this.label3.TabIndex = 41;
            this.label3.Text = "Ad:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(1126, 232);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 17);
            this.label2.TabIndex = 42;
            this.label2.Text = "(0 Yazmayınız)";
            // 
            // frmZiyaretçiler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.dgvZiyaretciler);
            this.Controls.Add(this.btnZiyaretciEkle);
            this.Controls.Add(this.btnZiyaretciGuncelle);
            this.Controls.Add(this.btnZiyaretciSil);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtEposta);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmZiyaretçiler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmZiyaretçi";
            this.Load += new System.EventHandler(this.frmZiyaretçiler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvZiyaretciler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnZiyaretciEkle;
        private System.Windows.Forms.Button btnZiyaretciGuncelle;
        private System.Windows.Forms.Button btnZiyaretciSil;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvZiyaretciler;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}