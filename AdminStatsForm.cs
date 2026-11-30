using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    // Sistem İstatistikleri (Yönetici Dashboard) Form sınıfı
    public class AdminStatsForm : Form
    {
        // Form üzerindeki görsel bileşenlerin (kontrol elemanlarının) tanımlanması
        private Label lblTitle;
        private Panel pnlToplamOdunc;
        private Panel pnlAktifOdunc;
        private Panel pnlToplamUye;
        private Panel pnlEnvanter;
        private Panel pnlChartUtilization;
        private Panel pnlChartGenres;
        private DataGridView dgvAktifLoglar;
        private Label lblLogsTitle;
        private VScrollBar vscrollGenres;
        private DataGridView dgvGecmisLoglar;
        private Label lblGecmisTitle;

        // İstatistik hesaplamalarında ve tablolarda kullanılacak veri değişkenleri
        private int _toplamOdunc = 0;
        private int _aktifOdunc = 0;
        private int _toplamUye = 0;
        private int _toplamKitap = 0;
        private int _toplamStok = 0;
        private DataTable _kategoriVerisi = null;
        private DataTable _aktifLogVerisi = null;
        private DataTable _gecmisLogVerisi = null;

        // Yapıcı metot
        public AdminStatsForm()
        {
            InitializeComponent();
            
            // Pencere sol üst köşesine kütüphane uygulama ikonunu yerleştiriyoruz
            DatabaseHelper.SetFormIcon(this);
        }

        // Arayüz bileşenlerinin oluşturulması, konumlandırılması ve tasarlanması
        private void InitializeComponent()
        {
            // Formun genel başlık, boyut, konum ve tema rengi ayarları
            this.Text = "Sistem İstatistikleri";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(18, 24, 36); // Koyu lacivert tema rengi
            this.AutoScroll = true; // İçerikler pencereyi aşarsa otomatik kaydırma çubuğu çıksın

            // ── Üst Başlık Etiketi ──
            lblTitle = new Label();
            lblTitle.Text = "📊  Sistem İstatistikleri";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 20);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // ── Üst Kısımdaki Özet Kartları Konum Ayarları ──
            int cardY = 75;
            int cardHeight = 90;
            int cardWidth = 195;
            int cardSpacing = 16;

            // 1. Özet Kart: Toplam Ödünç Sayısı Kartı (Mavi Ağırlıklı)
            pnlToplamOdunc = CreateSummaryCard("Toplam Ödünç", "0", "📖", Color.FromArgb(52, 152, 219));
            pnlToplamOdunc.Location = new Point(30, cardY);
            pnlToplamOdunc.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlToplamOdunc);

            // 2. Özet Kart: Aktif Ödünçte Olan Kitap Sayısı Kartı (Kırmızı Ağırlıklı)
            pnlAktifOdunc = CreateSummaryCard("Aktif Ödünçte", "0", "🔄", Color.FromArgb(231, 76, 60));
            pnlAktifOdunc.Location = new Point(30 + (cardWidth + cardSpacing) * 1, cardY);
            pnlAktifOdunc.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlAktifOdunc);

            // 3. Özet Kart: Toplam Kayıtlı Üye Sayısı Kartı (Yeşil Ağırlıklı)
            pnlToplamUye = CreateSummaryCard("Toplam Üye", "0", "👥", Color.FromArgb(46, 204, 113));
            pnlToplamUye.Location = new Point(30 + (cardWidth + cardSpacing) * 2, cardY);
            pnlToplamUye.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlToplamUye);

            // 4. Özet Kart: Kütüphane Toplam Envanter Sayısı Kartı (Sarı Ağırlıklı)
            pnlEnvanter = CreateSummaryCard("Kütüphane Envanteri", "0", "📦", Color.FromArgb(241, 196, 15));
            pnlEnvanter.Location = new Point(30 + (cardWidth + cardSpacing) * 3, cardY);
            pnlEnvanter.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlEnvanter);

            // ── Grafik Panelleri Başlangıç Koordinatları ──
            int chartY = 185;
            int chartHeight = 240;

            // Sol Panel: Kitap Kullanım Dağılım Oranı (Dairesel Gauge Grafik Paneli)
            pnlChartUtilization = new Panel();
            pnlChartUtilization.Location = new Point(30, chartY);
            pnlChartUtilization.Size = new Size(390, chartHeight);
            pnlChartUtilization.BackColor = Color.FromArgb(26, 33, 48);
            pnlChartUtilization.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlChartUtilization.Paint += PnlChartUtilization_Paint; // Çizim metodu bağlanıyor
            this.Controls.Add(pnlChartUtilization);

            // Sağ Panel: En Popüler Kategoriler (Yatay İlerleme Çubukları Grafik Paneli)
            pnlChartGenres = new Panel();
            pnlChartGenres.Location = new Point(436, chartY);
            pnlChartGenres.Size = new Size(424, chartHeight);
            pnlChartGenres.BackColor = Color.FromArgb(26, 33, 48);
            pnlChartGenres.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlChartGenres.Paint += PnlChartGenres_Paint; // Çizim metodu bağlanıyor

            // Popüler kategoriler paneline dikey kaydırma çubuğu (scrollbar) ekliyoruz
            vscrollGenres = new VScrollBar();
            vscrollGenres.Dock = DockStyle.Right;
            vscrollGenres.Visible = false; // Kategori sayısı azsa görünmez olacak
            vscrollGenres.Scroll += (s, ev) => pnlChartGenres.Invalidate(); // Kaydırıldıkça paneli yeniden çiz
            pnlChartGenres.Controls.Add(vscrollGenres);

            // Fare panelin üzerindeyken odağı buraya al ki tekerlek kaydırması çalışsın
            pnlChartGenres.MouseEnter += (s, ev) => { pnlChartGenres.Focus(); };
            pnlChartGenres.MouseWheel += (s, ev) =>
            {
                if (vscrollGenres.Visible)
                {
                    // Fare tekerleği hareket miktarına göre kaydırma çubuğunun konumunu güncelliyoruz
                    int scrollAmount = (ev.Delta > 0 ? -1 : 1) * 20;
                    int newValue = vscrollGenres.Value + scrollAmount;
                    int maxVal = vscrollGenres.Maximum - vscrollGenres.LargeChange + 1;
                    if (maxVal < 0) maxVal = 0;
                    vscrollGenres.Value = Math.Max(0, Math.Min(maxVal, newValue));
                    pnlChartGenres.Invalidate(); // Değişikliği yansıtmak için paneli yeniden çiz
                }
            };
            this.Controls.Add(pnlChartGenres);

            // ── Aktif Ödünç İşlemleri Tablosu Başlığı ──
            int logsY = chartY + chartHeight + 20;
            lblLogsTitle = new Label();
            lblLogsTitle.Text = "📋  Aktif Ödünç İşlemleri";
            lblLogsTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblLogsTitle.ForeColor = Color.White;
            lblLogsTitle.Location = new Point(30, logsY);
            lblLogsTitle.AutoSize = true;
            this.Controls.Add(lblLogsTitle);

            // ── Aktif Ödünç İşlemleri Grid Tablosu (DataGridView) ──
            int gridY = logsY + 35;
            dgvAktifLoglar = new DataGridView();
            dgvAktifLoglar.Location = new Point(30, gridY);
            dgvAktifLoglar.Size = new Size(830, 250);
            dgvAktifLoglar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAktifLoglar.AutoGenerateColumns = true;
            dgvAktifLoglar.ReadOnly = true; // Hücrelerin düzenlenmesini engelliyoruz
            dgvAktifLoglar.AllowUserToAddRows = false;
            dgvAktifLoglar.AllowUserToDeleteRows = false;
            dgvAktifLoglar.AllowUserToResizeRows = false;
            dgvAktifLoglar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Kolonlar sığacak şekilde yayılsın
            dgvAktifLoglar.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Satır olarak seçilsin
            dgvAktifLoglar.RowHeadersVisible = false;
            dgvAktifLoglar.BorderStyle = BorderStyle.None;
            dgvAktifLoglar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAktifLoglar.RowTemplate.Height = 38;
            dgvAktifLoglar.ScrollBars = ScrollBars.Vertical; // Yalnızca dikey kaydırma çubuğunu açıyoruz

            // Premium Koyu Tema Grid Stil Ayarları (Yazı tipi, renkler, padding vb.)
            dgvAktifLoglar.BackgroundColor = Color.FromArgb(26, 33, 48);
            dgvAktifLoglar.GridColor = Color.FromArgb(42, 55, 72);
            dgvAktifLoglar.DefaultCellStyle.BackColor = Color.FromArgb(26, 33, 48);
            dgvAktifLoglar.DefaultCellStyle.ForeColor = Color.FromArgb(210, 220, 232);
            dgvAktifLoglar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 95);
            dgvAktifLoglar.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvAktifLoglar.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvAktifLoglar.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

            dgvAktifLoglar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 46);
            dgvAktifLoglar.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(130, 150, 175);
            dgvAktifLoglar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvAktifLoglar.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgvAktifLoglar.ColumnHeadersHeight = 40;
            dgvAktifLoglar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAktifLoglar.EnableHeadersVisualStyles = false;

            // Satırların arka planlarını ardışık olarak farklı yaparak okunabilirliği artırıyoruz
            dgvAktifLoglar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 39, 55);

            this.Controls.Add(dgvAktifLoglar);

            // ── Geçmiş Ödünç İşlemleri Tablosu Başlığı ──
            int gecmisY = gridY + 250 + 25;
            lblGecmisTitle = new Label();
            lblGecmisTitle.Text = "📜  Geçmiş Ödünç İşlemleri";
            lblGecmisTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblGecmisTitle.ForeColor = Color.White;
            lblGecmisTitle.Location = new Point(30, gecmisY);
            lblGecmisTitle.AutoSize = true;
            this.Controls.Add(lblGecmisTitle);

            // ── Geçmiş Ödünç İşlemleri Grid Tablosu (DataGridView) ──
            int gecmisGridY = gecmisY + 35;
            dgvGecmisLoglar = new DataGridView();
            dgvGecmisLoglar.Location = new Point(30, gecmisGridY);
            dgvGecmisLoglar.Size = new Size(830, 280);
            dgvGecmisLoglar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvGecmisLoglar.AutoGenerateColumns = true;
            dgvGecmisLoglar.ReadOnly = true;
            dgvGecmisLoglar.AllowUserToAddRows = false;
            dgvGecmisLoglar.AllowUserToDeleteRows = false;
            dgvGecmisLoglar.AllowUserToResizeRows = false;
            dgvGecmisLoglar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmisLoglar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmisLoglar.RowHeadersVisible = false;
            dgvGecmisLoglar.BorderStyle = BorderStyle.None;
            dgvGecmisLoglar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGecmisLoglar.RowTemplate.Height = 38;
            dgvGecmisLoglar.ScrollBars = ScrollBars.Vertical; // Yalnızca dikey kaydırma çubuğunu açıyoruz

            // Aktif tablodaki koyu tema stil özelliklerinin aynısını geçmiş tablosuna da uyguluyoruz
            dgvGecmisLoglar.BackgroundColor = Color.FromArgb(26, 33, 48);
            dgvGecmisLoglar.GridColor = Color.FromArgb(42, 55, 72);
            dgvGecmisLoglar.DefaultCellStyle.BackColor = Color.FromArgb(26, 33, 48);
            dgvGecmisLoglar.DefaultCellStyle.ForeColor = Color.FromArgb(210, 220, 232);
            dgvGecmisLoglar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 95);
            dgvGecmisLoglar.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvGecmisLoglar.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvGecmisLoglar.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

            dgvGecmisLoglar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 46);
            dgvGecmisLoglar.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(130, 150, 175);
            dgvGecmisLoglar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvGecmisLoglar.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgvGecmisLoglar.ColumnHeadersHeight = 40;
            dgvGecmisLoglar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGecmisLoglar.EnableHeadersVisualStyles = false;

            dgvGecmisLoglar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 39, 55);

            this.Controls.Add(dgvGecmisLoglar);

            // Form yüklenme olayı
            this.Load += AdminStatsForm_Load;
        }

        // Özet kart panellerini dinamik GDI+ teknikleriyle çizmek için kullanılan yardımcı metot
        private Panel CreateSummaryCard(string title, string value, string icon, Color accentColor)
        {
            Panel card = new Panel();
            card.BackColor = Color.FromArgb(26, 33, 48);

            // Kartın Paint (Çizim) olayına özel çizim mantığımızı bağlıyoruz
            card.Paint += (s, e) =>
            {
                Panel pnl = (Panel)s;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias; // Yumuşatma filtresini aç
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // Soldan sağa doğru yayılan gradient arka plan çizimi
                Rectangle rect = new Rectangle(0, 0, pnl.Width, pnl.Height);
                using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(28, 40, 62),
                    Color.FromArgb(22, 30, 46),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(bgBrush, rect);
                }

                // Kartın en üstünde yer alacak ince renkli vurgu çizgisi
                using (SolidBrush brush = new SolidBrush(accentColor))
                {
                    g.FillRectangle(brush, 0, 0, pnl.Width, 4);
                }

                // Karta ait kenarlık sınır çizgisi çizimi
                using (Pen pen = new Pen(Color.FromArgb(42, 55, 72), 1))
                {
                    g.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
                }

                // Kartın sağ üst köşesinde yer alacak şeffaf yuvarlak ikon dairesi çizimi
                int iconCircleSize = 32;
                int iconX = pnl.Width - iconCircleSize - 12;
                int iconY = 12;
                using (SolidBrush bgCircle = new SolidBrush(Color.FromArgb(30, accentColor.R, accentColor.G, accentColor.B)))
                {
                    g.FillEllipse(bgCircle, iconX, iconY, iconCircleSize, iconCircleSize);
                }
                
                // İkon emojisinin çizimi
                using (Font iconFont = new Font("Segoe UI Emoji", 12))
                using (SolidBrush iconBrush = new SolidBrush(accentColor))
                {
                    SizeF iconSize = g.MeasureString(icon, iconFont);
                    g.DrawString(icon, iconFont, iconBrush, iconX + (iconCircleSize - iconSize.Width) / 2, iconY + (iconCircleSize - iconSize.Height) / 2);
                }

                // Kartın içindeki başlık ve sayısal istatistik verisinin yazılması
                using (Font titleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                using (Font valFont = new Font("Segoe UI", 20, FontStyle.Bold))
                using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(140, 155, 175)))
                using (SolidBrush valBrush = new SolidBrush(Color.White))
                {
                    g.DrawString(title.ToUpper(), titleFont, titleBrush, 15, 15);
                    g.DrawString(pnl.Tag?.ToString() ?? value, valFont, valBrush, 15, 42);
                }
            };

            return card;
        }

        // Form yüklendiğinde veritabanındaki verileri çeken olay tetikleyicisi
        private void AdminStatsForm_Load(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        // Veritabanından istatistiksel verileri çekerek arayüze yükleyen metot
        private void LoadStatistics()
        {
            // 1. Veritabanı sorgu metotlarını çağırarak verileri çekiyoruz
            _toplamOdunc = DatabaseHelper.GetSistemToplamOkunanSayisi();
            _aktifOdunc = DatabaseHelper.GetSistemAktifOduncSayisi();
            _toplamUye = DatabaseHelper.GetSistemToplamUyeSayisi();
            _toplamKitap = DatabaseHelper.GetSistemToplamKitapSayisi();
            _toplamStok = DatabaseHelper.GetSistemToplamStokSayisi();
            _kategoriVerisi = DatabaseHelper.GetSistemEnCokOkunanKategoriler();
            _aktifLogVerisi = DatabaseHelper.GetSistemAktifOduncLoglari();

            // 2. Üst özet kartlarını yeni değerlerle güncelliyoruz
            pnlToplamOdunc.Tag = _toplamOdunc.ToString();
            pnlAktifOdunc.Tag = _aktifOdunc.ToString();
            pnlToplamUye.Tag = _toplamUye.ToString();

            // Envanter = Mevcut raftaki kitaplar + Üyelerin elindeki kitaplar
            int envanter = _toplamStok + _aktifOdunc;
            pnlEnvanter.Tag = envanter.ToString();

            // Kartları yeniden çizmeye zorlayarak güncel sayıları ekrana yansıtıyoruz
            pnlToplamOdunc.Invalidate();
            pnlAktifOdunc.Invalidate();
            pnlToplamUye.Invalidate();
            pnlEnvanter.Invalidate();

            // 3. Popüler kategoriler grafiğinde taşma varsa scrollbar'ı yapılandırıyoruz
            if (vscrollGenres != null)
            {
                int startY = 60;
                int rowHeight = 42;
                int totalHeight = startY + (_kategoriVerisi != null ? _kategoriVerisi.Rows.Count * rowHeight : 0) + 15;
                int visibleHeight = pnlChartGenres.Height;

                if (totalHeight > visibleHeight)
                {
                    vscrollGenres.Visible = true;
                    vscrollGenres.Minimum = 0;
                    vscrollGenres.Maximum = totalHeight;
                    vscrollGenres.LargeChange = visibleHeight;
                    vscrollGenres.SmallChange = rowHeight;
                    vscrollGenres.Value = 0;
                }
                else
                {
                    vscrollGenres.Visible = false;
                    vscrollGenres.Value = 0;
                }
            }

            // Grafik panellerini yeniden çizdiriyoruz
            pnlChartUtilization.Invalidate();
            pnlChartGenres.Invalidate();

            // 4. Aktif Ödünç tablosuna verileri bağlıyoruz
            dgvAktifLoglar.DataSource = null;
            dgvAktifLoglar.DataSource = _aktifLogVerisi;

            // Aktif log tablosundaki İngilizce veritabanı sütun isimlerini Türkçe başlıklarla değiştiriyoruz
            dgvAktifLoglar.DataBindingComplete += (s, ev) =>
            {
                if (dgvAktifLoglar.Columns.Contains("KitapAdi"))
                    dgvAktifLoglar.Columns["KitapAdi"].HeaderText = "Kitap Adı";
                if (dgvAktifLoglar.Columns.Contains("Yazar"))
                    dgvAktifLoglar.Columns["Yazar"].HeaderText = "Yazar";
                if (dgvAktifLoglar.Columns.Contains("Tur"))
                    dgvAktifLoglar.Columns["Tur"].HeaderText = "Tür";
                if (dgvAktifLoglar.Columns.Contains("UyeAdi"))
                    dgvAktifLoglar.Columns["UyeAdi"].HeaderText = "Üye";
                if (dgvAktifLoglar.Columns.Contains("AlisTarihi"))
                {
                    dgvAktifLoglar.Columns["AlisTarihi"].HeaderText = "Alış Tarihi";
                    dgvAktifLoglar.Columns["AlisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                if (dgvAktifLoglar.Columns.Contains("SonTeslimTarihi"))
                {
                    dgvAktifLoglar.Columns["SonTeslimTarihi"].HeaderText = "Son Teslim Tarihi";
                    dgvAktifLoglar.Columns["SonTeslimTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            };

            // 5. Geçmiş Ödünç tablosuna verileri bağlıyoruz
            _gecmisLogVerisi = DatabaseHelper.GetSistemGecmisOduncLoglari();
            dgvGecmisLoglar.DataSource = null;
            dgvGecmisLoglar.DataSource = _gecmisLogVerisi;

            // Geçmiş log tablosundaki verileri de Türkçeleştirip tarih formatlarını güncelliyoruz
            dgvGecmisLoglar.DataBindingComplete += (s2, ev2) =>
            {
                if (dgvGecmisLoglar.Columns.Contains("KitapAdi"))
                    dgvGecmisLoglar.Columns["KitapAdi"].HeaderText = "Kitap Adı";
                if (dgvGecmisLoglar.Columns.Contains("Yazar"))
                    dgvGecmisLoglar.Columns["Yazar"].HeaderText = "Yazar";
                if (dgvGecmisLoglar.Columns.Contains("Tur"))
                    dgvGecmisLoglar.Columns["Tur"].HeaderText = "Tür";
                if (dgvGecmisLoglar.Columns.Contains("UyeAdi"))
                    dgvGecmisLoglar.Columns["UyeAdi"].HeaderText = "Üye";
                if (dgvGecmisLoglar.Columns.Contains("AlisTarihi"))
                {
                    dgvGecmisLoglar.Columns["AlisTarihi"].HeaderText = "Alış Tarihi";
                    dgvGecmisLoglar.Columns["AlisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                if (dgvGecmisLoglar.Columns.Contains("SonTeslimTarihi"))
                {
                    dgvGecmisLoglar.Columns["SonTeslimTarihi"].HeaderText = "Son Teslim";
                    dgvGecmisLoglar.Columns["SonTeslimTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                if (dgvGecmisLoglar.Columns.Contains("TeslimTarihi"))
                {
                    dgvGecmisLoglar.Columns["TeslimTarihi"].HeaderText = "Teslim Tarihi";
                    dgvGecmisLoglar.Columns["TeslimTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                if (dgvGecmisLoglar.Columns.Contains("Durum"))
                    dgvGecmisLoglar.Columns["Durum"].HeaderText = "Durum";
                if (dgvGecmisLoglar.Columns.Contains("UygulananCeza"))
                {
                    dgvGecmisLoglar.Columns["UygulananCeza"].HeaderText = "Ceza (₺)";
                    dgvGecmisLoglar.Columns["UygulananCeza"].DefaultCellStyle.Format = "N2";
                }
            };
        }

        // Kütüphane Kitap Dağılım Hacmi Donut (Dairesel) Grafik çizim metodu
        private void PnlChartUtilization_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = (Panel)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Panelin dikey gradient arka planının boyanması
            Rectangle rect = new Rectangle(0, 0, pnl.Width, pnl.Height);
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(28, 40, 62),
                Color.FromArgb(22, 30, 46),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bgBrush, rect);
            }

            // Sol tarafa çekilen mavi renkli vurgu şeridi çizimi
            using (SolidBrush accent = new SolidBrush(Color.FromArgb(52, 152, 219)))
            {
                g.FillRectangle(accent, 0, 0, 4, pnl.Height);
            }

            // Panel sınır çizgisi çizimi
            using (Pen pen = new Pen(Color.FromArgb(42, 55, 72), 1))
            {
                g.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }

            // Grafik başlığı çizimi
            using (Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                g.DrawString("📊  KİTAP DAĞILIM HACMİ", titleFont, brush, 25, 20);
            }

            // Dairesel donut grafiğin merkez koordinat ve yarıçap ayarları
            int centerX = pnl.Width / 2;
            int centerY = pnl.Height / 2 + 5;
            int radius = 70;

            int envanter = _toplamStok + _aktifOdunc;
            if (envanter == 0) envanter = 1; // Sıfıra bölme hatasını önlemek için

            Rectangle ringRect = new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2);

            // Dairesel grafiğin arka planındaki soluk gri renkli halka (iz)
            using (Pen trackPen = new Pen(Color.FromArgb(25, 255, 255, 255), 14))
            {
                g.DrawEllipse(trackPen, ringRect);
            }

            // Kullanılan (ödünçteki) kitap oranına göre halkanın boyanma açısını hesaplıyoruz
            float percent = Math.Min(1.0f, (float)_aktifOdunc / (float)envanter);
            float sweepAngle = percent * 360f;

            if (sweepAngle > 0)
            {
                // Doluluk oranına göre renk geçişi (Yeşil -> Sarı -> Kırmızı)
                Color progressColor;
                if (percent < 0.5f)
                    progressColor = Color.FromArgb(46, 204, 113); // Düşük doluluk: Yeşil
                else if (percent < 0.8f)
                    progressColor = Color.FromArgb(241, 196, 15); // Orta doluluk: Sarı
                else
                    progressColor = Color.FromArgb(231, 76, 60); // Yüksek doluluk: Kırmızı

                using (Pen progressPen = new Pen(progressColor, 14))
                {
                    progressPen.StartCap = LineCap.Round;
                    progressPen.EndCap = LineCap.Round;
                    g.DrawArc(progressPen, ringRect, -90, sweepAngle); // Halkayı çiz
                }
            }

            // Halkanın tam ortasına ödünç alınan ve toplam envanter adet bilgisini yazıyoruz
            using (Font countFont = new Font("Segoe UI", 24, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 9F, FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(170, 180, 195)))
            {
                string countStr = _aktifOdunc.ToString();
                SizeF countSize = g.MeasureString(countStr, countFont);
                g.DrawString(countStr, countFont, textBrush, centerX - (countSize.Width / 2), centerY - (countSize.Height / 2) - 10);

                string subStr = $"/ {envanter} Adet";
                SizeF subSize = g.MeasureString(subStr, labelFont);
                g.DrawString(subStr, labelFont, subBrush, centerX - (subSize.Width / 2), centerY + (countSize.Height / 2) - 18);
            }

            // Grafiğin altındaki açıklama metnini yüzdeye göre güncelleyip çiziyoruz
            using (Font descFont = new Font("Segoe UI", 9.5F, FontStyle.Italic))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(170, 180, 195)))
            {
                string msg;
                if (_aktifOdunc == 0)
                    msg = "Henüz ödünçte kitap bulunmuyor.";
                else
                    msg = $"Kitapların %{(int)(percent * 100)}'i şu an ödünçte.";

                SizeF msgSize = g.MeasureString(msg, descFont);
                g.DrawString(msg, descFont, brush, centerX - (msgSize.Width / 2), pnl.Height - 40);
            }
        }

        // Popüler Kategoriler yatay bar grafiğinin çizim metodu
        private void PnlChartGenres_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = (Panel)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Panelin dikey gradient arka planını boyuyoruz
            Rectangle rect = new Rectangle(0, 0, pnl.Width, pnl.Height);
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(28, 40, 62),
                Color.FromArgb(22, 30, 46),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bgBrush, rect);
            }

            // Sol taraftaki mor renkli vurgu şeridi
            using (SolidBrush accent = new SolidBrush(Color.FromArgb(155, 89, 182)))
            {
                g.FillRectangle(accent, 0, 0, 4, pnl.Height);
            }

            // Panel dış sınır çizgisi çizimi
            using (Pen pen = new Pen(Color.FromArgb(42, 55, 72), 1))
            {
                g.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }

            // Grafik paneli başlığı
            using (Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                g.DrawString("📚  EN POPÜLER KATEGORİLER", titleFont, brush, 25, 20);
            }

            // Veritabanından kategori verisi boş döndüyse bilgilendirme mesajı çizdiriyoruz
            if (_kategoriVerisi == null || _kategoriVerisi.Rows.Count == 0)
            {
                using (Font fallbackFont = new Font("Segoe UI", 10.5F, FontStyle.Italic))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(136, 153, 170)))
                {
                    string fallbackMsg = "Henüz ödünç geçmişi bulunmuyor.";
                    SizeF size = g.MeasureString(fallbackMsg, fallbackFont);
                    g.DrawString(fallbackMsg, fallbackFont, brush, (pnl.Width - size.Width) / 2, (pnl.Height - size.Height) / 2);
                }
                return;
            }

            // Grafik başlığının üzerine çizim yapılmasını engellemek için kırpma (clipping) alanı ayarlıyoruz
            Rectangle clipRect = new Rectangle(0, 50, pnl.Width - (vscrollGenres.Visible ? vscrollGenres.Width : 0), pnl.Height - 51);
            g.SetClip(clipRect);
            
            // Kaydırma çubuğu hareket ettikçe çizimi Y ekseninde kaydırıyoruz
            g.TranslateTransform(0, -vscrollGenres.Value);

            // Yatay barların çizim boyut koordinat ayarları
            int startX = 30;
            int barWidth = pnl.Width - 60 - (vscrollGenres.Visible ? vscrollGenres.Width : 0);
            int startY = 60;
            int rowHeight = 42;

            // Yüzde hesabı için toplam ödünç sayısını hesaplıyoruz
            int grandTotal = 0;
            foreach (DataRow row in _kategoriVerisi.Rows)
            {
                grandTotal += Convert.ToInt32(row["Adet"]);
            }
            if (grandTotal == 0) grandTotal = 1;

            // Her kategoriyi döngüyle tek tek ilerleme çubuğu olarak çiziyoruz
            int displayRows = _kategoriVerisi.Rows.Count;
            for (int i = 0; i < displayRows; i++)
            {
                DataRow row = _kategoriVerisi.Rows[i];
                string genreName = row["Tur"]?.ToString() ?? "Genel";
                int count = Convert.ToInt32(row["Adet"]);
                float percentage = (float)count / (float)grandTotal;

                int rowY = startY + (i * rowHeight);

                // Ana Dashboard formundan kategoriye ait renk bilgisini alıyoruz
                Color genreColor = Color.FromArgb(79, 140, 255);
                if (MainDashboardForm.TurBilgileri.ContainsKey(genreName))
                {
                    genreColor = MainDashboardForm.TurBilgileri[genreName].color;
                }

                // 1. Kategorinin soluna renkli küçük yuvarlak bullet çizimi
                using (SolidBrush dotBrush = new SolidBrush(genreColor))
                {
                    g.FillEllipse(dotBrush, startX, rowY + 4, 10, 10);
                }

                // 2. Kategori adı ve adet/oran metinlerinin çizimi
                using (Font nameFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (Font valFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(170, 180, 195)))
                {
                    g.DrawString(genreName, nameFont, textBrush, startX + 18, rowY);

                    string valStr = $"{count} Ödünç ({(int)(percentage * 100)}%)";
                    StringFormat sfFar = new StringFormat { Alignment = StringAlignment.Far };
                    g.DrawString(valStr, valFont, subBrush, startX + barWidth, rowY + 1, sfFar);
                }

                // 3. İlerleme çubuğunun arka planındaki sönük çizgi (iz)
                int barY = rowY + 22;
                using (Pen penTrack = new Pen(Color.FromArgb(20, 255, 255, 255), 6))
                {
                    penTrack.StartCap = LineCap.Round;
                    penTrack.EndCap = LineCap.Round;
                    g.DrawLine(penTrack, startX, barY, startX + barWidth, barY);
                }

                // 4. İlerlemeyi gösteren renkli aktif çizgi dolgusu
                if (percentage > 0)
                {
                    int activeWidth = (int)(barWidth * percentage);
                    if (activeWidth < 6) activeWidth = 6;
                    using (Pen activePen = new Pen(genreColor, 6))
                    {
                        activePen.StartCap = LineCap.Round;
                        activePen.EndCap = LineCap.Round;
                        g.DrawLine(activePen, startX, barY, startX + activeWidth, barY);
                    }
                }
            }

            // Grafik kaydırma dönüşümlerini ve kırpma alanını sıfırlıyoruz
            g.ResetTransform();
            g.ResetClip();
        }
    }
}
