using System;
using System.Data;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class Form1 : Form
    {
        // Seçili kitabın ID'sini tutmak için değişken (Güncelleme ve Silme işlemleri için)
        private int seciliKitapID = 0;
        private int _kullaniciId;
        private string _rol;
        private string _ad;
        
        private Button btnOduncAl;
        private Button btnProfilim;

        private Action<Form> _loadSubFormAction;

        public Form1(int kullaniciId = 0, string rol = "Admin", string ad = "Yönetici", Action<Form> loadSubFormAction = null)
        {
            InitializeComponent();
            DatabaseHelper.SetFormIcon(this);
            _kullaniciId = kullaniciId;
            _rol = rol;
            _ad = ad;
            _loadSubFormAction = loadSubFormAction;
            
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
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

        // Form yüklendiğinde çalışacak olay
        private void Form1_Load(object sender, EventArgs e)
        {
            // Veritabanını hazırla ve tabloları oluştur
            DatabaseHelper.InitializeDatabase();
            
            // Verileri DataGridView üzerinde listele
            Listele();
            
            this.Text = $"Kütüphane Otomasyonu - {_ad} ({_rol})";

            if (_rol == "Uye")
            {
                // Admin butonlarını gizle
                btnEkle.Visible = false;
                btnGuncelle.Visible = false;
                btnSil.Visible = false;
                btnTemizle.Visible = false;

                // Üye için gereksiz giriş alanlarını gizle
                txtISBN.Visible = false; label1.Visible = false;
                txtAd.Visible = false; label2.Visible = false;
                txtYazar.Visible = false; label3.Visible = false;
                txtSayfa.Visible = false; label4.Visible = false;
                txtYayinEvi.Visible = false; label5.Visible = false;
                txtYil.Visible = false; label6.Visible = false;
                txtStok.Visible = false; label7.Visible = false;

                // Sidebar başlığını güncelle
                lblTitle.Text = "📖 ÖDÜNÇ İŞLEMLERİ";

                // Üye butonlarını panelInputs içine ekle (panelSidebar'da görünsün diye)
                btnOduncAl = new Button();
                btnOduncAl.Text = "📖 Seçili Kitabı Ödünç Al";
                btnOduncAl.Location = new System.Drawing.Point(0, 10);
                btnOduncAl.Size = new System.Drawing.Size(280, 55);
                btnOduncAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btnOduncAl.FlatAppearance.BorderSize = 0;
                btnOduncAl.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
                btnOduncAl.ForeColor = System.Drawing.Color.White;
                btnOduncAl.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                btnOduncAl.Cursor = System.Windows.Forms.Cursors.Hand;
                btnOduncAl.Click += BtnOduncAl_Click;
                panelInputs.Controls.Add(btnOduncAl);

                btnProfilim = new Button();
                btnProfilim.Text = "📋 Geçmişim / İade Et";
                btnProfilim.Location = new System.Drawing.Point(0, 80);
                btnProfilim.Size = new System.Drawing.Size(280, 55);
                btnProfilim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btnProfilim.FlatAppearance.BorderSize = 0;
                btnProfilim.BackColor = System.Drawing.Color.FromArgb(79, 140, 255);
                btnProfilim.ForeColor = System.Drawing.Color.White;
                btnProfilim.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                btnProfilim.Cursor = System.Windows.Forms.Cursors.Hand;
                btnProfilim.Click += btnProfilim_Click;
                panelInputs.Controls.Add(btnProfilim);
            }
        }

        // Verileri listelemek için kullandığımız yardımcı metot
        private void Listele()
        {
            // Arama kutusundaki metni alarak veritabanından çek
            dgvKitaplar.DataSource = DatabaseHelper.GetKitaplar(txtArama.Text);
            
            // Kolon başlıklarını Türkçeleştirme veya gizleme işlemleri yapılabilir
            if (dgvKitaplar.Columns.Count > 0)
            {
                dgvKitaplar.Columns["KitapID"].Visible = false; // ID kolonunu gizle
                dgvKitaplar.Columns["AktifMi"].Visible = false; // AktifMi kolonunu gizle
            }
        }

        // Hızlı arama kutusuna metin girildiğinde listeyi filtrele
        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        // Ekle butonuna tıklandığında çalışacak olay
        private void btnEkle_Click(object sender, EventArgs e)
        {
            // Gerekli alanların boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtYazar.Text))
            {
                ModernMessageBox.Show(this, "Kitap Adı ve Yazar alanları zorunludur!", "Uyarı", "warning");
                return;
            }

            // Sayısal değerleri dönüştür
            int sayfa, yil, stok;
            int.TryParse(txtSayfa.Text, out sayfa);
            int.TryParse(txtYil.Text, out yil);
            int.TryParse(txtStok.Text, out stok);

            // Veritabanı ekleme metodunu çağır
            bool basarili = DatabaseHelper.KitapEkle(txtISBN.Text, txtAd.Text, txtYazar.Text, sayfa, txtYayinEvi.Text, yil, stok, cmbTur.Text);

            if (basarili)
            {
                ModernMessageBox.Show(this, "Kitap başarıyla eklendi.", "Bilgi", "success");
                Listele(); // Listeyi yenile
                Temizle(); // Girdi kutularını temizle
            }
        }

        // DataGridView üzerinde bir hücreye (satıra) tıklandığında bilgileri kutulara doldur
        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKitaplar.Rows[e.RowIndex];
                
                // İlgili satırdaki verileri değişkenlere ve kutulara ata
                seciliKitapID = Convert.ToInt32(row.Cells["KitapID"].Value);
                txtISBN.Text = row.Cells["ISBN"].Value.ToString();
                txtAd.Text = row.Cells["KitapAdi"].Value.ToString();
                txtYazar.Text = row.Cells["Yazar"].Value.ToString();
                txtSayfa.Text = row.Cells["SayfaSayisi"].Value.ToString();
                txtYayinEvi.Text = row.Cells["YayinEvi"].Value.ToString();
                txtYil.Text = row.Cells["BasimYili"].Value.ToString();
                txtStok.Text = row.Cells["MevcutStok"].Value.ToString();
                
                if(row.Cells.Count > 0 && row.DataGridView.Columns.Contains("Tur") && row.Cells["Tur"].Value != DBNull.Value)
                    cmbTur.Text = row.Cells["Tur"].Value.ToString();
                else
                    cmbTur.Text = "Genel";
            }
        }

        // Güncelle butonuna tıklandığında çalışacak olay
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Güncellenecek kayıt seçili mi kontrol et
            if (seciliKitapID == 0)
            {
                ModernMessageBox.Show(this, "Lütfen güncellenecek bir kitap seçin.", "Uyarı", "warning");
                return;
            }

            // Sayısal değerleri dönüştür
            int sayfa, yil, stok;
            int.TryParse(txtSayfa.Text, out sayfa);
            int.TryParse(txtYil.Text, out yil);
            int.TryParse(txtStok.Text, out stok);

            // Veritabanı güncelleme metodunu çağır
            bool basarili = DatabaseHelper.KitapGuncelle(seciliKitapID, txtISBN.Text, txtAd.Text, txtYazar.Text, sayfa, txtYayinEvi.Text, yil, stok, cmbTur.Text);

            if (basarili)
            {
                ModernMessageBox.Show(this, "Kitap başarıyla güncellendi.", "Bilgi", "success");
                Listele();
                Temizle();
            }
        }

        // Sil butonuna tıklandığında çalışacak olay
        private void btnSil_Click(object sender, EventArgs e)
        {
            // Silinecek kayıt seçili mi kontrol et
            if (seciliKitapID == 0)
            {
                ModernMessageBox.Show(this, "Lütfen silinecek bir kitap seçin.", "Uyarı", "warning");
                return;
            }

            // Kullanıcıdan onay al
            DialogResult sonuc = ModernMessageBox.ShowConfirm(this, "Seçili kitabı silmek istediğinize emin misiniz?", "Silme Onayı", "warning");
            
            if (sonuc == DialogResult.Yes)
            {
                // Veritabanı silme metodunu çağır
                bool basarili = DatabaseHelper.KitapSil(seciliKitapID);
                
                if (basarili)
                {
                    ModernMessageBox.Show(this, "Kitap başarıyla silindi.", "Bilgi", "success");
                    Listele();
                    Temizle();
                }
            }
        }

        // Temizle butonuna tıklandığında girdi kutularını boşaltan yardımcı metot
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            seciliKitapID = 0;
            txtISBN.Clear();
            txtAd.Clear();
            txtYazar.Clear();
            txtSayfa.Clear();
            txtYayinEvi.Clear();
            txtYil.Clear();
            txtStok.Clear();
            cmbTur.SelectedIndex = -1;
            cmbTur.Text = "";
            seciliKitapID = 0;
            txtArama.Clear();
        }

        // Hocanın istediği 'Veri raporlama (tüm verilerin tek pencerede gösterimi)' özelliği
        private void btnRaporla_Click(object sender, EventArgs e)
        {
            if (seciliKitapID == 0)
            {
                ModernMessageBox.Show(this, "Lütfen raporunu görmek istediğiniz bir kitap seçin.", "Uyarı", "warning");
                return;
            }

            // DataGridView'dan seçili satırı bul
            DataGridViewRow row = dgvKitaplar.CurrentRow;
            if (row != null)
            {
                string rapor = $"--- KİTAP DETAY RAPORU ---\n\n" +
                               $"Kitap ID (PK): {row.Cells["KitapID"].Value}\n" +
                               $"ISBN: {row.Cells["ISBN"].Value}\n" +
                               $"Kitap Adı: {row.Cells["KitapAdi"].Value}\n" +
                               $"Yazar: {row.Cells["Yazar"].Value}\n" +
                               $"Sayfa Sayısı: {row.Cells["SayfaSayisi"].Value}\n" +
                               $"Yayın Evi: {row.Cells["YayinEvi"].Value}\n" +
                               $"Basım Yılı: {row.Cells["BasimYili"].Value}\n" +
                               $"Mevcut Stok: {row.Cells["MevcutStok"].Value}\n" +
                               $"Sisteme Eklenme Tarihi: {row.Cells["EklemeTarihi"].Value}";

                // Tüm verileri tek bir pencerede göster
                ModernMessageBox.Show(this, rapor, "Kitap Raporu", "info");
            }
        }

        // Hakkında sayfası içeriği (Başlık, Hazırlayan, Versiyon vb.)
        private void btnHakkinda_Click(object sender, EventArgs e)
        {
            if (_loadSubFormAction != null)
            {
                _loadSubFormAction(new AboutForm());
            }
            else
            {
                AboutForm ab = new AboutForm();
                ab.ShowDialog();
            }
        }
        private void BtnOduncAl_Click(object sender, EventArgs e)
        {
            if (seciliKitapID == 0)
            {
                ModernMessageBox.Show(this, "Lütfen ödünç almak için listeden bir kitap seçin.", "Uyarı", "warning");
                return;
            }

            string sureMetni = cmbTur.Text == "Sözlük" ? "6 saat" : "1 ay";
            string iadeMetni = cmbTur.Text == "Sözlük" ? "6 saat" : "30 gün";

            DialogResult res = ModernMessageBox.ShowConfirm(this, $"Bu kitabı {sureMetni} süreyle ödünç almak istiyor musunuz?", "Onay", "question");
            if (res == DialogResult.Yes)
            {
                bool basarili = DatabaseHelper.KitapOduncAl(_kullaniciId, seciliKitapID);
                if (basarili)
                {
                    ModernMessageBox.Show(this, $"Kitap başarıyla ödünç alındı. Lütfen {iadeMetni} içinde iade etmeyi unutmayın.", "Bilgi", "success");
                    Listele();
                }
                else
                {
                    ModernMessageBox.Show(this, "Bu kitap şu an stokta yok!", "Hata", "error");
                }
            }
        }

        private void btnProfilim_Click(object sender, EventArgs e)
        {
            if (_loadSubFormAction != null)
            {
                UserProfileForm historyForm = new UserProfileForm(_kullaniciId);
                _loadSubFormAction(historyForm);
            }
            else
            {
                UserProfileForm historyForm = new UserProfileForm(_kullaniciId);
                historyForm.ShowDialog();
                Listele(); // İade yapılmış olabilir, stok güncellensin diye listeyi yenile
            }
        }
    }
}
