namespace KutuphaneOtomasyonu
{
    partial class AdminUsersForm
    {
        private System.ComponentModel.IContainer components = null;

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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.lblSidebarTitle = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.panelAd = new System.Windows.Forms.Panel();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.panelSoyad = new System.Windows.Forms.Panel();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.panelRol = new System.Windows.Forms.Panel();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.lblCeza = new System.Windows.Forms.Label();
            this.panelCeza = new System.Windows.Forms.Panel();
            this.txtCeza = new System.Windows.Forms.TextBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnCezayiSifirla = new System.Windows.Forms.Button();
            this.btnKitapIade = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.panelSidebar.SuspendLayout();
            this.panelAd.SuspendLayout();
            this.panelSoyad.SuspendLayout();
            this.panelRol.SuspendLayout();
            this.panelCeza.SuspendLayout();
            this.SuspendLayout();

            // label1
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(25, 18);
            this.label1.Size = new System.Drawing.Size(550, 35);
            this.label1.Text = "👥 Kullanıcı Listesi ve Ödünç Durumları";

            // dgvUsers
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.BackgroundColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUsers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(42, 51, 68);

            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.dgvUsers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUsers.ColumnHeadersHeight = 42;
            this.dgvUsers.EnableHeadersVisualStyles = false;

            rowStyle.BackColor = System.Drawing.Color.FromArgb(24, 31, 44);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 230);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            rowStyle.SelectionForeColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvUsers.RowsDefaultCellStyle = rowStyle;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            altRowStyle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 230);
            altRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            altRowStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvUsers.AlternatingRowsDefaultCellStyle = altRowStyle;

            this.dgvUsers.Location = new System.Drawing.Point(25, 65);
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 36;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(710, 500);
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(22, 29, 42);
            this.panelSidebar.Controls.Add(this.lblSidebarTitle);
            this.panelSidebar.Controls.Add(this.lblAd);
            this.panelSidebar.Controls.Add(this.panelAd);
            this.panelSidebar.Controls.Add(this.lblSoyad);
            this.panelSidebar.Controls.Add(this.panelSoyad);
            this.panelSidebar.Controls.Add(this.lblRol);
            this.panelSidebar.Controls.Add(this.panelRol);
            this.panelSidebar.Controls.Add(this.lblCeza);
            this.panelSidebar.Controls.Add(this.panelCeza);
            this.panelSidebar.Controls.Add(this.btnGuncelle);
            this.panelSidebar.Controls.Add(this.btnCezayiSifirla);
            this.panelSidebar.Controls.Add(this.btnKitapIade);
            this.panelSidebar.Controls.Add(this.btnSil);
            this.panelSidebar.Controls.Add(this.btnKapat);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSidebar.Location = new System.Drawing.Point(760, 0);
            this.panelSidebar.Size = new System.Drawing.Size(340, 600);

            // lblSidebarTitle
            this.lblSidebarTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSidebarTitle.ForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.lblSidebarTitle.Location = new System.Drawing.Point(20, 20);
            this.lblSidebarTitle.Size = new System.Drawing.Size(300, 30);
            this.lblSidebarTitle.Text = "👤 Kullanıcı İşlemleri";

            // lblAd
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblAd.Location = new System.Drawing.Point(20, 65);
            this.lblAd.Size = new System.Drawing.Size(300, 20);
            this.lblAd.Text = "Adı";

            // panelAd
            this.panelAd.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.panelAd.Controls.Add(this.txtAd);
            this.panelAd.Location = new System.Drawing.Point(20, 85);
            this.panelAd.Size = new System.Drawing.Size(300, 36);

            // txtAd
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAd.ForeColor = System.Drawing.Color.White;
            this.txtAd.Location = new System.Drawing.Point(10, 8);
            this.txtAd.Size = new System.Drawing.Size(280, 20);

            // lblSoyad
            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblSoyad.Location = new System.Drawing.Point(20, 130);
            this.lblSoyad.Size = new System.Drawing.Size(300, 20);
            this.lblSoyad.Text = "Soyadı";

            // panelSoyad
            this.panelSoyad.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.panelSoyad.Controls.Add(this.txtSoyad);
            this.panelSoyad.Location = new System.Drawing.Point(20, 150);
            this.panelSoyad.Size = new System.Drawing.Size(300, 36);

            // txtSoyad
            this.txtSoyad.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSoyad.ForeColor = System.Drawing.Color.White;
            this.txtSoyad.Location = new System.Drawing.Point(10, 8);
            this.txtSoyad.Size = new System.Drawing.Size(280, 20);

            // lblRol
            this.lblRol.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRol.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblRol.Location = new System.Drawing.Point(20, 195);
            this.lblRol.Size = new System.Drawing.Size(300, 20);
            this.lblRol.Text = "Rolü";

            // panelRol
            this.panelRol.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.panelRol.Controls.Add(this.cmbRol);
            this.panelRol.Location = new System.Drawing.Point(20, 215);
            this.panelRol.Size = new System.Drawing.Size(300, 36);

            // cmbRol
            this.cmbRol.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.cmbRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRol.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbRol.ForeColor = System.Drawing.Color.White;
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.Location = new System.Drawing.Point(8, 5);
            this.cmbRol.Size = new System.Drawing.Size(284, 28);
            this.cmbRol.Items.AddRange(new object[] { "Uye", "Admin" });

            // lblCeza
            this.lblCeza.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCeza.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblCeza.Location = new System.Drawing.Point(20, 260);
            this.lblCeza.Size = new System.Drawing.Size(300, 20);
            this.lblCeza.Text = "Toplam Ceza (TL)";

            // panelCeza
            this.panelCeza.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.panelCeza.Controls.Add(this.txtCeza);
            this.panelCeza.Location = new System.Drawing.Point(20, 280);
            this.panelCeza.Size = new System.Drawing.Size(300, 36);

            // txtCeza
            this.txtCeza.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtCeza.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCeza.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCeza.ForeColor = System.Drawing.Color.White;
            this.txtCeza.Location = new System.Drawing.Point(10, 8);
            this.txtCeza.Size = new System.Drawing.Size(280, 20);

            // btnGuncelle
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(20, 335);
            this.btnGuncelle.Size = new System.Drawing.Size(300, 35);
            this.btnGuncelle.Text = "💾 Değişiklikleri Kaydet";
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            // btnCezayiSifirla
            this.btnCezayiSifirla.BackColor = System.Drawing.Color.FromArgb(243, 156, 18);
            this.btnCezayiSifirla.FlatAppearance.BorderSize = 0;
            this.btnCezayiSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCezayiSifirla.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCezayiSifirla.ForeColor = System.Drawing.Color.White;
            this.btnCezayiSifirla.Location = new System.Drawing.Point(20, 380);
            this.btnCezayiSifirla.Size = new System.Drawing.Size(300, 35);
            this.btnCezayiSifirla.Text = "❌ Cezayı Sıfırla";
            this.btnCezayiSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCezayiSifirla.Click += new System.EventHandler(this.btnCezayiSifirla_Click);

            // btnKitapIade
            this.btnKitapIade.BackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.btnKitapIade.FlatAppearance.BorderSize = 0;
            this.btnKitapIade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitapIade.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKitapIade.ForeColor = System.Drawing.Color.White;
            this.btnKitapIade.Location = new System.Drawing.Point(20, 425);
            this.btnKitapIade.Size = new System.Drawing.Size(300, 35);
            this.btnKitapIade.Text = "📕 Ödünç Kitapları Gör / İade Al";
            this.btnKitapIade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKitapIade.Click += new System.EventHandler(this.btnKitapIade_Click);

            // btnSil
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(20, 470);
            this.btnSil.Size = new System.Drawing.Size(300, 35);
            this.btnSil.Text = "🗑 Kullanıcıyı Sil";
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(58, 69, 86);
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(20, 540);
            this.btnKapat.Size = new System.Drawing.Size(300, 40);
            this.btnKapat.Text = "✕ Kapat";
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            // AdminUsersForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvUsers);
            this.Name = "AdminUsersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kullanıcı Yönetimi - Admin";
            this.Load += new System.EventHandler(this.AdminUsersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            this.panelAd.ResumeLayout(false);
            this.panelAd.PerformLayout();
            this.panelSoyad.ResumeLayout(false);
            this.panelSoyad.PerformLayout();
            this.panelRol.ResumeLayout(false);
            this.panelCeza.ResumeLayout(false);
            this.panelCeza.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label lblSidebarTitle;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Panel panelAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Panel panelSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.Panel panelRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Label lblCeza;
        private System.Windows.Forms.Panel panelCeza;
        private System.Windows.Forms.TextBox txtCeza;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnCezayiSifirla;
        private System.Windows.Forms.Button btnKitapIade;
        private System.Windows.Forms.Button btnKapat;
    }
}
