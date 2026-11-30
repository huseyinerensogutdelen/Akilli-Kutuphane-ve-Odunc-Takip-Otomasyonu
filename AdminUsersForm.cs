using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace KutuphaneOtomasyonu
{
    public partial class AdminUsersForm : Form
    {
        private int _currentKullaniciId;
        private int selectedKullaniciID = 0;
        private ContextMenuStrip contextMenu;

        public AdminUsersForm(int currentKullaniciId, bool showCloseButton = false)
        {
            InitializeComponent();
            DatabaseHelper.SetFormIcon(this);
            _currentKullaniciId = currentKullaniciId;
            if (btnKapat != null)
            {
                btnKapat.Visible = showCloseButton;
            }

            // Draw custom modern border for input panels
            PaintEventHandler drawBorder = (s, e) => {
                if (s is Panel p)
                {
                    using (Pen pen = new Pen(Color.FromArgb(58, 69, 86), 1))
                    {
                        e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                    }
                }
            };
            panelAd.Paint += drawBorder;
            panelSoyad.Paint += drawBorder;
            panelRol.Paint += drawBorder;
            panelCeza.Paint += drawBorder;

            // Initialize ContextMenu for right-click on user rows
            contextMenu = new ContextMenuStrip();
            contextMenu.Renderer = new DarkToolStripRenderer();
            contextMenu.BackColor = Color.FromArgb(31, 38, 51);
            contextMenu.ForeColor = Color.White;
            
            ToolStripMenuItem menuShowLoans = new ToolStripMenuItem("📖 Ödünç Alınan Kitapları Gör");
            menuShowLoans.ForeColor = Color.White;
            menuShowLoans.Click += (s, e) => {
                ShowLoansPopup();
            };
            contextMenu.Items.Add(menuShowLoans);

            dgvUsers.ContextMenuStrip = contextMenu;

            // Automatically select row on right click and load details
            dgvUsers.CellMouseDown += (s, e) => {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    dgvUsers.ClearSelection();
                    dgvUsers.Rows[e.RowIndex].Selected = true;
                    dgvUsers.CurrentCell = dgvUsers.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    
                    // Trigger cell click logic
                    dgvUsers_CellClick(dgvUsers, new DataGridViewCellEventArgs(e.ColumnIndex, e.RowIndex));
                }
            };
        }

        private void AdminUsersForm_Load(object sender, EventArgs e)
        {
            Listele();
            ClearInputs();
        }

        private void Listele()
        {
            DataTable dt = DatabaseHelper.GetAllKullaniciOduncDurumlari();
            dgvUsers.DataSource = dt;
            
            if (dgvUsers.Columns.Count > 0)
            {
                dgvUsers.Columns["KullaniciID"].HeaderText = "ID";
                dgvUsers.Columns["KullaniciID"].Width = 50;
                
                dgvUsers.Columns["Ad"].Visible = false;
                dgvUsers.Columns["Soyad"].Visible = false;

                dgvUsers.Columns["AdSoyad"].HeaderText = "Ad Soyad";
                dgvUsers.Columns["AdSoyad"].Width = 200;
                
                dgvUsers.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
                dgvUsers.Columns["KullaniciAdi"].Width = 160;

                dgvUsers.Columns["Rol"].HeaderText = "Rol";
                dgvUsers.Columns["Rol"].Width = 100;

                dgvUsers.Columns["ToplamCeza"].HeaderText = "Toplam Ceza (TL)";
                dgvUsers.Columns["ToplamCeza"].Width = 150;
            }
        }

        private void ClearInputs()
        {
            selectedKullaniciID = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            cmbRol.SelectedIndex = -1;
            txtCeza.Clear();

            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            btnCezayiSifirla.Enabled = false;
            btnKitapIade.Enabled = false;
            btnKitapIade.Text = "📕 Ödünç Kitapları Gör / İade Al";
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                selectedKullaniciID = Convert.ToInt32(row.Cells["KullaniciID"].Value);
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
                cmbRol.SelectedItem = row.Cells["Rol"].Value.ToString();
                txtCeza.Text = row.Cells["ToplamCeza"].Value.ToString();

                btnKitapIade.Enabled = true;
                btnKitapIade.Text = "📕 Ödünç Kitapları Gör / İade Al";

                btnGuncelle.Enabled = true;
                btnSil.Enabled = true;
                btnCezayiSifirla.Enabled = true;
            }
        }

        private void ShowLoansPopup()
        {
            if (selectedKullaniciID <= 0) return;

            string fullName = txtAd.Text.Trim() + " " + txtSoyad.Text.Trim();
            using (var popup = new UserLoansPopupForm(selectedKullaniciID, fullName))
            {
                popup.ShowDialog(this);
            }
            Listele();
            ClearInputs();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (selectedKullaniciID <= 0) return;

            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                ModernMessageBox.Show(this, "Ad ve Soyad alanları boş bırakılamaz.", "Hata", "error");
                return;
            }

            if (selectedKullaniciID == _currentKullaniciId && cmbRol.SelectedItem.ToString() != "Admin")
            {
                ModernMessageBox.Show(this, "Kendi yöneticilik (Admin) rolünüzü kaldıramazsınız!", "Hata", "error");
                return;
            }

            if (!decimal.TryParse(txtCeza.Text, out decimal ceza))
            {
                ModernMessageBox.Show(this, "Ceza miktarı geçerli bir sayı olmalıdır.", "Hata", "error");
                return;
            }

            bool ok = DatabaseHelper.UpdateKullanici(selectedKullaniciID, txtAd.Text.Trim(), txtSoyad.Text.Trim(), cmbRol.SelectedItem.ToString(), ceza);
            if (ok)
            {
                ModernMessageBox.Show(this, "Kullanıcı bilgileri başarıyla güncellendi.", "Başarılı", "success");
                Listele();
                ClearInputs();
            }
        }

        private void btnCezayiSifirla_Click(object sender, EventArgs e)
        {
            if (selectedKullaniciID <= 0) return;

            bool ok = DatabaseHelper.UpdateKullanici(selectedKullaniciID, txtAd.Text.Trim(), txtSoyad.Text.Trim(), cmbRol.SelectedItem.ToString(), 0);
            if (ok)
            {
                ModernMessageBox.Show(this, "Kullanıcının birikmiş cezası başarıyla sıfırlandı.", "Başarılı", "success");
                Listele();
                ClearInputs();
            }
        }

        private void btnKitapIade_Click(object sender, EventArgs e)
        {
            ShowLoansPopup();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (selectedKullaniciID <= 0) return;

            if (selectedKullaniciID == _currentKullaniciId)
            {
                ModernMessageBox.Show(this, "Kendi hesabınızı silemezsiniz!", "Hata", "error");
                return;
            }

            DialogResult res = ModernMessageBox.ShowConfirm(this, "Bu kullanıcıyı silmek istediğinize emin misiniz?\n(Kullanıcının aktif ödünç kitapları boşa çıkacak ve tüm geçmiş işlemleri silinecektir!)", "Kullanıcı Silme Onayı", "warning");
            if (res == DialogResult.Yes)
            {
                bool ok = DatabaseHelper.DeleteKullanici(selectedKullaniciID);
                if (ok)
                {
                    ModernMessageBox.Show(this, "Kullanıcı ve tüm verileri başarıyla silindi.", "Başarılı", "success");
                    Listele();
                    ClearInputs();
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    public class DarkToolStripRenderer : ToolStripProfessionalRenderer
    {
        public DarkToolStripRenderer() : base(new DarkColorTable())
        {
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = Color.White;
            base.OnRenderItemText(e);
        }
    }

    public class DarkColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Color.FromArgb(31, 38, 51);
        public override Color ImageMarginGradientBegin => Color.FromArgb(31, 38, 51);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(31, 38, 51);
        public override Color ImageMarginGradientEnd => Color.FromArgb(31, 38, 51);
        public override Color MenuBorder => Color.FromArgb(58, 69, 86);
        public override Color MenuItemSelected => Color.FromArgb(79, 140, 255);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(79, 140, 255);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(79, 140, 255);
        public override Color MenuItemBorder => Color.FromArgb(79, 140, 255);
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(31, 38, 51);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(31, 38, 51);
    }
}
