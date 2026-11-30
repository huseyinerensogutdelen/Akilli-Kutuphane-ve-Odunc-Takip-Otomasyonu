using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class MainDashboardForm : Form
    {
        private int _kullaniciId;
        private string _rol;
        private string _ad;
        private string _seciliTur = "";
        private Button _seciliTurButton = null;
        private Panel _panelSozlukUyari;
        private Button btnIstatistiklerim;
        private string _aramaPlaceholder = "🔍  Kitap, yazar veya yayınevi ara...";

        // Genre emoji + color mapping
        public static readonly Dictionary<string, (string emoji, Color color)> TurBilgileri = new Dictionary<string, (string, Color)>
        {
            { "Tümü",         ("📚", Color.FromArgb(79, 140, 255)) },
            { "Roman",        ("📖", Color.FromArgb(46, 204, 113)) },
            { "Klasik",       ("🏛️", Color.FromArgb(155, 89, 182)) },
            { "Distopya",     ("🌑", Color.FromArgb(231, 76, 60)) },
            { "Bilim Kurgu",  ("🚀", Color.FromArgb(52, 152, 219)) },
            { "Şiir",         ("✒️", Color.FromArgb(241, 196, 15)) },
            { "Tarih",        ("🏰", Color.FromArgb(230, 126, 34)) },
            { "Felsefe",      ("💭", Color.FromArgb(26, 188, 156)) },
            { "Polisiye",     ("🔍", Color.FromArgb(192, 57, 43)) },
            { "Sözlük",       ("📘", Color.FromArgb(41, 128, 185)) },
            { "Genel",        ("📗", Color.FromArgb(127, 140, 141)) }
        };

        public MainDashboardForm(int kullaniciId, string rol, string ad)
        {
            InitializeComponent();
            DatabaseHelper.SetFormIcon(this);
            _kullaniciId = kullaniciId;
            _rol = rol;
            _ad = ad;
            
            this.KeyPreview = true;
            this.KeyDown += MainDashboardForm_KeyDown;
        }

        private void MainDashboardForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                if (this.FormBorderStyle == FormBorderStyle.None)
                {
                    this.FormBorderStyle = FormBorderStyle.Sizable;
                    this.WindowState = FormWindowState.Normal;
                }
                else
                {
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.WindowState = FormWindowState.Maximized;
                }
            }
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = $"Hoşgeldin, {_ad}\n({_rol})";
            lblHosgeldin.Height = 40;
            
            int currentY = 190; // Butonların başlangıç Y koordinatı

            // Çizgiyi butonların hemen üzerine yerleştir
            panelSeparator.Location = new Point(20, currentY - 20);

            // Ana Sayfa butonu - her zaman en üstte
            btnAnaSayfa.Location = new Point(0, currentY);
            currentY += 50;

            if (_rol == "Uye")
            {
                // Üye için: Ana Sayfa, Profilim, İstatistiklerim (Hakkında + Çıkış alt kısımda)
                btnKullanicilar.Visible = false;
                btnKitaplar.Visible = false;

                btnProfilim.Location = new Point(0, currentY);
                currentY += 50;

                btnIstatistiklerim = new Button();
                btnIstatistiklerim.BackColor = Color.Transparent;
                btnIstatistiklerim.FlatAppearance.BorderSize = 0;
                btnIstatistiklerim.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 51, 68);
                btnIstatistiklerim.FlatStyle = FlatStyle.Flat;
                btnIstatistiklerim.Font = new Font("Segoe UI", 11F);
                btnIstatistiklerim.ForeColor = Color.FromArgb(200, 210, 220);
                btnIstatistiklerim.TabStop = false;
                btnIstatistiklerim.Location = new Point(0, currentY);
                btnIstatistiklerim.Size = new Size(240, 48);
                btnIstatistiklerim.Text = "📊  İstatistiklerim";
                btnIstatistiklerim.TextAlign = ContentAlignment.MiddleLeft;
                btnIstatistiklerim.Padding = new Padding(20, 0, 0, 0);
                btnIstatistiklerim.Cursor = Cursors.Hand;
                btnIstatistiklerim.Click += new EventHandler(btnIstatistiklerim_Click);

                panelSidebar.Controls.Add(btnIstatistiklerim);
                currentY += 50;
            }
            else if (_rol == "Admin")
            {
                // Admin için: Ana Sayfa, Kitap İşlemleri, Kullanıcı Takibi, (Hakkında + Çıkış alt kısımda)
                btnProfilim.Visible = false;

                btnKitaplar.Location = new Point(0, currentY);
                currentY += 50;
                btnKullanicilar.Location = new Point(0, currentY);
                currentY += 50;

                // Sistem İstatistikleri butonu (Admin)
                Button btnAdminStats = new Button();
                btnAdminStats.Size = new Size(240, 48);
                btnAdminStats.Location = new Point(0, currentY);
                btnAdminStats.BackColor = Color.Transparent;
                btnAdminStats.FlatAppearance.BorderSize = 0;
                btnAdminStats.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 51, 68);
                btnAdminStats.FlatStyle = FlatStyle.Flat;
                btnAdminStats.Font = new Font("Segoe UI", 11F);
                btnAdminStats.ForeColor = Color.FromArgb(200, 210, 220);
                btnAdminStats.TabStop = false;
                btnAdminStats.Text = "📊  Sistem İstatistikleri";
                btnAdminStats.TextAlign = ContentAlignment.MiddleLeft;
                btnAdminStats.Padding = new Padding(20, 0, 0, 0);
                btnAdminStats.Cursor = Cursors.Hand;
                btnAdminStats.Click += new EventHandler(btnAdminStats_Click);
                panelSidebar.Controls.Add(btnAdminStats);
                currentY += 50;
            }

            // Hakkında butonunu Çıkış Yap'ın hemen üstüne sabitliyoruz
            btnHakkinda.Dock = DockStyle.None;
            btnHakkinda.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCikis.Dock = DockStyle.None;
            btnCikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Pozisyonları form resize'da hesaplanacak şekilde ayarla
            RepositionBottomButtons();
            this.panelSidebar.Resize += (s, ev) => RepositionBottomButtons();

            // Ensure window is maximized on load
            this.WindowState = FormWindowState.Maximized;

            // Sözlük uyarı paneli
            _panelSozlukUyari = new Panel();
            _panelSozlukUyari.Height = 40;
            _panelSozlukUyari.Dock = DockStyle.Bottom;
            _panelSozlukUyari.BackColor = Color.FromArgb(192, 57, 43);
            _panelSozlukUyari.Visible = false;

            Label lblUyari = new Label();
            lblUyari.Text = "⚠️ UYARI: Sözlük türündeki kitapların iade süresi 6 saattir. 6 saati geçen her saat başı 50 TL ceza işler!";
            lblUyari.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblUyari.ForeColor = Color.White;
            lblUyari.TextAlign = ContentAlignment.MiddleCenter;
            lblUyari.Dock = DockStyle.Fill;
            _panelSozlukUyari.Controls.Add(lblUyari);

            panelDashboardMain.Controls.Add(_panelSozlukUyari);
            _panelSozlukUyari.BringToFront();

            // Seed Sözlük
            DataTable dtSozluk = DatabaseHelper.GetKitaplar("", "Sözlük");
            if (dtSozluk.Rows.Count == 0)
            {
                DatabaseHelper.KitapEkle("978-0199571123", "Oxford English Dictionary", "Oxford University", 1200, "Oxford", 2010, 5, "Sözlük");
                DatabaseHelper.KitapEkle("978-9751600707", "Türkçe Sözlük", "TDK", 2500, "TDK Yayınları", 2023, 10, "Sözlük");
                DatabaseHelper.KitapEkle("978-3468111623", "Almanca Sözlük", "Langenscheidt", 1000, "Langenscheidt", 2018, 3, "Sözlük");
                DatabaseHelper.KitapEkle("978-2035938466", "Fransızca Sözlük", "Larousse", 1500, "Larousse", 2020, 2, "Sözlük");
            }

            // Build the genre buttons and load books
            BuildTurButtons();

            // Search box events
            txtArama.GotFocus += TxtArama_GotFocus;
            txtArama.LostFocus += TxtArama_LostFocus;
            txtArama.TextChanged += TxtArama_TextChanged;

            LoadKitapCards("");
        }

        private void RepositionBottomButtons()
        {
            int sidebarHeight = panelSidebar.ClientSize.Height;
            int padding = panelSidebar.Padding.Bottom;
            btnCikis.Location = new Point(0, sidebarHeight - padding - btnCikis.Height);
            btnHakkinda.Location = new Point(0, btnCikis.Top - btnHakkinda.Height);
        }

        private void BuildTurButtons()
        {
            panelTurButtons.Controls.Clear();

            // "Tümü" button
            var btnTumu = CreateTurButton("Tümü", "📚", Color.FromArgb(79, 140, 255));
            btnTumu.Click += (s, ev) => OnTurSelected("", btnTumu);
            panelTurButtons.Controls.Add(btnTumu);
            _seciliTurButton = btnTumu;
            HighlightSelectedButton(btnTumu);

            // Get genres from database
            List<string> turler = DatabaseHelper.GetKitapTurleri();
            foreach (string tur in turler)
            {
                string emoji = "📗";
                Color renk = Color.FromArgb(127, 140, 141);

                if (TurBilgileri.ContainsKey(tur))
                {
                    emoji = TurBilgileri[tur].emoji;
                    renk = TurBilgileri[tur].color;
                }

                var btn = CreateTurButton(tur, emoji, renk);
                string turKopya = tur;
                btn.Click += (s, ev) => OnTurSelected(turKopya, btn);
                panelTurButtons.Controls.Add(btn);
            }
        }

        private Button CreateTurButton(string tur, string emoji, Color accentColor)
        {
            Button btn = new Button();
            btn.Text = $"{emoji}  {tur}";
            btn.Size = new Size(125, 40);
            btn.Margin = new Padding(4, 4, 4, 4);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.FromArgb(42, 51, 68);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, accentColor.R, accentColor.G, accentColor.B);
            btn.BackColor = Color.FromArgb(28, 35, 50);
            btn.ForeColor = Color.FromArgb(200, 210, 220);
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Tag = accentColor;

            // Draw accent line at bottom
            btn.Paint += (s, ev) =>
            {
                using (Pen pen = new Pen(accentColor, 3))
                {
                    ev.Graphics.DrawLine(pen, 8, btn.Height - 3, btn.Width - 8, btn.Height - 3);
                }
            };

            return btn;
        }

        private void OnTurSelected(string tur, Button btn)
        {
            // Reset previous button style
            if (_seciliTurButton != null)
            {
                _seciliTurButton.BackColor = Color.FromArgb(28, 35, 50);
                _seciliTurButton.FlatAppearance.BorderColor = Color.FromArgb(42, 51, 68);
                _seciliTurButton.ForeColor = Color.FromArgb(200, 210, 220);
            }

            _seciliTur = tur;
            _seciliTurButton = btn;
            HighlightSelectedButton(btn);

            if (_panelSozlukUyari != null)
            {
                _panelSozlukUyari.Visible = (tur == "Sözlük");
            }

            // Update title label
            if (string.IsNullOrEmpty(tur))
            {
                lblSeciliTur.Text = "📚 Tüm Kitaplar";
                lblSeciliTur.ForeColor = Color.FromArgb(79, 140, 255);
            }
            else
            {
                string emoji = TurBilgileri.ContainsKey(tur) ? TurBilgileri[tur].emoji : "📗";
                Color renk = TurBilgileri.ContainsKey(tur) ? TurBilgileri[tur].color : Color.FromArgb(79, 140, 255);
                lblSeciliTur.Text = $"{emoji} {tur} Kitapları";
                lblSeciliTur.ForeColor = renk;
            }

            LoadKitapCards(tur);
        }

        private void HighlightSelectedButton(Button btn)
        {
            Color accentColor = (btn.Tag is Color c) ? c : Color.FromArgb(79, 140, 255);
            btn.BackColor = Color.FromArgb(50, accentColor.R, accentColor.G, accentColor.B);
            btn.FlatAppearance.BorderColor = accentColor;
            btn.ForeColor = Color.White;
        }

        private void LoadKitapCards(string tur)
        {
            panelKitapGrid.SuspendLayout();
            panelKitapGrid.Controls.Clear();

            string aramaMetni = "";
            if (txtArama != null && txtArama.Text != _aramaPlaceholder)
                aramaMetni = txtArama.Text.Trim();

            DataTable dt = DatabaseHelper.GetKitaplar(aramaMetni, tur);

            if (dt.Rows.Count == 0)
            {
                Label lblBos = new Label();
                lblBos.Text = "Bu türde henüz kitap bulunmuyor.";
                lblBos.Font = new Font("Segoe UI", 12F);
                lblBos.ForeColor = Color.FromArgb(136, 153, 170);
                lblBos.Size = new Size(400, 40);
                lblBos.TextAlign = ContentAlignment.MiddleCenter;
                panelKitapGrid.Controls.Add(lblBos);
                panelKitapGrid.ResumeLayout();
                return;
            }

            HashSet<int> favoriKitapIds = _rol == "Uye" ? DatabaseHelper.GetKullaniciFavoriKitapIds(_kullaniciId) : new HashSet<int>();

            foreach (DataRow row in dt.Rows)
            {
                Panel card = CreateBookCard(row, favoriKitapIds);
                panelKitapGrid.Controls.Add(card);
            }
            panelKitapGrid.ResumeLayout();
        }

        private void TxtArama_GotFocus(object sender, EventArgs e)
        {
            if (txtArama.Text == _aramaPlaceholder)
            {
                txtArama.Text = "";
                txtArama.ForeColor = Color.FromArgb(200, 210, 220);
            }
        }

        private void TxtArama_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArama.Text))
            {
                txtArama.Text = _aramaPlaceholder;
                txtArama.ForeColor = Color.FromArgb(120, 135, 155);
            }
        }

        private void TxtArama_TextChanged(object sender, EventArgs e)
        {
            if (txtArama.Text == _aramaPlaceholder) return;
            LoadKitapCards(_seciliTur);
        }

        private void panelSearchInner_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(Color.FromArgb(55, 65, 85), 1))
            {
                int radius = 12;
                Rectangle rect = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                GraphicsPath path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                path.CloseFigure();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(28, 35, 50)))
                    e.Graphics.FillPath(bg, path);
                e.Graphics.DrawPath(pen, path);
                p.Region = new Region(path);
            }
        }

        private Panel CreateBookCard(DataRow row, HashSet<int> favoriKitapIds)
        {
            string kitapAdi = row["KitapAdi"]?.ToString() ?? "";
            string yazar = row["Yazar"]?.ToString() ?? "";
            string yayinEvi = row["YayinEvi"]?.ToString() ?? "";
            string isbn = row["ISBN"]?.ToString() ?? "";
            int kitapId = Convert.ToInt32(row["KitapID"]);
            int stok = Convert.ToInt32(row["MevcutStok"]);
            int sayfaSayisi = Convert.ToInt32(row["SayfaSayisi"]);
            int basimYili = Convert.ToInt32(row["BasimYili"]);
            string turStr = "Genel";
            if (row.Table != null && row.Table.Columns.Contains("Tur") && row["Tur"] != DBNull.Value)
            {
                turStr = row["Tur"]?.ToString() ?? "Genel";
            }

            Color accentColor = TurBilgileri.ContainsKey(turStr) 
                ? TurBilgileri[turStr].color 
                : Color.FromArgb(79, 140, 255);

            string emoji = TurBilgileri.ContainsKey(turStr) 
                ? TurBilgileri[turStr].emoji 
                : "📗";

            Color cardBg = Color.FromArgb(28, 35, 50);
            Color cardHoverBg = Color.FromArgb(38, 48, 65);

            // Main card panel
            Panel card = new Panel();
            card.Size = new Size(200, 320);
            card.Margin = new Padding(8);
            card.BackColor = cardBg;
            card.Cursor = Cursors.Hand;

            // Custom paint for card (accent top bar + border)
            card.Paint += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Top accent bar
                using (SolidBrush brush = new SolidBrush(accentColor))
                {
                    g.FillRectangle(brush, 0, 0, card.Width, 4);
                }

                // Border
                using (Pen pen = new Pen(Color.FromArgb(42, 55, 72), 1))
                {
                    g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            // === Card child controls ===

            // 1. Cover PictureBox
            PictureBox picCover = new PictureBox();
            picCover.Size = new Size(140, 180);
            picCover.Location = new Point(30, 12);
            picCover.SizeMode = PictureBoxSizeMode.Zoom;
            picCover.BackColor = Color.FromArgb(20, 25, 36);
            picCover.Image = DatabaseHelper.GetBookCover(isbn, kitapAdi, yazar, turStr);
            card.Controls.Add(picCover);

            // 2. Genre badge (overlay top-left)
            Label lblTurBadge = new Label();
            lblTurBadge.Text = $"{emoji} {turStr}";
            lblTurBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTurBadge.ForeColor = accentColor;
            lblTurBadge.BackColor = Color.FromArgb(160, 18, 24, 36);
            lblTurBadge.AutoSize = true;
            lblTurBadge.Location = new Point(8, 8);
            card.Controls.Add(lblTurBadge);
            lblTurBadge.BringToFront();

            // 3. Stok badge (overlay top-right)
            Color stokRenk;
            string stokText;
            if (stok == 0)
            {
                stokRenk = Color.FromArgb(231, 76, 60);   // Kırmızı
                stokText = "Tükendi";
            }
            else if (stok <= 3)
            {
                stokRenk = Color.FromArgb(243, 156, 18);  // Turuncu
                stokText = $"Stok: {stok}";
            }
            else
            {
                stokRenk = Color.FromArgb(46, 204, 113);  // Yeşil
                stokText = $"Stok: {stok}";
            }

            Label lblStokBadge = new Label();
            lblStokBadge.Text = stokText;
            lblStokBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblStokBadge.ForeColor = stokRenk;
            lblStokBadge.BackColor = Color.FromArgb(160, 18, 24, 36);
            lblStokBadge.AutoSize = true;
            lblStokBadge.Location = _rol == "Uye" ? new Point(8, 172) : new Point(135, 8);
            card.Controls.Add(lblStokBadge);
            lblStokBadge.BringToFront();

            // 4. Heart icon for favorites (Uye only)
            if (_rol == "Uye")
            {
                Label lblFavori = new Label();
                lblFavori.Name = "lblFavori";
                lblFavori.Size = new Size(24, 24);
                lblFavori.Location = new Point(170, 6);
                lblFavori.BackColor = Color.FromArgb(160, 18, 24, 36);
                lblFavori.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                lblFavori.TextAlign = ContentAlignment.MiddleCenter;
                lblFavori.Cursor = Cursors.Hand;

                bool isFavori = favoriKitapIds.Contains(kitapId);
                lblFavori.Text = isFavori ? "♥" : "♡";
                lblFavori.ForeColor = isFavori ? Color.FromArgb(231, 76, 60) : Color.FromArgb(170, 180, 195);

                lblFavori.MouseEnter += (s, ev) =>
                {
                    lblFavori.ForeColor = Color.FromArgb(231, 76, 60);
                };

                lblFavori.MouseLeave += (s, ev) =>
                {
                    bool currentFavori = DatabaseHelper.IsKitapFavori(_kullaniciId, kitapId);
                    lblFavori.ForeColor = currentFavori ? Color.FromArgb(231, 76, 60) : Color.FromArgb(170, 180, 195);
                };

                lblFavori.Click += (s, ev) =>
                {
                    if (ev is MouseEventArgs me && me.Button != MouseButtons.Left) return;

                    bool currentFavori = DatabaseHelper.IsKitapFavori(_kullaniciId, kitapId);
                    if (currentFavori)
                    {
                        DatabaseHelper.FavoriCikar(_kullaniciId, kitapId);
                        lblFavori.Text = "♡";
                        lblFavori.ForeColor = Color.FromArgb(170, 180, 195);
                    }
                    else
                    {
                        DatabaseHelper.FavoriEkle(_kullaniciId, kitapId);
                        lblFavori.Text = "♥";
                        lblFavori.ForeColor = Color.FromArgb(231, 76, 60);
                    }
                };

                card.Controls.Add(lblFavori);
                lblFavori.BringToFront();
            }

            // 5. Book title
            Label lblKitapAdi = new Label();
            lblKitapAdi.Text = kitapAdi;
            lblKitapAdi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKitapAdi.ForeColor = Color.White;
            lblKitapAdi.BackColor = Color.Transparent;
            lblKitapAdi.Location = new Point(10, 200);
            lblKitapAdi.Size = new Size(180, 36);
            lblKitapAdi.TextAlign = ContentAlignment.TopCenter;
            lblKitapAdi.AutoEllipsis = true;
            card.Controls.Add(lblKitapAdi);

            // 6. Author
            Label lblYazar = new Label();
            lblYazar.Text = yazar;
            lblYazar.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblYazar.ForeColor = Color.FromArgb(170, 180, 195);
            lblYazar.BackColor = Color.Transparent;
            lblYazar.Location = new Point(10, 240);
            lblYazar.Size = new Size(180, 18);
            lblYazar.TextAlign = ContentAlignment.TopCenter;
            lblYazar.AutoEllipsis = true;
            card.Controls.Add(lblYazar);

            // Separator line
            Panel sepLine = new Panel();
            sepLine.BackColor = Color.FromArgb(42, 55, 72);
            sepLine.Location = new Point(15, 265);
            sepLine.Size = new Size(170, 1);
            card.Controls.Add(sepLine);

            // Bottom actions
            if (_rol == "Uye")
            {
                // Ödünç Al button
                Button btnOduncAl = new Button();
                btnOduncAl.Text = stok > 0 ? "📖 Ödünç Al" : "❌ Stokta Yok";
                btnOduncAl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                btnOduncAl.ForeColor = Color.White;
                btnOduncAl.BackColor = stok > 0 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(192, 57, 43);
                btnOduncAl.FlatStyle = FlatStyle.Flat;
                btnOduncAl.FlatAppearance.BorderSize = 0;
                btnOduncAl.Location = new Point(15, 274);
                btnOduncAl.Size = new Size(105, 32);
                btnOduncAl.Cursor = Cursors.Hand;

                if (stok > 0)
                {
                    btnOduncAl.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
                }
                else
                {
                    btnOduncAl.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 50, 38);
                }

                int kid = kitapId;
                string kAdi = kitapAdi;
                int stokCapture = stok;
                btnOduncAl.Click += (s, ev) =>
                {
                    if (stokCapture <= 0)
                    {
                        ModernMessageBox.Show(this,
                            $"\"{kAdi}\" şu an stokta bulunmamaktadır.\nLütfen daha sonra tekrar deneyiniz.",
                            "Stokta Yok", "error");
                        return;
                    }

                    string sureMetni = turStr == "Sözlük" ? "6 saat" : "1 ay";
                    string iadeMetni = turStr == "Sözlük" ? "6 saat" : "30 gün";

                    DialogResult res = ModernMessageBox.ShowConfirm(this,
                        $"\"{kAdi}\" kitabını {sureMetni} süreyle ödünç almak istiyor musunuz?",
                        "Ödünç Al", "question");
                    if (res == DialogResult.Yes)
                    {
                        bool basarili = DatabaseHelper.KitapOduncAl(_kullaniciId, kid);
                        if (basarili)
                        {
                            ModernMessageBox.Show(this,
                                $"\"{kAdi}\" başarıyla ödünç alındı.\nLütfen {iadeMetni} içinde iade etmeyi unutmayın.",
                                "Başarılı", "success");
                            LoadKitapCards(_seciliTur); // Refresh cards
                        }
                        else
                        {
                            ModernMessageBox.Show(this,
                                "Bu kitap şu an stokta yok!",
                                "Hata", "error");
                        }
                    }
                };
                card.Controls.Add(btnOduncAl);

                // Detay link next to the button
                Label lblDetayLink = new Label();
                lblDetayLink.Text = "Detay →";
                lblDetayLink.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                lblDetayLink.ForeColor = accentColor;
                lblDetayLink.BackColor = Color.Transparent;
                lblDetayLink.Location = new Point(128, 281);
                lblDetayLink.Size = new Size(60, 20);
                lblDetayLink.Cursor = Cursors.Hand;
                lblDetayLink.Click += (s, ev) => ShowBookDetail(kitapId, isbn, kitapAdi, yazar, turStr, sayfaSayisi, yayinEvi, basimYili, stok);
                card.Controls.Add(lblDetayLink);
            }
            else
            {
                // Admin: just show detail link
                Label lblDetayLink = new Label();
                lblDetayLink.Text = "Detay Gör →";
                lblDetayLink.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblDetayLink.ForeColor = accentColor;
                lblDetayLink.BackColor = Color.Transparent;
                lblDetayLink.Location = new Point(10, 280);
                lblDetayLink.Size = new Size(180, 20);
                lblDetayLink.TextAlign = ContentAlignment.MiddleCenter;
                lblDetayLink.Cursor = Cursors.Hand;
                lblDetayLink.Click += (s, ev) => ShowBookDetail(kitapId, isbn, kitapAdi, yazar, turStr, sayfaSayisi, yayinEvi, basimYili, stok);
                card.Controls.Add(lblDetayLink);
            }

            // Hover effects for all child controls (except buttons)
            Action applyHover = () =>
            {
                card.BackColor = cardHoverBg;
                foreach (Control c in card.Controls)
                {
                    if (!(c is Button) && c != picCover) c.BackColor = cardHoverBg;
                }
            };
            Action removeHover = () =>
            {
                Point mousePos = card.PointToClient(Cursor.Position);
                if (!card.ClientRectangle.Contains(mousePos))
                {
                    card.BackColor = cardBg;
                    foreach (Control c in card.Controls)
                    {
                        if (!(c is Button) && c != picCover) c.BackColor = Color.Transparent;
                    }
                    lblTurBadge.BackColor = Color.FromArgb(160, 18, 24, 36);
                    lblStokBadge.BackColor = Color.FromArgb(160, 18, 24, 36);
                    Control lblFav = card.Controls["lblFavori"];
                    if (lblFav != null) lblFav.BackColor = Color.FromArgb(160, 18, 24, 36);
                }
            };

            card.MouseEnter += (s, ev) => applyHover();
            card.MouseLeave += (s, ev) => removeHover();

            foreach (Control ctrl in card.Controls)
            {
                if (ctrl != picCover)
                {
                    ctrl.MouseEnter += (s, ev) => applyHover();
                    ctrl.MouseLeave += (s, ev) => removeHover();
                }
            }

            // Click on card itself = detayları göster
            EventHandler cardClick = (s, ev) => ShowBookDetail(kitapId, isbn, kitapAdi, yazar, turStr, sayfaSayisi, yayinEvi, basimYili, stok);

            card.Click += cardClick;
            picCover.Click += cardClick;
            
            foreach (Control ctrl in card.Controls)
            {
                if (!(ctrl is Button) && !ctrl.Text.Contains("Detay") && ctrl.Name != "lblFavori" && ctrl != picCover)
                {
                    ctrl.Click += cardClick;
                }
            }

            return card;
        }

        private void ShowBookDetail(int kitapId, string isbn, string kitapAdi, string yazar, string turStr, int sayfaSayisi, string yayinEvi, int basimYili, int stok)
        {
            using (var frm = new BookDetailForm(kitapId, isbn, kitapAdi, yazar, turStr, sayfaSayisi, yayinEvi, basimYili, stok, _kullaniciId, _rol, () => LoadKitapCards(_seciliTur)))
            {
                frm.ShowDialog(this);
            }
        }

        private void LoadSubForm(Form frm)
        {
            // Close any existing forms in panelSubContent
            foreach (Control ctrl in panelSubContent.Controls)
            {
                if (ctrl is Form childForm)
                {
                    childForm.Close();
                }
            }

            panelDashboardMain.Visible = false;
            panelSubHeader.Visible = true;
            panelSubContent.Visible = true;

            panelSubContent.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panelSubContent.Controls.Add(frm);
            frm.Show();

            panelSubHeader.SendToBack();
            panelSubContent.BringToFront();
            panelContent.PerformLayout();
        }

        private void ShowDashboardMain()
        {
            foreach (Control ctrl in panelSubContent.Controls)
            {
                if (ctrl is Form childForm)
                {
                    childForm.Close();
                }
            }

            panelSubContent.Controls.Clear();
            panelSubHeader.Visible = false;
            panelSubContent.Visible = false;
            panelDashboardMain.Visible = true;
            panelContent.PerformLayout();

            // Refresh books when returning to dashboard
            LoadKitapCards(_seciliTur);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ShowDashboardMain();
        }

        private void btnKitaplar_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1(_kullaniciId, _rol, _ad, LoadSubForm);
            LoadSubForm(frm);
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            AdminUsersForm frm = new AdminUsersForm(_kullaniciId, false);
            LoadSubForm(frm);
        }

        private void btnProfilim_Click(object sender, EventArgs e)
        {
            UserProfileForm frm = new UserProfileForm(_kullaniciId);
            LoadSubForm(frm);
        }

        private void btnIstatistiklerim_Click(object sender, EventArgs e)
        {
            UserStatsForm frm = new UserStatsForm(_kullaniciId);
            LoadSubForm(frm);
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            ShowDashboardMain();
        }

        private void btnHakkinda_Click(object sender, EventArgs e)
        {
            LoadSubForm(new AboutForm());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }

        private void btnAdminStats_Click(object sender, EventArgs e)
        {
            AdminStatsForm frm = new AdminStatsForm();
            LoadSubForm(frm);
        }
    }
}
