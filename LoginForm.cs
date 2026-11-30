using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    // Giriş ekranı Form sınıfı
    public partial class LoginForm : Form
    {
        // Yapıcı metot - Form ilk belleğe yüklendiğinde çalışır
        public LoginForm()
        {
            InitializeComponent();
            
            // Veritabanı artık splash screen sırasında hazırlanıyor
            
            // Formun sol üst ikonunu kütüphane ikonuna çeviriyoruz
            DatabaseHelper.SetFormIcon(this);
            
            // Form boyutu değiştiğinde ve form ilk yüklendiğinde giriş kutularının ortalanmasını sağlıyoruz
            this.Resize += LoginForm_Resize;
            this.Load += LoginForm_Load;
            
            // Klavye tuşlarını yakalamak için KeyPreview özelliğini aktif ediyoruz
            this.KeyPreview = true;
            this.KeyDown += LoginForm_KeyDown;
        }

        // Klavye tuş kontrolleri (F11 ile tam ekran geçişi için)
        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Kullanıcı F11 tuşuna bastıysa
            if (e.KeyCode == Keys.F11)
            {
                // Eğer çerçevesiz ise (tam ekrandaysa) normal boyuta al
                if (this.FormBorderStyle == FormBorderStyle.None)
                {
                    this.FormBorderStyle = FormBorderStyle.Sizable;
                    this.WindowState = FormWindowState.Normal;
                }
                else // Değilse tam ekran yap (çerçeveleri kaldır)
                {
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.WindowState = FormWindowState.Maximized;
                }
            }
        }

        // Form ilk kez açıldığında çalışacak olay
        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Giriş kutusunu ekranın tam ortasına konumlandır
            CenterLoginCard();
        }

        // Pencere boyutu her değiştiğinde çalışacak olay
        private void LoginForm_Resize(object sender, EventArgs e)
        {
            // Giriş kutusunu yeni boyutlara göre yeniden tam ortala
            CenterLoginCard();
        }

        // Giriş kartı panelini form ekranının ortasına yerleştiren yardımcı metot
        private void CenterLoginCard()
        {
            panelCard.Left = (this.Width - panelCard.Width) / 2;
            panelCard.Top = (this.Height - panelCard.Height) / 2;
        }

        // Giriş Yap butonuna tıklandığında çalışacak ana olay
        private void btnGiris_Click(object sender, EventArgs e)
        {
            // Girdi kutularındaki boşlukları kırparak kullanıcı adı ve şifreyi alıyoruz
            string ka = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            // Alanlar boş bırakıldıysa uyarı verip fonksiyondan çıkıyoruz
            if (string.IsNullOrEmpty(ka) || string.IsNullOrEmpty(sifre))
            {
                ModernMessageBox.Show(this, "Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı", "warning");
                return;
            }

            // Veritabanı sınıfındaki sorgu metoduna kullanıcı bilgilerini gönderip kontrol ediyoruz
            DataTable dt = DatabaseHelper.GirisYap(ka, sifre);
            
            // Eğer sorgu sonucu en az 1 satır veri döndüyse giriş başarılıdır
            if (dt.Rows.Count > 0)
            {
                // Kullanıcı bilgilerini alıyoruz
                int kId = Convert.ToInt32(dt.Rows[0]["KullaniciID"]);
                string ad = dt.Rows[0]["Ad"].ToString();
                string rol = dt.Rows[0]["Rol"].ToString();

                // Kullanıcıya karşılama mesajı gösteriyoruz
                ModernMessageBox.Show(this, $"Hoşgeldin, {ad} ({rol})", "Giriş Başarılı", "success");

                // Ana Dashboard formunu oluşturup kullanıcının bilgilerini (ID, Rol, Ad) gönderiyoruz
                MainDashboardForm mainForm = new MainDashboardForm(kId, rol, ad);
                
                // Giriş penceresini arka plana gizliyoruz
                this.Hide();
                
                // Ana ekranı modal olarak açıp kullanıcının çıkış yapmasını bekliyoruz
                DialogResult res = mainForm.ShowDialog();
                
                // Eğer kullanıcı oturumu kapatıp geri döndüyse giriş ekranını yeniden gösterip alanları temizliyoruz
                if (res == DialogResult.Abort)
                {
                    this.Show();
                    txtKullaniciAdi.Text = "";
                    txtSifre.Text = "";
                }
                else // Aksi durumda (program tamamen kapatıldıysa) bu pencereyi de kapatıyoruz
                {
                    this.Close();
                }
            }
            else // Veritabanında eşleşen kayıt bulunamadıysa hata veriyoruz
            {
                ModernMessageBox.Show(this, "Hatalı kullanıcı adı veya şifre!", "Hata", "error");
            }
        }

        // Kayıt Ol butonuna tıklandığında çalışacak olay
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            // Yeni kullanıcı kayıt formunu oluşturup modal pencere olarak açıyoruz
            RegisterForm rf = new RegisterForm();
            rf.ShowDialog();
        }
    }
}
