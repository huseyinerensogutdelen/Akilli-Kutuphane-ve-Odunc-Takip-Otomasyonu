using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    // Yeni Üye Kayıt ekranı Form sınıfı
    public partial class RegisterForm : Form
    {
        // Yapıcı metot - Kayıt formu açıldığında ilk çalışan kısım
        public RegisterForm()
        {
            InitializeComponent();
            
            // Formun sol üst köşesindeki ikonu kütüphane ikonu olarak güncelliyoruz
            DatabaseHelper.SetFormIcon(this);
            
            // Formun boyutu değiştiğinde ve form ilk yüklendiğinde kutuların ortalanmasını dinliyoruz
            this.Resize += RegisterForm_Resize;
            this.Load += RegisterForm_Load;
            
            // F11 tam ekran tuşunu yakalamak için klavye olaylarını aktif ediyoruz
            this.KeyPreview = true;
            this.KeyDown += RegisterForm_KeyDown;
        }

        // F11 tuşuna basıldığında ekranı tam ekran veya normal boyuta geçiren kısayol
        private void RegisterForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                // Tam ekrandaysa normal pencere yap
                if (this.FormBorderStyle == FormBorderStyle.None)
                {
                    this.FormBorderStyle = FormBorderStyle.Sizable;
                    this.WindowState = FormWindowState.Normal;
                }
                else // Pencere modundaysa çerçeveleri kaldırıp tam ekran yap
                {
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.WindowState = FormWindowState.Maximized;
                }
            }
        }

        // Kayıt formu ilk yüklendiğinde çalışacak olay
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Kayıt kutusunu ekranın ortasına konumlandır
            CenterRegisterCard();
        }

        // Pencere boyutu her değiştiğinde çalışacak olay
        private void RegisterForm_Resize(object sender, EventArgs e)
        {
            // Kayıt panelini yeni boyutlara göre yeniden tam ortala
            CenterRegisterCard();
        }

        // Kayıt panelini ekran ortasına yerleştiren yardımcı koordinat fonksiyonu
        private void CenterRegisterCard()
        {
            panelCard.Left = (this.Width - panelCard.Width) / 2;
            panelCard.Top = (this.Height - panelCard.Height) / 2;
        }

        // Kayıt Ol butonuna tıklandığında çalışacak ana fonksiyon
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            // Metin kutularındaki verileri sağdaki ve soldaki boşlukları keserek değişkenlere alıyoruz
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string ka = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            // Eğer girilen alanlardan herhangi biri boş bırakıldıysa uyarı mesajı verip işlemi durduruyoruz
            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || string.IsNullOrEmpty(ka) || string.IsNullOrEmpty(sifre))
            {
                ModernMessageBox.Show(this, "Tüm alanları doldurunuz.", "Uyarı", "warning");
                return;
            }

            // Bilgiler eksiksiz ise veritabanı sınıfına yeni üye kaydı eklemesi için istek yolluyoruz
            bool sonuc = DatabaseHelper.KullaniciKayit(ad, soyad, ka, sifre);
            
            // Kayıt veritabanı tarafından başarıyla onaylandıysa
            if (sonuc)
            {
                // Bilgilendirme mesajı verip kayıt formunu otomatik olarak kapatıyoruz
                ModernMessageBox.Show(this, "Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Bilgi", "success");
                this.Close();
            }
        }
    }
}
