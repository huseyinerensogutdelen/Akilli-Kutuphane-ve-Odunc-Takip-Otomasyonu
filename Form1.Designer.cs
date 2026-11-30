namespace KutuphaneOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelSidebar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInputs = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtISBN = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtYazar = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSayfa = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtYayinEvi = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtYil = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblArama = new System.Windows.Forms.Label();
            this.panelSearchContainer = new System.Windows.Forms.Panel();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnRaporla = new System.Windows.Forms.Button();
            this.btnHakkinda = new System.Windows.Forms.Button();
            this.dgvKitaplar = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();

            this.panelSidebar.SuspendLayout();
            this.panelInputs.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).BeginInit();
            this.SuspendLayout();
            
            // ===== SIDEBAR =====
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(22, 29, 42);
            this.panelSidebar.Controls.Add(this.lblTitle);
            this.panelSidebar.Controls.Add(this.panelInputs);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Size = new System.Drawing.Size(320, 650);
            
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Size = new System.Drawing.Size(280, 30);
            this.lblTitle.Text = "📖 KİTAP YÖNETİMİ";
            
            // panelInputs
            this.panelInputs.Controls.Add(this.label1);
            this.panelInputs.Controls.Add(this.txtISBN);
            this.panelInputs.Controls.Add(this.label2);
            this.panelInputs.Controls.Add(this.txtAd);
            this.panelInputs.Controls.Add(this.label3);
            this.panelInputs.Controls.Add(this.txtYazar);
            this.panelInputs.Controls.Add(this.label4);
            this.panelInputs.Controls.Add(this.txtSayfa);
            this.panelInputs.Controls.Add(this.label5);
            this.panelInputs.Controls.Add(this.txtYayinEvi);
            this.panelInputs.Controls.Add(this.label6);
            this.panelInputs.Controls.Add(this.txtYil);
            this.panelInputs.Controls.Add(this.label7);
            this.panelInputs.Controls.Add(this.txtStok);
            this.panelInputs.Controls.Add(this.lblTur);
            this.panelInputs.Controls.Add(this.cmbTur);
            this.panelInputs.Controls.Add(this.btnEkle);
            this.panelInputs.Controls.Add(this.btnGuncelle);
            this.panelInputs.Controls.Add(this.btnSil);
            this.panelInputs.Controls.Add(this.btnTemizle);
            this.panelInputs.Location = new System.Drawing.Point(20, 70);
            this.panelInputs.Size = new System.Drawing.Size(280, 560);

            // --- Input Labels & TextBoxes (Dark Theme) ---
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Text = "ISBN Numarası";
            this.txtISBN.Location = new System.Drawing.Point(0, 20);
            this.txtISBN.Size = new System.Drawing.Size(280, 25);
            this.txtISBN.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtISBN.ForeColor = System.Drawing.Color.White;
            this.txtISBN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtISBN.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.Location = new System.Drawing.Point(0, 55);
            this.label2.Text = "Kitap Adı";
            this.txtAd.Location = new System.Drawing.Point(0, 75);
            this.txtAd.Size = new System.Drawing.Size(280, 25);
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtAd.ForeColor = System.Drawing.Color.White;
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.Location = new System.Drawing.Point(0, 110);
            this.label3.Text = "Yazar Adı";
            this.txtYazar.Location = new System.Drawing.Point(0, 130);
            this.txtYazar.Size = new System.Drawing.Size(280, 25);
            this.txtYazar.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtYazar.ForeColor = System.Drawing.Color.White;
            this.txtYazar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYazar.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.Location = new System.Drawing.Point(0, 220);
            this.label4.Text = "Sayfa Sayısı";
            this.txtSayfa.Location = new System.Drawing.Point(0, 240);
            this.txtSayfa.Size = new System.Drawing.Size(280, 25);
            this.txtSayfa.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtSayfa.ForeColor = System.Drawing.Color.White;
            this.txtSayfa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSayfa.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.Location = new System.Drawing.Point(0, 275);
            this.label5.Text = "Yayın Evi";
            this.txtYayinEvi.Location = new System.Drawing.Point(0, 295);
            this.txtYayinEvi.Size = new System.Drawing.Size(280, 25);
            this.txtYayinEvi.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtYayinEvi.ForeColor = System.Drawing.Color.White;
            this.txtYayinEvi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYayinEvi.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.Location = new System.Drawing.Point(0, 330);
            this.label6.Text = "Basım Yılı";
            this.txtYil.Location = new System.Drawing.Point(0, 350);
            this.txtYil.Size = new System.Drawing.Size(280, 25);
            this.txtYil.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtYil.ForeColor = System.Drawing.Color.White;
            this.txtYil.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYil.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label7.Location = new System.Drawing.Point(0, 385);
            this.label7.Text = "Mevcut Stok";
            this.txtStok.Location = new System.Drawing.Point(0, 405);
            this.txtStok.Size = new System.Drawing.Size(280, 25);
            this.txtStok.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtStok.ForeColor = System.Drawing.Color.White;
            this.txtStok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStok.Font = new System.Drawing.Font("Segoe UI", 10F);

            // --- Tur Selection ---
            this.lblTur.AutoSize = true;
            this.lblTur.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblTur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTur.Location = new System.Drawing.Point(0, 165);
            this.lblTur.Text = "Kitap Türü";
            
            this.cmbTur.Location = new System.Drawing.Point(0, 185);
            this.cmbTur.Size = new System.Drawing.Size(280, 25);
            this.cmbTur.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.cmbTur.ForeColor = System.Drawing.Color.White;
            this.cmbTur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTur.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbTur.Items.AddRange(new object[] { "Roman", "Klasik", "Distopya", "Bilim Kurgu", "Şiir", "Tarih", "Felsefe", "Polisiye", "Sözlük", "Genel" });

            // --- Action Buttons (Dark Theme) ---
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEkle.Location = new System.Drawing.Point(0, 445);
            this.btnEkle.Size = new System.Drawing.Size(135, 40);
            this.btnEkle.Text = "✚ Yeni Ekle";
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.Location = new System.Drawing.Point(145, 445);
            this.btnGuncelle.Size = new System.Drawing.Size(135, 40);
            this.btnGuncelle.Text = "✎ Güncelle";
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.Location = new System.Drawing.Point(0, 495);
            this.btnSil.Size = new System.Drawing.Size(135, 40);
            this.btnSil.Text = "🗑 Sil";
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(58, 69, 86);
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.Location = new System.Drawing.Point(145, 495);
            this.btnTemizle.Size = new System.Drawing.Size(135, 40);
            this.btnTemizle.Text = "↺ Temizle";
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            // tableLayoutPanelMain
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanelMain.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelMain.ColumnCount = 1;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.RowCount = 2;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Controls.Add(this.panelHeader, 0, 0);
            this.tableLayoutPanelMain.Controls.Add(this.dgvKitaplar, 0, 1);
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(20, 20);
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(840, 610);

            // ===== MAIN CONTENT =====
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.panelMain.Controls.Add(this.tableLayoutPanelMain);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(320, 0);
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(880, 650);

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            this.panelHeader.Controls.Add(this.lblArama);
            this.panelHeader.Controls.Add(this.panelSearchContainer);
            this.panelHeader.Controls.Add(this.btnRaporla);
            this.panelHeader.Controls.Add(this.btnHakkinda);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(840, 65);
            this.panelHeader.Padding = new System.Windows.Forms.Padding(10);

            // Header Items
            this.lblArama.AutoSize = true;
            this.lblArama.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblArama.ForeColor = System.Drawing.Color.FromArgb(136, 153, 170);
            this.lblArama.Location = new System.Drawing.Point(15, 22);
            this.lblArama.Text = "🔍 Hızlı Arama:";
            this.lblArama.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            // panelSearchContainer
            this.panelSearchContainer.Location = new System.Drawing.Point(140, 15);
            this.panelSearchContainer.Size = new System.Drawing.Size(365, 35);
            this.panelSearchContainer.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.panelSearchContainer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panelSearchContainer.Paint += (s, e) => {
                using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(62, 72, 90), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.panelSearchContainer.Width - 1, this.panelSearchContainer.Height - 1);
                }
            };
            this.panelSearchContainer.Controls.Add(this.txtArama);
 
            // txtArama
            this.txtArama.Location = new System.Drawing.Point(10, 8);
            this.txtArama.Size = new System.Drawing.Size(345, 20);
            this.txtArama.BackColor = System.Drawing.Color.FromArgb(42, 51, 68);
            this.txtArama.ForeColor = System.Drawing.Color.White;
            this.txtArama.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtArama.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);

            this.btnRaporla.BackColor = System.Drawing.Color.FromArgb(243, 156, 18);
            this.btnRaporla.FlatAppearance.BorderSize = 0;
            this.btnRaporla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporla.ForeColor = System.Drawing.Color.White;
            this.btnRaporla.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRaporla.Location = new System.Drawing.Point(525, 15);
            this.btnRaporla.Size = new System.Drawing.Size(140, 35);
            this.btnRaporla.Text = "📊 Detaylı Rapor";
            this.btnRaporla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporla.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRaporla.Click += new System.EventHandler(this.btnRaporla_Click);

            // btnHakkinda
            this.btnHakkinda.BackColor = System.Drawing.Color.FromArgb(58, 69, 86);
            this.btnHakkinda.FlatAppearance.BorderSize = 0;
            this.btnHakkinda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHakkinda.ForeColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.btnHakkinda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHakkinda.Location = new System.Drawing.Point(675, 15);
            this.btnHakkinda.Size = new System.Drawing.Size(150, 35);
            this.btnHakkinda.Text = "ℹ️ Sistem Hakkında";
            this.btnHakkinda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHakkinda.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnHakkinda.Click += new System.EventHandler(this.btnHakkinda_Click);

            // ===== DATA GRID VIEW (Dark Theme) =====
            this.dgvKitaplar.BackgroundColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.dgvKitaplar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKitaplar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvKitaplar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvKitaplar.GridColor = System.Drawing.Color.FromArgb(42, 51, 68);

            // Header Style
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(79, 140, 255);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKitaplar.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvKitaplar.ColumnHeadersHeight = 42;
            this.dgvKitaplar.EnableHeadersVisualStyles = false;

            // Row Style
            rowStyle.BackColor = System.Drawing.Color.FromArgb(24, 31, 44);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 230);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            rowStyle.SelectionForeColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvKitaplar.RowsDefaultCellStyle = rowStyle;

            // Alternating Row Style
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(31, 38, 51);
            altRowStyle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 230);
            altRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(79, 140, 255);
            altRowStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvKitaplar.AlternatingRowsDefaultCellStyle = altRowStyle;

            this.dgvKitaplar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKitaplar.ReadOnly = true;
            this.dgvKitaplar.RowHeadersVisible = false;
            this.dgvKitaplar.RowTemplate.Height = 36;
            this.dgvKitaplar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKitaplar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKitaplar_CellClick);

            // ===== FORM1 =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 24, 36);
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitap Yönetimi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            this.panelInputs.ResumeLayout(false);
            this.panelInputs.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelInputs;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.DataGridView dgvKitaplar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Panel panelSearchContainer;

        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblArama;
        
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtYazar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSayfa;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtYayinEvi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtYil;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;

        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnRaporla;
        private System.Windows.Forms.Button btnHakkinda;
    }
}
