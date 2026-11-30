namespace KutuphaneOtomasyonu
{
    partial class MainDashboardForm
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.panelSeparator = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblWelcomeTitle = new System.Windows.Forms.Label();
            this.lblWelcomeDesc = new System.Windows.Forms.Label();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.btnKitaplar = new System.Windows.Forms.Button();
            this.btnKullanicilar = new System.Windows.Forms.Button();
            this.btnProfilim = new System.Windows.Forms.Button();
            this.btnHakkinda = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.panelSidebar.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();

            // ===== SIDEBAR =====
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(22, 29, 42);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Size = new System.Drawing.Size(240, 500);
            this.panelSidebar.Padding = new System.Windows.Forms.Padding(0, 20, 0, 20);
            this.panelSidebar.Controls.Add(this.btnCikis);
            this.panelSidebar.Controls.Add(this.btnHakkinda);
            this.panelSidebar.Controls.Add(this.btnProfilim);
            this.panelSidebar.Controls.Add(this.btnAnaSayfa);
            this.panelSidebar.Controls.Add(this.btnKullanicilar);
            this.panelSidebar.Controls.Add(this.btnKitaplar);
            this.panelSidebar.Controls.Add(this.panelSeparator);
            this.panelSidebar.Controls.Add(this.lblHosgeldin);
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.pbLogo);

            // pbLogo
            string dashboardLogoPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo_transparent.png");
            if (System.IO.File.Exists(dashboardLogoPath))
            {
                this.pbLogo.Image = System.Drawing.Image.FromFile(dashboardLogoPath);
            }
            this.pbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pbLogo.Location = new System.Drawing.Point(30, 10);
            this.pbLogo.Size = new System.Drawing.Size(180, 80);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // lblLogo
            this.lblLogo.Visible = false;

            // lblHosgeldin
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblHosgeldin.Location = new System.Drawing.Point(0, 98);
            this.lblHosgeldin.Size = new System.Drawing.Size(240, 20);
            this.lblHosgeldin.Text = "Hoşgeldin, Kullanıcı";
            this.lblHosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panelSeparator - düz çizgi (solid line)
            this.panelSeparator.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.panelSeparator.Location = new System.Drawing.Point(20, 125);
            this.panelSeparator.Size = new System.Drawing.Size(200, 1);

            // btnAnaSayfa
            this.btnAnaSayfa.BackColor = System.Drawing.Color.Transparent;
            this.btnAnaSayfa.FlatAppearance.BorderSize = 0;
            this.btnAnaSayfa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.btnAnaSayfa.TabStop = false;
            this.btnAnaSayfa.Location = new System.Drawing.Point(0, 140);
            this.btnAnaSayfa.Size = new System.Drawing.Size(240, 48);
            this.btnAnaSayfa.Text = "🏠  Ana Sayfa";
            this.btnAnaSayfa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnaSayfa.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnAnaSayfa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);

            // btnProfilim
            this.btnProfilim.BackColor = System.Drawing.Color.Transparent;
            this.btnProfilim.FlatAppearance.BorderSize = 0;
            this.btnProfilim.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.btnProfilim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfilim.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnProfilim.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.btnProfilim.TabStop = false;
            this.btnProfilim.Location = new System.Drawing.Point(0, 190);
            this.btnProfilim.Size = new System.Drawing.Size(240, 48);
            this.btnProfilim.Text = "👤  Profilim";
            this.btnProfilim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfilim.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnProfilim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfilim.Click += new System.EventHandler(this.btnProfilim_Click);

            // btnKitaplar
            this.btnKitaplar.BackColor = System.Drawing.Color.Transparent;
            this.btnKitaplar.FlatAppearance.BorderSize = 0;
            this.btnKitaplar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.btnKitaplar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitaplar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnKitaplar.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.btnKitaplar.TabStop = false;
            this.btnKitaplar.Location = new System.Drawing.Point(0, 240);
            this.btnKitaplar.Size = new System.Drawing.Size(240, 48);
            this.btnKitaplar.Text = "📚  Kitap İşlemleri";
            this.btnKitaplar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKitaplar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnKitaplar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKitaplar.Click += new System.EventHandler(this.btnKitaplar_Click);

            // btnKullanicilar
            this.btnKullanicilar.BackColor = System.Drawing.Color.Transparent;
            this.btnKullanicilar.FlatAppearance.BorderSize = 0;
            this.btnKullanicilar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.btnKullanicilar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullanicilar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnKullanicilar.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.btnKullanicilar.TabStop = false;
            this.btnKullanicilar.Location = new System.Drawing.Point(0, 290);
            this.btnKullanicilar.Size = new System.Drawing.Size(240, 48);
            this.btnKullanicilar.Text = "👥  Kullanıcı Takibi";
            this.btnKullanicilar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKullanicilar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnKullanicilar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKullanicilar.Click += new System.EventHandler(this.btnKullanicilar_Click);

            // btnHakkinda
            this.btnHakkinda.BackColor = System.Drawing.Color.Transparent;
            this.btnHakkinda.FlatAppearance.BorderSize = 0;
            this.btnHakkinda.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.btnHakkinda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHakkinda.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnHakkinda.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.btnHakkinda.TabStop = false;
            this.btnHakkinda.Location = new System.Drawing.Point(0, 290);
            this.btnHakkinda.Size = new System.Drawing.Size(240, 48);
            this.btnHakkinda.Text = "Hakkımızda";
            this.btnHakkinda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHakkinda.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnHakkinda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHakkinda.Click += new System.EventHandler(this.btnHakkinda_Click);

            // btnCikis
            this.btnCikis.BackColor = System.Drawing.Color.Transparent;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(80, 40, 40);
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnCikis.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnCikis.TabStop = false;
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikis.Size = new System.Drawing.Size(240, 48);
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            // ===== CONTENT AREA =====
            this.panelDashboardMain = new System.Windows.Forms.Panel();
            this.panelSubHeader = new System.Windows.Forms.Panel();
            this.panelSubContent = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();

            this.panelContent.BackColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Padding = new System.Windows.Forms.Padding(0);
            this.panelContent.Controls.Add(this.panelSubContent);
            this.panelContent.Controls.Add(this.panelSubHeader);
            this.panelContent.Controls.Add(this.panelDashboardMain);

            // panelDashboardMain - uses TableLayoutPanel for proper resizing
            this.panelDashboardMain.BackColor = System.Drawing.Color.Transparent;
            this.panelDashboardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDashboardMain.Padding = new System.Windows.Forms.Padding(25, 15, 25, 15);

            // === TableLayoutPanel for dashboard content ===
            this.tlpDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDashboard.ColumnCount = 1;
            this.tlpDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboard.RowCount = 5;
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));   // Title row
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));   // Search bar row
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));   // Genre buttons row
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));   // Selected genre label
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));   // Book grid (fills rest)
            this.tlpDashboard.BackColor = System.Drawing.Color.Transparent;

            // lblWelcomeTitle
            this.lblWelcomeTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeTitle.ForeColor = System.Drawing.Color.White;
            this.lblWelcomeTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWelcomeTitle.Text = "Akıllı Kütüphane";
            this.lblWelcomeTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblWelcomeTitle.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);

            // panelSearchBox - search bar container
            this.panelSearchBox = new System.Windows.Forms.Panel();
            this.panelSearchBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSearchBox.BackColor = System.Drawing.Color.Transparent;
            this.panelSearchBox.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);

            // txtArama - search textbox
            this.txtArama = new System.Windows.Forms.TextBox();
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtArama.BackColor = System.Drawing.Color.FromArgb(28, 35, 50);
            this.txtArama.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.txtArama.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtArama.Text = "\uD83D\uDD0D  Kitap, yazar veya yayınevi ara...";
            this.txtArama.Size = new System.Drawing.Size(500, 30);
            this.txtArama.Location = new System.Drawing.Point(15, 6);
            this.txtArama.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Top;

            // panelSearchInner - rounded border container
            this.panelSearchInner = new System.Windows.Forms.Panel();
            this.panelSearchInner.BackColor = System.Drawing.Color.FromArgb(28, 35, 50);
            this.panelSearchInner.Size = new System.Drawing.Size(520, 38);
            this.panelSearchInner.Location = new System.Drawing.Point(5, 3);
            this.panelSearchInner.Controls.Add(this.txtArama);
            this.panelSearchInner.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSearchInner_Paint);
            this.panelSearchBox.Controls.Add(this.panelSearchInner);

            // panelTurButtons - genre filter buttons container
            this.panelTurButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTurButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTurButtons.AutoSize = false;
            this.panelTurButtons.WrapContents = true;
            this.panelTurButtons.BackColor = System.Drawing.Color.Transparent;
            this.panelTurButtons.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);

            // lblSeciliTur - selected genre label
            this.lblSeciliTur = new System.Windows.Forms.Label();
            this.lblSeciliTur.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSeciliTur.ForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.lblSeciliTur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSeciliTur.Text = "📚 Tüm Kitaplar";
            this.lblSeciliTur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSeciliTur.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);

            // panelKitapGrid - book cards container
            this.panelKitapGrid = new System.Windows.Forms.FlowLayoutPanel();
            this.panelKitapGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKitapGrid.AutoScroll = true;
            this.panelKitapGrid.WrapContents = true;
            this.panelKitapGrid.BackColor = System.Drawing.Color.Transparent;
            this.panelKitapGrid.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);

            // Add controls to TableLayoutPanel
            this.tlpDashboard.Controls.Add(this.lblWelcomeTitle, 0, 0);
            this.tlpDashboard.Controls.Add(this.panelSearchBox, 0, 1);
            this.tlpDashboard.Controls.Add(this.panelTurButtons, 0, 2);
            this.tlpDashboard.Controls.Add(this.lblSeciliTur, 0, 3);
            this.tlpDashboard.Controls.Add(this.panelKitapGrid, 0, 4);

            this.panelDashboardMain.Controls.Add(this.tlpDashboard);

            // btnBack
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.btnBack.Location = new System.Drawing.Point(0, 12);
            this.btnBack.Size = new System.Drawing.Size(150, 35);
            this.btnBack.Text = "←  Geri Dön";
            this.btnBack.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // panelSubHeader
            this.panelSubHeader.BackColor = System.Drawing.Color.Transparent;
            this.panelSubHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSubHeader.Height = 60;
            this.panelSubHeader.Visible = false;
            this.panelSubHeader.Controls.Add(this.btnBack);

            // panelSubContent
            this.panelSubContent.BackColor = System.Drawing.Color.Transparent;
            this.panelSubContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSubContent.Visible = false;

            // MainDashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Akıllı Kütüphane - Ana Menü";
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Panel panelSeparator;
        private System.Windows.Forms.Label lblWelcomeTitle;
        private System.Windows.Forms.Label lblWelcomeDesc;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Button btnKitaplar;
        private System.Windows.Forms.Button btnKullanicilar;
        private System.Windows.Forms.Button btnProfilim;
        private System.Windows.Forms.Button btnHakkinda;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Panel panelDashboardMain;
        private System.Windows.Forms.Panel panelSubHeader;
        private System.Windows.Forms.Panel panelSubContent;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.TableLayoutPanel tlpDashboard;
        private System.Windows.Forms.FlowLayoutPanel panelTurButtons;
        private System.Windows.Forms.Label lblSeciliTur;
        private System.Windows.Forms.FlowLayoutPanel panelKitapGrid;
        private System.Windows.Forms.Panel panelSearchBox;
        private System.Windows.Forms.Panel panelSearchInner;
        private System.Windows.Forms.TextBox txtArama;
    }
}
