using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class AboutForm : Form
    {
        private Label lblAppTitle;
        private Label lblDeveloper;
        private Label lblStudentNo;
        private Label lblVersion;
        private Panel panelCard;

        public AboutForm()
        {
            InitializeComponent();
            DatabaseHelper.SetFormIcon(this);
        }

        private void InitializeComponent()
        {
            this.Text = "Hakkımızda";
            this.Size = new Size(900, 520);
            this.BackColor = Color.FromArgb(18, 24, 36);

            // Container card
            panelCard = new Panel();
            panelCard.BackColor = Color.FromArgb(31, 38, 51);
            panelCard.Size = new Size(500, 300);
            panelCard.Location = new Point((this.Width - panelCard.Width) / 2, (this.Height - panelCard.Height) / 2);
            panelCard.Anchor = AnchorStyles.None;
            this.Controls.Add(panelCard);

            // Paint border around card
            panelCard.Paint += (s, e) => {
                using (Pen pen = new Pen(Color.FromArgb(79, 140, 255), 2))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, panelCard.Width - 1, panelCard.Height - 1);
                }
            };

            // App Title
            lblAppTitle = new Label();
            lblAppTitle.Text = "Akıllı Kütüphane";
            lblAppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(30, 40);
            lblAppTitle.Size = new Size(440, 45);
            lblAppTitle.TextAlign = ContentAlignment.MiddleCenter;
            panelCard.Controls.Add(lblAppTitle);

            // Separator line
            Panel pLine = new Panel();
            pLine.BackColor = Color.FromArgb(79, 140, 255);
            pLine.Location = new Point(50, 100);
            pLine.Size = new Size(400, 2);
            panelCard.Controls.Add(pLine);

            // Developer Name
            lblDeveloper = new Label();
            lblDeveloper.Text = "Geliştirici: Hüseyin Eren Söğütdelen";
            lblDeveloper.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeveloper.ForeColor = Color.FromArgb(200, 210, 220);
            lblDeveloper.Location = new Point(30, 120);
            lblDeveloper.Size = new Size(440, 30);
            lblDeveloper.TextAlign = ContentAlignment.MiddleCenter;
            panelCard.Controls.Add(lblDeveloper);

            // Student Number
            lblStudentNo = new Label();
            lblStudentNo.Text = "Okul Numarası: 25380101069";
            lblStudentNo.Font = new Font("Segoe UI", 12F);
            lblStudentNo.ForeColor = Color.FromArgb(136, 153, 170);
            lblStudentNo.Location = new Point(30, 160);
            lblStudentNo.Size = new Size(440, 30);
            lblStudentNo.TextAlign = ContentAlignment.MiddleCenter;
            panelCard.Controls.Add(lblStudentNo);

            // İletişim
            Label lblIletisim = new Label();
            lblIletisim.Text = "İletişim: 0544 951 9744";
            lblIletisim.Font = new Font("Segoe UI", 12F);
            lblIletisim.ForeColor = Color.FromArgb(136, 153, 170);
            lblIletisim.Location = new Point(30, 195);
            lblIletisim.Size = new Size(440, 30);
            lblIletisim.TextAlign = ContentAlignment.MiddleCenter;
            panelCard.Controls.Add(lblIletisim);

            // Version
            lblVersion = new Label();
            lblVersion.Text = "Versiyon: v1.1.0";
            lblVersion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVersion.ForeColor = Color.FromArgb(46, 204, 113); // Neon green
            lblVersion.Location = new Point(30, 240);
            lblVersion.Size = new Size(440, 30);
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            panelCard.Controls.Add(lblVersion);

            this.Resize += AboutForm_Resize;
        }

        private void AboutForm_Resize(object sender, EventArgs e)
        {
            panelCard.Left = (this.Width - panelCard.Width) / 2;
            panelCard.Top = (this.Height - panelCard.Height) / 2;
        }
    }
}
