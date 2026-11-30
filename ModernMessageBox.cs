using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class ModernMessageBox : Form
    {
        private Label lblTitle;
        private Label lblMessage;
        private Button btnOk;
        private Button? btnCancel;
        private Label lblIcon;
        private System.Windows.Forms.Timer timerFade;

        public ModernMessageBox(string message, string title, string type = "info", bool isConfirmation = false)
        {
            this.Text = title;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(31, 38, 51); // Lighter card background
            this.Opacity = 0;
            this.ShowInTaskbar = false;

            // Draw a thin border around the form
            this.Paint += (s, e) => {
                using (Pen pen = new Pen(Color.FromArgb(79, 140, 255), 2))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            };

            // Custom Title
            lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(380, 30);
            this.Controls.Add(lblTitle);

            // Message Type Icon
            string iconSymbol = "ℹ️";
            Color accentColor = Color.FromArgb(79, 140, 255);
            if (type.ToLower() == "success") 
            { 
                iconSymbol = "✔️"; 
                accentColor = Color.FromArgb(46, 204, 113); 
            }
            else if (type.ToLower() == "warning") 
            { 
                iconSymbol = "⚠️"; 
                accentColor = Color.FromArgb(243, 156, 18); 
            }
            else if (type.ToLower() == "error") 
            { 
                iconSymbol = "❌"; 
                accentColor = Color.FromArgb(231, 76, 60); 
            }
            else if (type.ToLower() == "question") 
            { 
                iconSymbol = "❓"; 
                accentColor = Color.FromArgb(79, 140, 255); 
            }

            lblIcon = new Label();
            lblIcon.Text = iconSymbol;
            lblIcon.Font = new Font("Segoe UI", 24F);
            lblIcon.ForeColor = accentColor;
            lblIcon.Location = new Point(20, 65);
            lblIcon.Size = new Size(50, 60);
            lblIcon.TextAlign = ContentAlignment.TopCenter;
            this.Controls.Add(lblIcon);

            // Custom Message
            lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Font = new Font("Segoe UI", 10F);
            lblMessage.ForeColor = Color.FromArgb(200, 210, 220);
            lblMessage.Location = new Point(80, 65);
            Size proposedSize = new Size(320, int.MaxValue);
            Size measuredSize = TextRenderer.MeasureText(message, lblMessage.Font, proposedSize, TextFormatFlags.WordBreak);
            int calculatedMessageHeight = Math.Max(70, measuredSize.Height + 15);
            lblMessage.Size = new Size(320, calculatedMessageHeight);
            int formHeight = 65 + calculatedMessageHeight + 20 + 36 + 20;
            this.Size = new Size(420, formHeight);
            lblMessage.TextAlign = ContentAlignment.TopLeft;
            this.Controls.Add(lblMessage);

            // OK / YES Button
            btnOk = new Button();
            btnOk.Text = isConfirmation ? "Evet" : "Tamam";
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOk.BackColor = accentColor;
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Size = new Size(120, 36);
            btnOk.Location = new Point(this.Width - 140, this.Height - 56);
            btnOk.Cursor = Cursors.Hand;
            btnOk.Click += (s, e) => {
                // Fade out animation
                System.Windows.Forms.Timer fadeOut = new System.Windows.Forms.Timer();
                fadeOut.Interval = 10;
                fadeOut.Tick += (s2, e2) => {
                    this.Opacity -= 0.15;
                    if (this.Opacity <= 0)
                    {
                        fadeOut.Stop();
                        this.DialogResult = isConfirmation ? DialogResult.Yes : DialogResult.OK;
                        this.Close();
                    }
                };
                fadeOut.Start();
            };
            this.Controls.Add(btnOk);

            // CANCEL / NO Button (only for confirmations)
            if (isConfirmation)
            {
                btnCancel = new Button();
                btnCancel.Text = "Hayır";
                btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btnCancel.BackColor = Color.FromArgb(58, 69, 86);
                btnCancel.ForeColor = Color.White;
                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.Size = new Size(120, 36);
                btnCancel.Location = new Point(this.Width - 270, this.Height - 56);
                btnCancel.Cursor = Cursors.Hand;
                btnCancel.Click += (s, e) => {
                    // Fade out animation
                    System.Windows.Forms.Timer fadeOut = new System.Windows.Forms.Timer();
                    fadeOut.Interval = 10;
                    fadeOut.Tick += (s2, e2) => {
                        this.Opacity -= 0.15;
                        if (this.Opacity <= 0)
                        {
                            fadeOut.Stop();
                            this.DialogResult = DialogResult.No;
                            this.Close();
                        }
                    };
                    fadeOut.Start();
                };
                this.Controls.Add(btnCancel);
            }

            // Fade-in timer
            timerFade = new System.Windows.Forms.Timer();
            timerFade.Interval = 10;
            timerFade.Tick += (s, e) => {
                this.Opacity += 0.15;
                if (this.Opacity >= 1)
                {
                    timerFade.Stop();
                }
            };
            timerFade.Start();
        }

        public static DialogResult Show(IWin32Window owner, string message, string title, string type = "info")
        {
            using (var msgBox = new ModernMessageBox(message, title, type, false))
            {
                return msgBox.ShowDialog(owner);
            }
        }

        public static DialogResult ShowConfirm(IWin32Window owner, string message, string title, string type = "warning")
        {
            using (var msgBox = new ModernMessageBox(message, title, type, true))
            {
                return msgBox.ShowDialog(owner);
            }
        }
    }
}
