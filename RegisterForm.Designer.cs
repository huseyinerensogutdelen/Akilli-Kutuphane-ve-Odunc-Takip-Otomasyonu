namespace KutuphaneOtomasyonu
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pbLogo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCard = new System.Windows.Forms.Panel();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();

            // panelCard
            this.panelCard.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            this.panelCard.Location = new System.Drawing.Point(30, 30);
            this.panelCard.Size = new System.Drawing.Size(340, 480);
            this.panelCard.Controls.Add(this.pbLogo);
            this.panelCard.Controls.Add(this.lblTitle);
            this.panelCard.Controls.Add(this.label1);
            this.panelCard.Controls.Add(this.txtAd);
            this.panelCard.Controls.Add(this.label2);
            this.panelCard.Controls.Add(this.txtSoyad);
            this.panelCard.Controls.Add(this.label3);
            this.panelCard.Controls.Add(this.txtKullaniciAdi);
            this.panelCard.Controls.Add(this.label4);
            this.panelCard.Controls.Add(this.txtSifre);
            this.panelCard.Controls.Add(this.btnKayitOl);

            // pbLogo
            string registerLogoPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo_transparent.png");
            if (System.IO.File.Exists(registerLogoPath))
            {
                this.pbLogo.Image = System.Drawing.Image.FromFile(registerLogoPath);
            }
            this.pbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pbLogo.Location = new System.Drawing.Point(30, 10);
            this.pbLogo.Size = new System.Drawing.Size(280, 90);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 105);
            this.lblTitle.Size = new System.Drawing.Size(300, 25);
            this.lblTitle.Text = "Yeni Üye Kaydı";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // label1 - Ad
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label1.Location = new System.Drawing.Point(30, 140);
            this.label1.Text = "Ad";

            // txtAd
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtAd.Location = new System.Drawing.Point(30, 162);
            this.txtAd.Size = new System.Drawing.Size(280, 29);
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtAd.ForeColor = System.Drawing.Color.White;
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.TabIndex = 0;

            // label2 - Soyad
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label2.Location = new System.Drawing.Point(30, 201);
            this.label2.Text = "Soyad";

            // txtSoyad
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSoyad.Location = new System.Drawing.Point(30, 223);
            this.txtSoyad.Size = new System.Drawing.Size(280, 29);
            this.txtSoyad.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtSoyad.ForeColor = System.Drawing.Color.White;
            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.TabIndex = 1;

            // label3 - Kullanıcı Adı
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label3.Location = new System.Drawing.Point(30, 262);
            this.label3.Text = "Kullanıcı Adı";

            // txtKullaniciAdi
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(30, 284);
            this.txtKullaniciAdi.Size = new System.Drawing.Size(280, 29);
            this.txtKullaniciAdi.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtKullaniciAdi.ForeColor = System.Drawing.Color.White;
            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKullaniciAdi.TabIndex = 2;

            // label4 - Şifre
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label4.Location = new System.Drawing.Point(30, 323);
            this.label4.Text = "Şifre";

            // txtSifre
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSifre.Location = new System.Drawing.Point(30, 345);
            this.txtSifre.Size = new System.Drawing.Size(280, 29);
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtSifre.ForeColor = System.Drawing.Color.White;
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.TabIndex = 3;

            // btnKayitOl
            this.btnKayitOl.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnKayitOl.FlatAppearance.BorderSize = 0;
            this.btnKayitOl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayitOl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnKayitOl.ForeColor = System.Drawing.Color.White;
            this.btnKayitOl.Location = new System.Drawing.Point(30, 405);
            this.btnKayitOl.Size = new System.Drawing.Size(280, 45);
            this.btnKayitOl.TabIndex = 4;
            this.btnKayitOl.Text = "Kayıt Ol";
            this.btnKayitOl.UseVisualStyleBackColor = false;
            this.btnKayitOl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click);

            // btnClose
            this.btnClose.Text = "✕";
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Size = new System.Drawing.Size(40, 40);
            this.btnClose.Location = new System.Drawing.Point(350, 10);
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += (s, e) => this.Close();

            // RegisterForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.ClientSize = new System.Drawing.Size(400, 540);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panelCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RegisterForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "Yeni Üye Kaydı";
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
