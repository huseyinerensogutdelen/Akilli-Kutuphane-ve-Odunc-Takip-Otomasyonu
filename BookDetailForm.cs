using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class BookDetailForm : Form
    {
        public BookDetailForm(int kitapId, string isbn, string kitapAdi, string yazar, string turStr, int sayfaSayisi, string yayinEvi, int basimYili, int stok, int kullaniciId, string rol, Action onBorrowSuccess = null)
        {
            this.Text = "Kitap Detayı - " + kitapAdi;
            this.Size = new Size(560, 375);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(18, 24, 36);
            DatabaseHelper.SetFormIcon(this);

            // Left Side PictureBox (Cover)
            PictureBox pbCover = new PictureBox();
            pbCover.Size = new Size(180, 240);
            pbCover.Location = new Point(25, 30);
            pbCover.SizeMode = PictureBoxSizeMode.Zoom;
            pbCover.BackColor = Color.FromArgb(28, 35, 50);
            pbCover.Image = DatabaseHelper.GetBookCover(isbn, kitapAdi, yazar, turStr);
            this.Controls.Add(pbCover);

            // Right Side Details Panel
            Panel panelDetails = new Panel();
            panelDetails.Location = new Point(230, 25);
            panelDetails.Size = new Size(300, 240);
            panelDetails.BackColor = Color.Transparent;
            this.Controls.Add(panelDetails);

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = kitapAdi;
            lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Size = new Size(300, 50);
            lblTitle.AutoEllipsis = true;
            panelDetails.Controls.Add(lblTitle);

            // Author
            Label lblAuthor = new Label();
            lblAuthor.Text = "✍️ Yazar: " + yazar;
            lblAuthor.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblAuthor.ForeColor = Color.FromArgb(170, 180, 195);
            lblAuthor.Location = new Point(0, 55);
            lblAuthor.Size = new Size(300, 22);
            panelDetails.Controls.Add(lblAuthor);

            // Genre
            Label lblGenre = new Label();
            lblGenre.Text = "🏷️ Tür: " + turStr;
            lblGenre.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGenre.ForeColor = Color.FromArgb(79, 140, 255);
            lblGenre.Location = new Point(0, 85);
            lblGenre.Size = new Size(300, 22);
            panelDetails.Controls.Add(lblGenre);

            // Publisher
            Label lblPublisher = new Label();
            lblPublisher.Text = "🏢 Yayınevi: " + yayinEvi;
            lblPublisher.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblPublisher.ForeColor = Color.FromArgb(136, 153, 170);
            lblPublisher.Location = new Point(0, 115);
            lblPublisher.Size = new Size(300, 22);
            panelDetails.Controls.Add(lblPublisher);

            // Print Year
            Label lblYear = new Label();
            lblYear.Text = "📅 Basım Yılı: " + basimYili;
            lblYear.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblYear.ForeColor = Color.FromArgb(136, 153, 170);
            lblYear.Location = new Point(0, 140);
            lblYear.Size = new Size(300, 22);
            panelDetails.Controls.Add(lblYear);

            // Pages
            Label lblPages = new Label();
            lblPages.Text = "📄 Sayfa Sayısı: " + sayfaSayisi + " sayfa";
            lblPages.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblPages.ForeColor = Color.FromArgb(136, 153, 170);
            lblPages.Location = new Point(0, 165);
            lblPages.Size = new Size(300, 22);
            panelDetails.Controls.Add(lblPages);

            // Stock
            Color stokRenk = Color.FromArgb(46, 204, 113);
            string stokText = "Stokta Var (" + stok + ")";
            if (stok == 0)
            {
                stokRenk = Color.FromArgb(231, 76, 60);
                stokText = "Tükendi";
            }
            else if (stok <= 3)
            {
                stokRenk = Color.FromArgb(243, 156, 18);
                stokText = "Son " + stok + " Kitap!";
            }

            Label lblStock = new Label();
            lblStock.Text = "📦 Stok Durumu: " + stokText;
            lblStock.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStock.ForeColor = stokRenk;
            lblStock.Location = new Point(0, 190);
            lblStock.Size = new Size(300, 22);
            panelDetails.Controls.Add(lblStock);

            // Buttons panel at bottom
            Button btnClose = new Button();
            btnClose.Text = "Kapat";
            btnClose.Size = new Size(100, 36);
            btnClose.Location = new Point(420, 280);
            btnClose.BackColor = Color.FromArgb(31, 38, 51);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 51, 68);
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, ev) => this.Close();
            this.Controls.Add(btnClose);

            if (rol == "Uye")
            {
                Button btnBorrow = new Button();
                btnBorrow.Text = stok > 0 ? "📖 Ödünç Al" : "❌ Stokta Yok";
                btnBorrow.Size = new Size(130, 36);
                btnBorrow.Location = new Point(275, 280);
                btnBorrow.BackColor = stok > 0 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(192, 57, 43);
                btnBorrow.FlatStyle = FlatStyle.Flat;
                btnBorrow.FlatAppearance.BorderSize = 0;
                if (stok > 0) btnBorrow.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
                else btnBorrow.FlatAppearance.MouseOverBackColor = Color.FromArgb(169, 50, 38);
                btnBorrow.ForeColor = Color.White;
                btnBorrow.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnBorrow.Cursor = Cursors.Hand;

                btnBorrow.Click += (s, ev) =>
                {
                    if (stok <= 0)
                    {
                        ModernMessageBox.Show(this, "\"" + kitapAdi + "\" şu an stokta bulunmamaktadır. Lütfen daha sonra tekrar deneyiniz.", "Stokta Yok", "error");
                        return;
                    }

                    string sureMetni = turStr == "Sözlük" ? "6 saat" : "1 ay";
                    string iadeMetni = turStr == "Sözlük" ? "6 saat" : "30 gün";
                    DialogResult res = ModernMessageBox.ShowConfirm(this, $"\"{kitapAdi}\" kitabını {sureMetni} süreyle ödünç almak istiyor musunuz?", "Ödünç Al", "question");
                    if (res == DialogResult.Yes)
                    {
                        bool basarili = DatabaseHelper.KitapOduncAl(kullaniciId, kitapId);
                        if (basarili)
                        {
                            ModernMessageBox.Show(this, $"\"{kitapAdi}\" başarıyla ödünç alındı.\nLütfen {iadeMetni} içinde iade etmeyi unutmayın.", "Başarılı", "success");
                            onBorrowSuccess?.Invoke();
                            this.Close();
                        }
                        else
                        {
                            ModernMessageBox.Show(this, "Bu kitap şu an stokta yok!", "Hata", "error");
                        }
                    }
                };
                this.Controls.Add(btnBorrow);
            }
        }
    }
}
