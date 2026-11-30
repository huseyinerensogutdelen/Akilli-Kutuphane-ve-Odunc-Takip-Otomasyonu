using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class UserLoansPopupForm : Form
    {
        private int _kullaniciId;
        private string _kullaniciAdSoyad;
        private DataGridView dgvLoans;
        private Button btnIadeAl;
        private Button btnClose;
        private Label lblTitle;
        private int selectedIslemID = 0;

        public UserLoansPopupForm(int kullaniciId, string kullaniciAdSoyad)
        {
            this._kullaniciId = kullaniciId;
            this._kullaniciAdSoyad = kullaniciAdSoyad;
            DatabaseHelper.SetFormIcon(this);

            this.Size = new Size(650, 400);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(22, 29, 42); // Sidebar dark color

            // Paint border
            this.Paint += (s, e) => {
                using (Pen pen = new Pen(Color.FromArgb(79, 140, 255), 2))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            };

            // Title Label
            lblTitle = new Label();
            lblTitle.Text = $"📖 {kullaniciAdSoyad} - Aktif Ödünç Kitaplar";
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(79, 140, 255);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(610, 30);
            this.Controls.Add(lblTitle);

            // DataGridView setup
            dgvLoans = new DataGridView();
            dgvLoans.AllowUserToAddRows = false;
            dgvLoans.AllowUserToDeleteRows = false;
            dgvLoans.BackgroundColor = System.Drawing.Color.FromArgb(18, 24, 36);
            dgvLoans.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvLoans.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLoans.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvLoans.GridColor = System.Drawing.Color.FromArgb(42, 51, 68);

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(79, 140, 255);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            headerStyle.SelectionForeColor = Color.FromArgb(79, 140, 255);
            dgvLoans.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvLoans.ColumnHeadersHeight = 35;
            dgvLoans.EnableHeadersVisualStyles = false;

            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            rowStyle.BackColor = System.Drawing.Color.FromArgb(24, 31, 44);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 230);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            rowStyle.SelectionForeColor = System.Drawing.Color.White;
            rowStyle.Font = new Font("Segoe UI", 9.5F);
            dgvLoans.RowsDefaultCellStyle = rowStyle;

            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            altRowStyle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 230);
            altRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            altRowStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvLoans.AlternatingRowsDefaultCellStyle = altRowStyle;

            dgvLoans.Location = new Point(20, 65);
            dgvLoans.Size = new Size(610, 250);
            dgvLoans.ReadOnly = true;
            dgvLoans.RowHeadersVisible = false;
            dgvLoans.RowTemplate.Height = 34;
            dgvLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoans.CellClick += dgvLoans_CellClick;
            this.Controls.Add(dgvLoans);

            // Action Buttons
            btnIadeAl = new Button();
            btnIadeAl.Text = "📕 Kitabı İade Al";
            btnIadeAl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIadeAl.BackColor = Color.FromArgb(79, 140, 255);
            btnIadeAl.ForeColor = Color.White;
            btnIadeAl.FlatStyle = FlatStyle.Flat;
            btnIadeAl.FlatAppearance.BorderSize = 0;
            btnIadeAl.Size = new Size(180, 36);
            btnIadeAl.Location = new Point(20, 335);
            btnIadeAl.Cursor = Cursors.Hand;
            btnIadeAl.Enabled = false;
            btnIadeAl.Click += btnIadeAl_Click;
            this.Controls.Add(btnIadeAl);

            btnClose = new Button();
            btnClose.Text = "✕ Kapat";
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.BackColor = Color.FromArgb(58, 69, 86);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Size = new Size(120, 36);
            btnClose.Location = new Point(510, 335);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            this.Load += UserLoansPopupForm_Load;
        }

        private void UserLoansPopupForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            DataTable dt = DatabaseHelper.GetKullaniciAktifOduncKitaplari(_kullaniciId);
            dgvLoans.DataSource = dt;

            if (dgvLoans.Columns.Count > 0)
            {
                dgvLoans.Columns["IslemID"].Visible = false;
                dgvLoans.Columns["KitapID"].Visible = false;
                
                dgvLoans.Columns["KitapAdi"].HeaderText = "Kitap Adı";
                dgvLoans.Columns["KitapAdi"].Width = 250;
                
                dgvLoans.Columns["AlisTarihi"].HeaderText = "Alış Tarihi";
                dgvLoans.Columns["AlisTarihi"].Width = 160;
                
                dgvLoans.Columns["SonTeslimTarihi"].HeaderText = "Son Teslim Tarihi";
                dgvLoans.Columns["SonTeslimTarihi"].Width = 160;
            }

            btnIadeAl.Enabled = false;
            selectedIslemID = 0;
        }

        private void dgvLoans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoans.Rows[e.RowIndex];
                selectedIslemID = Convert.ToInt32(row.Cells["IslemID"].Value);
                btnIadeAl.Enabled = true;
            }
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (selectedIslemID <= 0) return;

            DialogResult res = ModernMessageBox.ShowConfirm(this, "Bu kitabı kütüphaneye iade almak istiyor musunuz?", "Kitap İade Al", "question");
            if (res == DialogResult.Yes)
            {
                bool ok = DatabaseHelper.KitapIadeEt(selectedIslemID);
                if (ok)
                {
                    ModernMessageBox.Show(this, "Kitap başarıyla iade alındı.", "Başarılı", "success");
                    Listele();
                }
            }
        }
    }
}
