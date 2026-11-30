using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public class SplashScreenForm : Form
    {
        private System.Windows.Forms.Timer timerProgress;
        private int progressValue = 0;
        private System.Windows.Forms.Timer timerFade;
        private double opacityVal = 0.0;
        private float animationAngle = 0f;

        public SplashScreenForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(18, 24, 36);
            this.DoubleBuffered = true;
            this.Opacity = 0;
            DatabaseHelper.SetFormIcon(this);

            this.Paint += SplashScreenForm_Paint;

            // Fade-in timer
            timerFade = new System.Windows.Forms.Timer();
            timerFade.Interval = 20;
            timerFade.Tick += (s, e) => {
                if (opacityVal < 1.0)
                {
                    opacityVal += 0.05;
                    this.Opacity = opacityVal;
                }
                else
                {
                    timerFade.Stop();
                }
            };
            timerFade.Start();

            // Progress timer
            timerProgress = new System.Windows.Forms.Timer();
            timerProgress.Interval = 15;
            bool dbInitStarted = false;
            bool dbInitDone = false;
            timerProgress.Tick += (s, e) => {
                animationAngle += 3f;

                // Start DB init early in the animation on a background thread
                if (!dbInitStarted)
                {
                    dbInitStarted = true;
                    System.Threading.Tasks.Task.Run(() => {
                        try { DatabaseHelper.InitializeDatabase(); } catch { }
                        dbInitDone = true;
                    });
                }

                if (progressValue < 100)
                {
                    // Fast progress up to 70, then wait for DB, then finish
                    if (progressValue < 70)
                        progressValue += 3;
                    else if (dbInitDone)
                        progressValue += 5;
                    else
                        progressValue += 1; // slow crawl while waiting for DB
                    
                    if (progressValue > 100) progressValue = 100;
                }
                else
                {
                    timerProgress.Stop();
                    // Smooth transition to Login
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                this.Invalidate();
            };
            timerProgress.Start();
        }

        private void SplashScreenForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = this.Width;
            int h = this.Height;
            int cx = w / 2;
            int cy = h / 2 - 50;

            // 1. Draw glowing background radial gradient
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(cx - 250, cy - 250, 500, 500);
                using (PathGradientBrush pgb = new PathGradientBrush(gp))
                {
                    pgb.CenterColor = Color.FromArgb(25, 79, 140, 255); // neon blue glow center
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillEllipse(pgb, cx - 250, cy - 250, 500, 500);
                }
            }

            // 2. Draw digital network nodes around the book
            int nodeCount = 6;
            PointF[] nodes = new PointF[nodeCount];
            float radius = 130f;
            for (int i = 0; i < nodeCount; i++)
            {
                double angle = (i * 2 * Math.PI / nodeCount) + (animationAngle * Math.PI / 180.0);
                nodes[i] = new PointF(
                    (float)(cx + radius * Math.Cos(angle)),
                    (float)(cy + radius * Math.Sin(angle))
                );
            }

            // Draw connection lines
            using (Pen linePen = new Pen(Color.FromArgb(40, 79, 140, 255), 1.5f))
            {
                linePen.DashStyle = DashStyle.Dot;
                for (int i = 0; i < nodeCount; i++)
                {
                    g.DrawLine(linePen, cx, cy, nodes[i].X, nodes[i].Y);
                    g.DrawLine(linePen, nodes[i].X, nodes[i].Y, nodes[(i + 1) % nodeCount].X, nodes[(i + 1) % nodeCount].Y);
                }
            }

            // Draw glowing node circles
            foreach (var node in nodes)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(79, 140, 255)))
                {
                    g.FillEllipse(brush, node.X - 5, node.Y - 5, 10, 10);
                }
                using (Pen glowPen = new Pen(Color.FromArgb(100, 79, 140, 255), 2))
                {
                    g.DrawEllipse(glowPen, node.X - 8, node.Y - 8, 16, 16);
                }
            }

            // 3. Draw modern book icon in the center using Bezier curves
            using (GraphicsPath bookPath = new GraphicsPath())
            {
                // Left page
                bookPath.StartFigure();
                bookPath.AddBezier(
                    new PointF(cx, cy + 20),
                    new PointF(cx - 30, cy + 5),
                    new PointF(cx - 60, cy + 5),
                    new PointF(cx - 80, cy + 20)
                );
                bookPath.AddLine(cx - 80, cy + 20, cx - 80, cy - 30);
                bookPath.AddBezier(
                    new PointF(cx - 80, cy - 30),
                    new PointF(cx - 60, cy - 45),
                    new PointF(cx - 30, cy - 45),
                    new PointF(cx, cy - 30)
                );
                bookPath.AddLine(cx, cy - 30, cx, cy + 20);

                // Right page
                bookPath.StartFigure();
                bookPath.AddBezier(
                    new PointF(cx, cy + 20),
                    new PointF(cx + 30, cy + 5),
                    new PointF(cx + 60, cy + 5),
                    new PointF(cx + 80, cy + 20)
                );
                bookPath.AddLine(cx + 80, cy + 20, cx + 80, cy - 30);
                bookPath.AddBezier(
                    new PointF(cx + 80, cy - 30),
                    new PointF(cx + 60, cy - 45),
                    new PointF(cx + 30, cy - 45),
                    new PointF(cx, cy - 30)
                );
                bookPath.AddLine(cx, cy - 30, cx, cy + 20);

                // Draw book glow
                using (Pen outerGlow = new Pen(Color.FromArgb(40, 79, 140, 255), 8))
                {
                    outerGlow.LineJoin = LineJoin.Round;
                    g.DrawPath(outerGlow, bookPath);
                }
                using (Pen innerGlow = new Pen(Color.FromArgb(120, 79, 140, 255), 4))
                {
                    innerGlow.LineJoin = LineJoin.Round;
                    g.DrawPath(innerGlow, bookPath);
                }
                using (Pen mainPen = new Pen(Color.White, 2.5f))
                {
                    mainPen.LineJoin = LineJoin.Round;
                    g.DrawPath(mainPen, bookPath);
                }
            }

            // Draw text page lines inside book
            using (Pen pageLinePen = new Pen(Color.FromArgb(150, 79, 140, 255), 2))
            {
                g.DrawLine(pageLinePen, cx - 25, cy - 20, cx - 65, cy - 20);
                g.DrawLine(pageLinePen, cx - 25, cy - 10, cx - 65, cy - 10);
                g.DrawLine(pageLinePen, cx - 25, cy, cx - 55, cy);

                g.DrawLine(pageLinePen, cx + 25, cy - 20, cx + 65, cy - 20);
                g.DrawLine(pageLinePen, cx + 25, cy - 10, cx + 65, cy - 10);
                g.DrawLine(pageLinePen, cx + 25, cy, cx + 55, cy);
            }

            // 4. Branding text
            string titleText = "AKILLI KÜTÜPHANE";
            string subtitleText = "Geleceğin Dijital Kütüphane Yönetim Sistemi";
            using (Font titleFont = new Font("Segoe UI", 28, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 12))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(136, 153, 170)))
            {
                SizeF titleSize = g.MeasureString(titleText, titleFont);
                g.DrawString(titleText, titleFont, textBrush, cx - titleSize.Width / 2, cy + 100);

                SizeF subSize = g.MeasureString(subtitleText, subFont);
                g.DrawString(subtitleText, subFont, subBrush, cx - subSize.Width / 2, cy + 155);
            }

            // 5. Animated progress bar
            int pbWidth = 400;
            int pbHeight = 4;
            int pbx = cx - pbWidth / 2;
            int pby = cy + 220;

            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(42, 51, 68)))
            {
                g.FillRectangle(trackBrush, pbx, pby, pbWidth, pbHeight);
            }

            int fillWidth = (pbWidth * progressValue) / 100;
            if (fillWidth > 0)
            {
                using (LinearGradientBrush fillBrush = new LinearGradientBrush(
                    new Rectangle(pbx, pby, fillWidth, pbHeight),
                    Color.FromArgb(79, 140, 255),
                    Color.FromArgb(46, 204, 113),
                    0f))
                {
                    g.FillRectangle(fillBrush, pbx, pby, fillWidth, pbHeight);
                }
            }

            string percentText = $"Yükleniyor... {progressValue}%";
            using (Font percentFont = new Font("Segoe UI", 9))
            using (SolidBrush pbTextBrush = new SolidBrush(Color.FromArgb(136, 153, 170)))
            {
                SizeF pctSize = g.MeasureString(percentText, percentFont);
                g.DrawString(percentText, percentFont, pbTextBrush, cx - pctSize.Width / 2, pby + 12);
            }
        }
    }
}
