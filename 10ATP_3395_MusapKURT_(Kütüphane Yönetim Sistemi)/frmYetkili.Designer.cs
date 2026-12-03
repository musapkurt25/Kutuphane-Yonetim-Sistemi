namespace _10ATP_3395_MusapKURT__Kütüphane_Yönetim_Sistemi_
{
    partial class frmYetkili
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnEmanet = new System.Windows.Forms.Button();
            this.btnKitap = new System.Windows.Forms.Button();
            this.btnMusteri = new System.Windows.Forms.Button();
            this.btnCikıs = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelIcerik = new System.Windows.Forms.Panel();
            this.panelMenu.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panelMenu.Controls.Add(this.btnEmanet);
            this.panelMenu.Controls.Add(this.btnKitap);
            this.panelMenu.Controls.Add(this.btnMusteri);
            this.panelMenu.Controls.Add(this.btnCikıs);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(220, 721);
            this.panelMenu.TabIndex = 1;
            // 
            // btnEmanet
            // 
            this.btnEmanet.Location = new System.Drawing.Point(0, 220);
            this.btnEmanet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEmanet.Name = "btnEmanet";
            this.btnEmanet.Size = new System.Drawing.Size(220, 60);
            this.btnEmanet.TabIndex = 6;
            this.btnEmanet.Text = "Emanet İşlemleri";
            this.btnEmanet.UseVisualStyleBackColor = true;
            this.btnEmanet.Click += new System.EventHandler(this.btnEmanet_Click);
            // 
            // btnKitap
            // 
            this.btnKitap.Location = new System.Drawing.Point(0, 100);
            this.btnKitap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKitap.Name = "btnKitap";
            this.btnKitap.Size = new System.Drawing.Size(220, 60);
            this.btnKitap.TabIndex = 2;
            this.btnKitap.Text = "Kitap İşlemleri";
            this.btnKitap.UseVisualStyleBackColor = true;
            this.btnKitap.Click += new System.EventHandler(this.btnKitap_Click);
            // 
            // btnMusteri
            // 
            this.btnMusteri.Location = new System.Drawing.Point(0, 160);
            this.btnMusteri.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(220, 60);
            this.btnMusteri.TabIndex = 3;
            this.btnMusteri.Text = "Ziyaretçi İşlemleri\n";
            this.btnMusteri.UseVisualStyleBackColor = true;
            this.btnMusteri.Click += new System.EventHandler(this.btnMusteri_Click);
            // 
            // btnCikıs
            // 
            this.btnCikıs.Location = new System.Drawing.Point(0, 680);
            this.btnCikıs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCikıs.Name = "btnCikıs";
            this.btnCikıs.Size = new System.Drawing.Size(229, 50);
            this.btnCikıs.TabIndex = 4;
            this.btnCikıs.Text = "Çıkış";
            this.btnCikıs.UseVisualStyleBackColor = true;
            this.btnCikıs.Click += new System.EventHandler(this.btnCikıs_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.panelIcerik);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(220, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1128, 721);
            this.panelMain.TabIndex = 5;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint);
            // 
            // panelIcerik
            // 
            this.panelIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelIcerik.Location = new System.Drawing.Point(0, 0);
            this.panelIcerik.Name = "panelIcerik";
            this.panelIcerik.Size = new System.Drawing.Size(1128, 721);
            this.panelIcerik.TabIndex = 0;
            this.panelIcerik.Paint += new System.Windows.Forms.PaintEventHandler(this.panelIcerik_Paint);
            // 
            // frmYetkili
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1348, 721);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelMenu);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmYetkili";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmYetkili";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmYetkili_FormClosed);
            this.Load += new System.EventHandler(this.frmYetkili_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnKitap;
        private System.Windows.Forms.Button btnMusteri;
        private System.Windows.Forms.Button btnCikıs;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnEmanet;
        private System.Windows.Forms.Panel panelIcerik;
    }
}