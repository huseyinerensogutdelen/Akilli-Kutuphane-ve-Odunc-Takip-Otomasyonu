namespace KutuphaneOtomasyonu
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSubtitle;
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
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();

            // panelCard
            this.panelCard.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            this.panelCard.Location = new System.Drawing.Point(40, 40);
            this.panelCard.Size = new System.Drawing.Size(370, 430);
            this.panelCard.Controls.Add(this.pbLogo);
            this.panelCard.Controls.Add(this.label3);
            this.panelCard.Controls.Add(this.lblSubtitle);
            this.panelCard.Controls.Add(this.label1);
            this.panelCard.Controls.Add(this.txtKullaniciAdi);
            this.panelCard.Controls.Add(this.label2);
            this.panelCard.Controls.Add(this.txtSifre);
            this.panelCard.Controls.Add(this.btnGiris);
            this.panelCard.Controls.Add(this.btnKayitOl);

            // pbLogo
            string loginLogoPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo_transparent.png");
            if (System.IO.File.Exists(loginLogoPath))
            {
                this.pbLogo.Image = System.Drawing.Image.FromFile(loginLogoPath);
            }
            this.pbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pbLogo.Location = new System.Drawing.Point(35, 10);
            this.pbLogo.Size = new System.Drawing.Size(300, 130);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // label3 - Title
            this.label3.Visible = false;

            // lblSubtitle
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblSubtitle.Location = new System.Drawing.Point(25, 138);
            this.lblSubtitle.Size = new System.Drawing.Size(320, 22);
            this.lblSubtitle.Text = "Hesabınıza giriş yapın";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label1.Location = new System.Drawing.Point(45, 172);
            this.label1.Text = "Kullanıcı Adı";

            // txtKullaniciAdi
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(45, 195);
            this.txtKullaniciAdi.Size = new System.Drawing.Size(280, 29);
            this.txtKullaniciAdi.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtKullaniciAdi.ForeColor = System.Drawing.Color.White;
            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKullaniciAdi.TabIndex = 0;

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label2.Location = new System.Drawing.Point(45, 237);
            this.label2.Text = "Şifre";

            // txtSifre
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSifre.Location = new System.Drawing.Point(45, 260);
            this.txtSifre.Size = new System.Drawing.Size(280, 29);
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtSifre.ForeColor = System.Drawing.Color.White;
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.TabIndex = 1;

            // btnGiris
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(45, 310);
            this.btnGiris.Size = new System.Drawing.Size(280, 45);
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

            // btnKayitOl
            this.btnKayitOl.BackColor = System.Drawing.Color.Transparent;
            this.btnKayitOl.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.btnKayitOl.FlatAppearance.BorderSize = 1;
            this.btnKayitOl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayitOl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnKayitOl.ForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.btnKayitOl.Location = new System.Drawing.Point(45, 365);
            this.btnKayitOl.Size = new System.Drawing.Size(280, 35);
            this.btnKayitOl.TabIndex = 3;
            this.btnKayitOl.Text = "Hesabınız yok mu? Kayıt Olun";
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
            this.btnClose.Location = new System.Drawing.Point(400, 10);
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += (s, e) => System.Windows.Forms.Application.Exit();

            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.ClientSize = new System.Drawing.Size(450, 510);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panelCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "Akıllı Kütüphane - Giriş";
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
