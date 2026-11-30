using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    // Üye Okuma İstatistikleri Form sınıfı
    public class UserStatsForm : Form
    {
        // Form üzerindeki görsel bileşenlerin (kontrol elemanlarının) tanımlanması
        private int _kullaniciId;
        private Label lblTitle;
        private Panel pnlSummaryBuAy;
        private Panel pnlSummaryToplam;
        private Panel pnlSummaryAktif;
        private Panel pnlSummaryCeza;
        private Panel pnlChartGoal;
        private Panel pnlChartGenres;

        // İstatistik hesaplamalarında ve grafiklerde kullanılacak veri değişkenleri
        private int _buAyOkunan = 0;
        private int _toplamOkunan = 0;
        private int _aktifOdunc = 0;
        private decimal _toplamCeza = 0;
        private DataTable _kategoriVerisi = null;

        // Yapıcı metot - Kullanıcı ID bilgisiyle çağrılır
        public UserStatsForm(int kullaniciId)
        {
            _kullaniciId = kullaniciId;
            InitializeComponent();
            
            // Pencere sol üst köşesine kütüphane uygulama ikonunu yerleştiriyoruz
            DatabaseHelper.SetFormIcon(this);
        }

        // Arayüz bileşenlerinin oluşturulması, konumlandırılması ve tasarlanması
        private void InitializeComponent()
        {
            // Formun genel başlık, boyut, konum ve tema rengi ayarları
            this.Text = "Okuma İstatistikleri";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(18, 24, 36); // Koyu lacivert tema rengi
            this.AutoScroll = true; // İçerikler pencereyi aşarsa otomatik kaydırma çubuğu çıksın

            // ── Üst Başlık Etiketi ──
            lblTitle = new Label();
            lblTitle.Text = "📊  Okuma İstatistiklerim";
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

            // 1. Özet Kart: Bu Ay Okunan Kitap Sayısı Kartı (Yeşil Vurgulu)
            pnlSummaryBuAy = CreateSummaryCard("Bu Ay Okunan", "0", Color.FromArgb(46, 204, 113));
            pnlSummaryBuAy.Location = new Point(30, cardY);
            pnlSummaryBuAy.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlSummaryBuAy);

            // 2. Özet Kart: Toplam Okunan Kitap Sayısı Kartı (Mavi Vurgulu)
            pnlSummaryToplam = CreateSummaryCard("Toplam Okunan", "0", Color.FromArgb(79, 140, 255));
            pnlSummaryToplam.Location = new Point(30 + (cardWidth + cardSpacing) * 1, cardY);
            pnlSummaryToplam.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlSummaryToplam);

            // 3. Özet Kart: Şu An Ödünçte Olan Kitap Sayısı Kartı (Mor Vurgulu)
            pnlSummaryAktif = CreateSummaryCard("Şu An Ödünçte", "0", Color.FromArgb(155, 89, 182));
            pnlSummaryAktif.Location = new Point(30 + (cardWidth + cardSpacing) * 2, cardY);
            pnlSummaryAktif.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlSummaryAktif);

            // 4. Özet Kart: Toplam Gecikme Cezası Kartı (Kırmızı Vurgulu)
            pnlSummaryCeza = CreateSummaryCard("Toplam Ceza", "₺0,00", Color.FromArgb(231, 76, 60));
            pnlSummaryCeza.Location = new Point(30 + (cardWidth + cardSpacing) * 3, cardY);
            pnlSummaryCeza.Size = new Size(cardWidth, cardHeight);
            this.Controls.Add(pnlSummaryCeza);

            // ── Grafik Panelleri Başlangıç Koordinatları ──
            int chartY = 185;
            int chartHeight = 340;

            // Sol Panel: Aylık Okuma Hedefi (Dairesel İlerleme Grafiği)
            pnlChartGoal = new Panel();
            pnlChartGoal.Location = new Point(30, chartY);
            pnlChartGoal.Size = new Size(390, chartHeight);
            pnlChartGoal.BackColor = Color.FromArgb(26, 33, 48);
            pnlChartGoal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlChartGoal.Paint += PnlChartGoal_Paint; // Çizim metodu bağlanıyor
            this.Controls.Add(pnlChartGoal);

            // Sağ Panel: Okuma Alışkanlıkları (Yatay Kategori İlerleme Çubukları)
            pnlChartGenres = new Panel();
            pnlChartGenres.Location = new Point(436, chartY);
            pnlChartGenres.Size = new Size(424, chartHeight);
            pnlChartGenres.BackColor = Color.FromArgb(26, 33, 48);
            pnlChartGenres.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlChartGenres.Paint += PnlChartGenres_Paint; // Çizim metodu bağlanıyor
            this.Controls.Add(pnlChartGenres);

            // Form yüklenme olayı
            this.Load += UserStatsForm_Load;
        }

        // Özet kart panellerini GDI+ teknikleriyle çizmek için kullanılan yardımcı metot
        private Panel CreateSummaryCard(string title, string value, Color accentColor)
        {
            Panel card = new Panel();
            card.BackColor = Color.FromArgb(26, 33, 48);

            // Kartın Paint (Çizim) olayına özel çizim mantığımızı bağlıyoruz
            card.Paint += (s, e) =>
            {
                Panel pnl = (Panel)s;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias; // Yumuşatma filtresini aç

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

                // Kartın içindeki başlık ve sayısal istatistik verisinin yazılması
                using (Font titleFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (Font valFont = new Font("Segoe UI", 18, FontStyle.Bold))
                using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(170, 180, 195)))
                using (SolidBrush valBrush = new SolidBrush(Color.White))
                {
                    g.DrawString(title.ToUpper(), titleFont, titleBrush, 15, 18);
                    g.DrawString(pnl.Tag?.ToString() ?? value, valFont, valBrush, 15, 40);
                }
            };

            return card;
        }

        // Form yüklendiğinde verileri çeken olay tetikleyicisi
        private void UserStatsForm_Load(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        // Veritabanından üyenin kişisel istatistiklerini çekerek arayüze yükleyen metot
        private void LoadStatistics()
        {
            // 1. Veritabanı sorgularından üyenin okuma verilerini çekiyoruz
            _buAyOkunan = DatabaseHelper.GetKullaniciBuAyOkunanSayisi(_kullaniciId);
            _toplamOkunan = DatabaseHelper.GetKullaniciToplamOkunanSayisi(_kullaniciId);
            _aktifOdunc = DatabaseHelper.GetKullaniciAktifOduncSayisi(_kullaniciId);
            _kategoriVerisi = DatabaseHelper.GetKullaniciEnCokOkunanKategoriler(_kullaniciId);

            // Üyenin birikmiş toplam ceza miktarını çekiyoruz
            DataRow user = DatabaseHelper.GetKullaniciDetay(_kullaniciId);
            if (user != null)
            {
                _toplamCeza = Convert.ToDecimal(user["ToplamCeza"]);
            }

            // 2. Özet kartlarının etiketlerini yeni verilerle dolduruyoruz
            pnlSummaryBuAy.Tag = _buAyOkunan.ToString();
            pnlSummaryToplam.Tag = _toplamOkunan.ToString();
            pnlSummaryAktif.Tag = _aktifOdunc.ToString();
            pnlSummaryCeza.Tag = _toplamCeza.ToString("C2"); // Para birimi (TL) formatında yaz

            // Kartları yeniden çizilmeye zorlayarak güncel sayıları ekrana yansıtıyoruz
            pnlSummaryBuAy.Invalidate();
            pnlSummaryToplam.Invalidate();
            pnlSummaryAktif.Invalidate();
            pnlSummaryCeza.Invalidate();

            // 3. Grafikleri yeniden çizdiriyoruz
            pnlChartGoal.Invalidate();
            pnlChartGenres.Invalidate();
        }

        // Aylık Okuma Hedefi Dairesel İlerleme Grafiği çizim metodu
        private void PnlChartGoal_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = (Panel)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Dikey gradient arka plan boyaması
            Rectangle rect = new Rectangle(0, 0, pnl.Width, pnl.Height);
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(28, 40, 62),
                Color.FromArgb(22, 30, 46),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bgBrush, rect);
            }

            // Sol tarafa çekilen yeşil renkli vurgu şeridi çizimi
            using (SolidBrush accent = new SolidBrush(Color.FromArgb(46, 204, 113)))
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
                g.DrawString("🎯  AYLIK OKUMA HEDEFİ", titleFont, brush, 25, 20);
            }

            // Dairesel ilerleme halkasının merkez koordinat ve yarıçap ayarları
            int centerX = pnl.Width / 2;
            int centerY = pnl.Height / 2 - 10;
            int radius = 70;
            int goal = 5; // Aylık okuma hedefi varsayılan olarak 5 kitaptır

            Rectangle ringRect = new Rectangle(centerX - radius, centerY - radius, radius * 2, radius * 2);

            // İlerleme halkasının arkasındaki soluk gri renkli iz
            using (Pen trackPen = new Pen(Color.FromArgb(25, 255, 255, 255), 12))
            {
                g.DrawEllipse(trackPen, ringRect);
            }

            // Aylık okuma adetinin hedefe oranına göre halka boyama açısını hesaplıyoruz
            float percent = Math.Min(1.0f, (float)_buAyOkunan / (float)goal);
            float sweepAngle = percent * 360f;

            if (sweepAngle > 0)
            {
                // Hedefe ulaşıldıysa sarı (yıldız rengi), ulaşılmadıysa yeşil renkte çiziyoruz
                Color progressColor = _buAyOkunan >= goal ? Color.FromArgb(241, 196, 15) : Color.FromArgb(46, 204, 113);
                using (Pen progressPen = new Pen(progressColor, 12))
                {
                    progressPen.StartCap = LineCap.Round;
                    progressPen.EndCap = LineCap.Round;
                    g.DrawArc(progressPen, ringRect, -90, sweepAngle);
                }
            }

            // Halkanın tam ortasına okunan / hedef oranını yazdırıyoruz
            using (Font countFont = new Font("Segoe UI", 32, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 10, FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(170, 180, 195)))
            {
                string countStr = _buAyOkunan.ToString();
                SizeF countSize = g.MeasureString(countStr, countFont);
                g.DrawString(countStr, countFont, textBrush, centerX - (countSize.Width / 2), centerY - (countSize.Height / 2) - 8);

                string goalStr = $"/ {goal} Kitap";
                SizeF goalSize = g.MeasureString(goalStr, labelFont);
                g.DrawString(goalStr, labelFont, subBrush, centerX - (goalSize.Width / 2), centerY + (countSize.Height / 2) - 15);
            }

            // Grafiğin altındaki açıklama metnini hedefe kalan adete göre güncelleyip yazdırıyoruz
            using (Font descFont = new Font("Segoe UI", 9.5F, FontStyle.Italic))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(170, 180, 195)))
            {
                string msg;
                if (_buAyOkunan == 0)
                {
                    msg = "Bu ay henüz kitap okumadınız. İlk adımınızı atın!";
                }
                else if (_buAyOkunan < goal)
                {
                    msg = $"Hedefe son {goal - _buAyOkunan} kitap! Harika gidiyorsunuz!";
                }
                else
                {
                    msg = "Tebrikler! Aylık okuma hedefinize ulaştınız! 🎉";
                }

                SizeF msgSize = g.MeasureString(msg, descFont);
                g.DrawString(msg, descFont, brush, centerX - (msgSize.Width / 2), pnl.Height - 45);
            }
        }

        // Üyenin okuma alışkanlıkları (en çok okunan kategoriler) yatay ilerleme çubukları çizim metodu
        private void PnlChartGenres_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = (Panel)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Dikey gradient arka plan boyaması
            Rectangle rect = new Rectangle(0, 0, pnl.Width, pnl.Height);
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(28, 40, 62),
                Color.FromArgb(22, 30, 46),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bgBrush, rect);
            }

            // Sol taraftaki mavi renkli vurgu şeridi
            using (SolidBrush accent = new SolidBrush(Color.FromArgb(79, 140, 255)))
            {
                g.FillRectangle(accent, 0, 0, 4, pnl.Height);
            }

            // Panel dış sınır çizgisi çizimi
            using (Pen pen = new Pen(Color.FromArgb(42, 55, 72), 1))
            {
                g.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }

            // Grafik başlığı çizimi
            using (Font titleFont = new Font("Segoe UI", 11, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                g.DrawString("📚  OKUMA ALIŞKANLIKLARI (KATEGORİLER)", titleFont, brush, 25, 20);
            }

            // Eğer üyenin okuma geçmişi boş ise bilgilendirme mesajı yazdırıyoruz
            if (_kategoriVerisi == null || _kategoriVerisi.Rows.Count == 0)
            {
                using (Font fallbackFont = new Font("Segoe UI", 10.5F, FontStyle.Italic))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(136, 153, 170)))
                {
                    string fallbackMsg = "Henüz okuma geçmişiniz bulunmuyor.";
                    SizeF size = g.MeasureString(fallbackMsg, fallbackFont);
                    g.DrawString(fallbackMsg, fallbackFont, brush, (pnl.Width - size.Width) / 2, (pnl.Height - size.Height) / 2);
                }
                return;
            }

            // Yatay çubukların çizim koordinat ve genişlik ayarları
            int startX = 30;
            int barWidth = pnl.Width - 60;
            int startY = 70;
            int rowHeight = 50;

            // Yüzde hesabı için toplam okunan kitap adetini buluyoruz
            int grandTotal = 0;
            foreach (DataRow row in _kategoriVerisi.Rows)
            {
                grandTotal += Convert.ToInt32(row["Adet"]);
            }
            if (grandTotal == 0) grandTotal = 1;

            // En çok okunan ilk 5 kategoriyi döngüyle çubuklar halinde çizdiriyoruz
            int displayRows = Math.Min(5, _kategoriVerisi.Rows.Count);
            for (int i = 0; i < displayRows; i++)
            {
                DataRow row = _kategoriVerisi.Rows[i];
                string genreName = row["Tur"]?.ToString() ?? "Genel";
                int count = Convert.ToInt32(row["Adet"]);
                float percentage = (float)count / (float)grandTotal;

                int rowY = startY + (i * rowHeight);

                // Kategoriye ait renk kodunu Dashboard formundan alıyoruz
                Color genreColor = Color.FromArgb(79, 140, 255);
                if (MainDashboardForm.TurBilgileri.ContainsKey(genreName))
                {
                    genreColor = MainDashboardForm.TurBilgileri[genreName].color;
                }

                // 1. Kategorinin soluna renkli küçük yuvarlak bullet çizimi
                using (SolidBrush dotBrush = new SolidBrush(genreColor))
                {
                    g.FillEllipse(dotBrush, startX, rowY + 5, 8, 8);
                }

                // 2. Kategori adı ve yüzde istatistik metninin yazılması
                using (Font nameFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (Font valFont = new Font("Segoe UI", 9F, FontStyle.Regular))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(170, 180, 195)))
                {
                    g.DrawString(genreName, nameFont, textBrush, startX + 16, rowY);

                    string valStr = $"{count} Kitap ({(int)(percentage * 100)}%)";
                    StringFormat sfFar = new StringFormat { Alignment = StringAlignment.Far };
                    g.DrawString(valStr, valFont, subBrush, startX + barWidth, rowY, sfFar);
                }

                // 3. İlerleme çubuğunun arka planındaki sönük çizgi (iz)
                int barY = rowY + 22;
                using (Pen trackPen = new Pen(Color.FromArgb(20, 255, 255, 255), 6))
                {
                    trackPen.StartCap = LineCap.Round;
                    trackPen.EndCap = LineCap.Round;
                    g.DrawLine(trackPen, startX, barY, startX + barWidth, barY);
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
        }
    }
}
