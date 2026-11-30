using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class UserProfileForm : Form
    {
        private int _kullaniciId;
        private DataGridView dgvGecmis;
        private Button btnIadeEt;
        private Label lblTitle;
        private Panel panelProfile;
        private Label lblFavoriTitle;
        private FlowLayoutPanel flpFavoriler;

        public UserProfileForm(int kullaniciId)
        {
            _kullaniciId = kullaniciId;
            InitializeComponent();
            DatabaseHelper.SetFormIcon(this);
        }

        private void InitializeComponent()
        {
            this.Text = "Kullanıcı Profili";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(18, 24, 36);
            this.AutoScroll = true;

            // ── Title ──
            lblTitle = new Label();
            lblTitle.Text = "👤  Profilim";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 15);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // ── Profile Card ──
            panelProfile = new Panel();
            panelProfile.Location = new Point(30, 60);
            panelProfile.Size = new Size(830, 140);
            panelProfile.BackColor = Color.FromArgb(26, 33, 48);
            panelProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelProfile.Paint += PanelProfile_Paint;
            this.Controls.Add(panelProfile);

            // ── Ödünç Geçmişi Başlığı ──
            Label lblGecmisTitle = new Label();
            lblGecmisTitle.Text = "📋  Ödünç Geçmişi";
            lblGecmisTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblGecmisTitle.ForeColor = Color.FromArgb(200, 210, 225);
            lblGecmisTitle.Location = new Point(30, 215);
            lblGecmisTitle.AutoSize = true;
            this.Controls.Add(lblGecmisTitle);

            // ── DataGridView ──
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();

            dgvGecmis = new DataGridView();
            dgvGecmis.Location = new Point(30, 248);
            dgvGecmis.Size = new Size(830, 260);
            dgvGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.ReadOnly = true;
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.BackgroundColor = Color.FromArgb(18, 24, 36);
            dgvGecmis.BorderStyle = BorderStyle.None;
            dgvGecmis.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGecmis.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvGecmis.GridColor = Color.FromArgb(42, 51, 68);
            dgvGecmis.RowHeadersVisible = false;
            dgvGecmis.RowTemplate.Height = 36;

            headerStyle.BackColor = Color.FromArgb(31, 38, 51);
            headerStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(79, 140, 255);
            headerStyle.SelectionBackColor = Color.FromArgb(31, 38, 51);
            headerStyle.SelectionForeColor = Color.FromArgb(79, 140, 255);
            dgvGecmis.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvGecmis.ColumnHeadersHeight = 42;
            dgvGecmis.EnableHeadersVisualStyles = false;

            rowStyle.BackColor = Color.FromArgb(24, 31, 44);
            rowStyle.ForeColor = Color.FromArgb(220, 225, 230);
            rowStyle.SelectionBackColor = Color.FromArgb(79, 140, 255);
            rowStyle.SelectionForeColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 9.5F);
            dgvGecmis.RowsDefaultCellStyle = rowStyle;

            altRowStyle.BackColor = Color.FromArgb(31, 38, 51);
            altRowStyle.ForeColor = Color.FromArgb(220, 225, 230);
            altRowStyle.SelectionBackColor = Color.FromArgb(79, 140, 255);
            altRowStyle.SelectionForeColor = Color.White;
            dgvGecmis.AlternatingRowsDefaultCellStyle = altRowStyle;

            this.Controls.Add(dgvGecmis);

            // ── İade Et Button ──
            btnIadeEt = new Button();
            btnIadeEt.Text = "↩  Seçili Kitabı İade Et";
            btnIadeEt.Location = new Point(30, 520);
            btnIadeEt.Size = new Size(230, 48);
            btnIadeEt.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnIadeEt.BackColor = Color.FromArgb(243, 156, 18);
            btnIadeEt.FlatStyle = FlatStyle.Flat;
            btnIadeEt.FlatAppearance.BorderSize = 0;
            btnIadeEt.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 132, 8);
            btnIadeEt.ForeColor = Color.White;
            btnIadeEt.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnIadeEt.Cursor = Cursors.Hand;
            btnIadeEt.Click += BtnIadeEt_Click;
            this.Controls.Add(btnIadeEt);

            // ── Favori Kitaplarım Başlığı ──
            lblFavoriTitle = new Label();
            lblFavoriTitle.Text = "❤️  Favori Kitaplarım";
            lblFavoriTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblFavoriTitle.ForeColor = Color.FromArgb(200, 210, 225);
            lblFavoriTitle.AutoSize = true;
            this.Controls.Add(lblFavoriTitle);

            // ── Favori Kitaplar FlowLayoutPanel ──
            flpFavoriler = new FlowLayoutPanel();
            flpFavoriler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpFavoriler.WrapContents = true;
            flpFavoriler.AutoSize = true;
            flpFavoriler.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpFavoriler.Width = 830;
            this.Controls.Add(flpFavoriler);

            this.Load += UserProfileForm_Load;
        }

        private void PanelProfile_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = (Panel)sender;
            if (pnl.Width <= 0 || pnl.Height <= 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Gradient background
            Rectangle rect = new Rectangle(0, 0, pnl.Width, pnl.Height);
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(28, 40, 62),
                Color.FromArgb(22, 30, 46),
                LinearGradientMode.Horizontal))
            {
                g.FillRectangle(bgBrush, rect);
            }

            // Left accent line
            using (SolidBrush accentBrush = new SolidBrush(Color.FromArgb(79, 140, 255)))
            {
                g.FillRectangle(accentBrush, 0, 0, 4, pnl.Height);
            }

            // Bottom separator
        }

        private void UserProfileForm_Load(object sender, EventArgs e)
        {
            DataRow user = DatabaseHelper.GetKullaniciDetay(_kullaniciId);
            if (user != null)
            {
                string ad = user["Ad"].ToString();
                string soyad = user["Soyad"].ToString();
                string kullaniciAdi = user["KullaniciAdi"].ToString();
                string rol = user["Rol"].ToString();
                decimal ceza = Convert.ToDecimal(user["ToplamCeza"]);

                // Avatar circle (drawn with paint) + info labels
                int leftMargin = 25;
                int avatarSize = 70;

                // Avatar panel (centered vertically: (140 - 70) / 2 = 35)
                Panel panelAvatar = new Panel();
                panelAvatar.Location = new Point(leftMargin, 35);
                panelAvatar.Size = new Size(avatarSize, avatarSize);
                panelAvatar.BackColor = Color.Transparent;
                panelAvatar.Paint += (s, ev) =>
                {
                    Graphics g2 = ev.Graphics;
                    g2.SmoothingMode = SmoothingMode.AntiAlias;

                    // Circle background with gradient
                    using (LinearGradientBrush circleBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, avatarSize, avatarSize),
                        Color.FromArgb(79, 140, 255),
                        Color.FromArgb(100, 70, 230),
                        LinearGradientMode.ForwardDiagonal))
                    {
                        g2.FillEllipse(circleBrush, 2, 2, avatarSize - 4, avatarSize - 4);
                    }

                    // Initials text
                    string initials = "";
                    if (ad.Length > 0) initials += ad[0];
                    if (soyad.Length > 0) initials += soyad[0];
                    using (Font initialsFont = new Font("Segoe UI", 22, FontStyle.Bold))
                    using (SolidBrush textBrush = new SolidBrush(Color.White))
                    {
                        SizeF textSize = g2.MeasureString(initials, initialsFont);
                        float x = (avatarSize - textSize.Width) / 2;
                        float y = (avatarSize - textSize.Height) / 2;
                        g2.DrawString(initials, initialsFont, textBrush, x, y);
                    }
                };
                panelProfile.Controls.Add(panelAvatar);

                // Name
                Label lblName = new Label();
                lblName.Text = $"{ad} {soyad}";
                lblName.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                lblName.ForeColor = Color.White;
                lblName.Location = new Point(leftMargin + avatarSize + 20, 25);
                lblName.AutoSize = true;
                lblName.BackColor = Color.Transparent;
                panelProfile.Controls.Add(lblName);

                // Username
                Label lblUsername = new Label();
                lblUsername.Text = $"@{kullaniciAdi}";
                lblUsername.Font = new Font("Segoe UI", 11);
                lblUsername.ForeColor = Color.FromArgb(136, 153, 170);
                lblUsername.Location = new Point(leftMargin + avatarSize + 22, 58);
                lblUsername.AutoSize = true;
                lblUsername.BackColor = Color.Transparent;
                panelProfile.Controls.Add(lblUsername);

                // Info badges on the right side - combined to prevent emoji overlaps
                int badgeX = 500;
                int badgeY = 30;

                // Rol badge
                Label lblRol = new Label();
                lblRol.Text = $"🛡️  Hesap Türü: {rol}";
                lblRol.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                lblRol.ForeColor = Color.FromArgb(46, 204, 113);
                lblRol.Location = new Point(badgeX, badgeY + 4);
                lblRol.AutoSize = true;
                lblRol.BackColor = Color.Transparent;
                panelProfile.Controls.Add(lblRol);

                // Ceza badge
                Label lblCeza = new Label();
                lblCeza.Text = $"💰  Toplam Ceza: {ceza:C2}";
                lblCeza.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                lblCeza.ForeColor = ceza > 0 ? Color.FromArgb(231, 76, 60) : Color.FromArgb(46, 204, 113);
                lblCeza.Location = new Point(badgeX, badgeY + 44);
                lblCeza.AutoSize = true;
                lblCeza.BackColor = Color.Transparent;
                panelProfile.Controls.Add(lblCeza);
            }
            Listele();
        }

        private void Listele()
        {
            dgvGecmis.DataSource = DatabaseHelper.GetKullaniciOduncGecmisi(_kullaniciId);
            
            // Tablo boyutunu içeriğe göre ayarla
            int totalHeight = dgvGecmis.ColumnHeadersHeight;
            foreach (DataGridViewRow row in dgvGecmis.Rows)
            {
                totalHeight += row.Height;
            }
            // Tablo için minimum bir yükseklik
            if (totalHeight < 100) totalHeight = 100;
            
            dgvGecmis.Height = totalHeight;
            
            // Butonu tablonun hemen altına yerleştir
            btnIadeEt.Top = dgvGecmis.Bottom + 20;

            // Favoriler kısmını konumlandır
            if (lblFavoriTitle != null && flpFavoriler != null)
            {
                lblFavoriTitle.Location = new Point(30, btnIadeEt.Bottom + 30);
                flpFavoriler.Location = new Point(30, lblFavoriTitle.Bottom + 15);
                flpFavoriler.Width = this.ClientSize.Width - 60;
                LoadFavoriler();
            }
        }

        private void LoadFavoriler()
        {
            if (flpFavoriler == null) return;
            flpFavoriler.Controls.Clear();
            DataTable dt = DatabaseHelper.GetKullaniciFavoriKitaplari(_kullaniciId);

            if (dt.Rows.Count == 0)
            {
                Label lblBos = new Label();
                lblBos.Text = "Henüz favori kitabınız bulunmuyor.";
                lblBos.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
                lblBos.ForeColor = Color.FromArgb(136, 153, 170);
                lblBos.Size = new Size(400, 30);
                lblBos.BackColor = Color.Transparent;
                flpFavoriler.Controls.Add(lblBos);
                return;
            }

            HashSet<int> favoriKitapIds = DatabaseHelper.GetKullaniciFavoriKitapIds(_kullaniciId);

            foreach (DataRow row in dt.Rows)
            {
                Panel card = CreateProfileBookCard(row, favoriKitapIds);
                flpFavoriler.Controls.Add(card);
            }
        }

        private Panel CreateProfileBookCard(DataRow row, HashSet<int> favoriKitapIds)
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

            Color accentColor = Color.FromArgb(79, 140, 255);
            string emoji = "📗";

            try
            {
                var dict = MainDashboardForm.TurBilgileri;
                if (dict.ContainsKey(turStr))
                {
                    accentColor = dict[turStr].color;
                    emoji = dict[turStr].emoji;
                }
            }
            catch {}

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
            lblStokBadge.Location = new Point(8, 172);
            card.Controls.Add(lblStokBadge);
            lblStokBadge.BringToFront();

            // 4. Heart icon for favorites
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

                LoadFavoriler();
            };

            card.Controls.Add(lblFavori);
            lblFavori.BringToFront();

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
            string turStrCapture = turStr;
            btnOduncAl.Click += (s, ev) =>
            {
                if (stokCapture <= 0)
                {
                    ModernMessageBox.Show(this,
                        $"\"{kAdi}\" şu an stokta bulunmamaktadır.\nLütfen daha sonra tekrar deneyiniz.",
                        "Stokta Yok", "error");
                    return;
                }

                string sureMetni = turStrCapture == "Sözlük" ? "6 saat" : "1 ay";
                string iadeMetni = turStrCapture == "Sözlük" ? "6 saat" : "30 gün";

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
                        // Refresh all lists in profile
                        Listele();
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
            lblDetayLink.Click += (s, ev) => ShowProfileBookDetail(kitapId, isbn, kitapAdi, yazar, turStr, sayfaSayisi, yayinEvi, basimYili, stok);
            card.Controls.Add(lblDetayLink);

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
            EventHandler cardClick = (s, ev) => ShowProfileBookDetail(kitapId, isbn, kitapAdi, yazar, turStr, sayfaSayisi, yayinEvi, basimYili, stok);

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

        private void ShowProfileBookDetail(int kitapId, string isbn, string kitapAdi, string yazar, string turStr, int sayfaSayisi, string yayinEvi, int basimYili, int stok)
        {
            using (var frm = new BookDetailForm(kitapId, isbn, kitapAdi, yazar, turStr, sayfaSayisi, yayinEvi, basimYili, stok, _kullaniciId, "Uye", () => Listele()))
            {
                frm.ShowDialog(this);
            }
        }

        private void BtnIadeEt_Click(object sender, EventArgs e)
        {
            if (dgvGecmis.SelectedRows.Count > 0)
            {
                var row = dgvGecmis.SelectedRows[0];
                string durum = row.Cells["Durum"].Value.ToString();
                if (durum == "TeslimEdildi")
                {
                    ModernMessageBox.Show(this, "Bu kitap zaten iade edilmiş.", "Bilgi", "info");
                    return;
                }

                int islemId = Convert.ToInt32(row.Cells["IslemID"].Value);
                DialogResult res = ModernMessageBox.ShowConfirm(this, "Seçili kitabı iade etmek istiyor musunuz?", "Onay", "question");
                if (res == DialogResult.Yes)
                {
                    bool basarili = DatabaseHelper.KitapIadeEt(islemId);
                    if (basarili)
                    {
                        ModernMessageBox.Show(this, "Kitap başarıyla iade edildi. Varsa gecikme cezası hesabınıza yansıtılmıştır.", "Başarılı", "success");
                        Listele();
                    }
                }
            }
            else
            {
                ModernMessageBox.Show(this, "Lütfen iade etmek için listeden bir kayıt seçin.", "Uyarı", "warning");
            }
        }
    }
}
