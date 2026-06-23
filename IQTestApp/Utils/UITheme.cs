using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IQTestApp.Utils
{
    /// <summary>
    /// Centralised UI theme constants and helpers for consistent styling across all forms.
    /// Color palette: deep navy background, vibrant indigo accent, white text.
    /// </summary>
    public static class UITheme
    {
        // ── Palette (modern dark, indigo→violet accent) ──────────────────────
        public static readonly Color BgDark       = Color.FromArgb(13,  17,  33);   // near-black navy
        public static readonly Color BgGradTop    = Color.FromArgb(20,  24,  48);   // gradient start
        public static readonly Color BgGradBottom = Color.FromArgb(28,  18,  56);   // gradient end (violet tint)
        public static readonly Color BgCard       = Color.FromArgb(26,  32,  58);   // card surface
        public static readonly Color BgPanel      = Color.FromArgb(20,  26,  50);   // side panel
        public static readonly Color Accent       = Color.FromArgb(109, 99,  255);  // vivid indigo
        public static readonly Color AccentHover  = Color.FromArgb(129, 120, 255);  // lighter on hover
        public static readonly Color AccentSoft   = Color.FromArgb(180, 190, 255);  // soft indigo text
        public static readonly Color AccentViolet = Color.FromArgb(167, 99,  255);  // violet (gradient pair)
        public static readonly Color TextPrimary  = Color.FromArgb(244, 247, 255);  // near-white
        public static readonly Color TextMuted    = Color.FromArgb(150, 160, 190);  // muted slate
        public static readonly Color InputBg       = Color.FromArgb(30,  37,  64);   // input surface
        public static readonly Color InputBorder   = Color.FromArgb(58,  68,  104);  // input border
        public static readonly Color Success       = Color.FromArgb(52,  211, 153);  // emerald
        public static readonly Color Danger        = Color.FromArgb(248, 113, 113);  // red
        public static readonly Color Gold          = Color.FromArgb(251, 191, 36);   // amber

        // ── Fonts ────────────────────────────────────────────────────────────
        public static readonly Font FontTitle    = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font FontSubtitle = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font FontBody     = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontSmall    = new Font("Segoe UI", 9f,  FontStyle.Regular);
        public static readonly Font FontMuted    = new Font("Segoe UI", 9f,  FontStyle.Regular);
        public static readonly Font FontBtn      = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font FontLogo     = new Font("Segoe UI", 16f, FontStyle.Bold);

        // ── Apply base form style ─────────────────────────────────────────────
        public static void ApplyFormTheme(Form form)
        {
            form.BackColor = BgDark;
            form.ForeColor = TextPrimary;
        }

        // ── Keep a control's rounded Region in sync with its size ─────────────
        /// <summary>
        /// Applies a rounded Region to a control and re-applies it whenever the
        /// control is resized. This prevents the button/text from being clipped
        /// when the size changes AFTER styling (e.g. AutoScaleMode.Font or manual
        /// Size assignment), which was the root cause of "missing buttons/text".
        /// </summary>
        private static void AttachRoundedRegion(Control ctrl, int radius)
        {
            EventHandler update = (s, e) =>
            {
                if (ctrl.Width > 0 && ctrl.Height > 0)
                    ctrl.Region = RoundedRegion(ctrl.Width, ctrl.Height, radius);
            };
            update(ctrl, EventArgs.Empty);
            ctrl.Resize += update;
        }

        // ── Style a primary button ────────────────────────────────────────────
        public static void StylePrimaryButton(Button btn)
        {
            btn.BackColor = Accent;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontBtn;
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            AttachRoundedRegion(btn, 10);
            btn.MouseEnter += (s, e) => { btn.BackColor = AccentHover; };
            btn.MouseLeave += (s, e) => { btn.BackColor = Accent; };
        }

        // ── Style a secondary / ghost button ─────────────────────────────────
        public static void StyleSecondaryButton(Button btn)
        {
            btn.BackColor = BgCard;
            btn.ForeColor = AccentSoft;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Accent;
            btn.Font = FontBtn;
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            AttachRoundedRegion(btn, 10);
            btn.MouseEnter += (s, e) => { btn.BackColor = AccentHover; btn.ForeColor = Color.White; };
            btn.MouseLeave += (s, e) => { btn.BackColor = BgCard; btn.ForeColor = AccentSoft; };
        }

        // ── Style a danger button ─────────────────────────────────────────────
        public static void StyleDangerButton(Button btn)
        {
            btn.BackColor = Color.FromArgb(127, 29, 29);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Danger;
            btn.Font = FontBtn;
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            AttachRoundedRegion(btn, 10);
            btn.MouseEnter += (s, e) => { btn.BackColor = Danger; };
            btn.MouseLeave += (s, e) => { btn.BackColor = Color.FromArgb(127, 29, 29); };
        }

        // ── Confirm before quitting the application ───────────────────────────
        /// <summary>
        /// Shows a Yes/No confirmation. Returns true if the user confirmed exit.
        /// Centralises the "X" button behaviour so an accidental click can't quit.
        /// </summary>
        public static bool ConfirmExit(string message = "Are you sure you want to exit the application?")
        {
            return MessageBox.Show(message, "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }

        // ── Modernise the existing home/logo PictureBox (avoids duplicate logos) ─
        /// <summary>
        /// Paints the modern gradient badge onto an existing PictureBox (e.g. the
        /// Designer's pbHome) and makes it a clickable hand cursor. Use this instead
        /// of adding a second logo control.
        /// </summary>
        public static void StyleHomeIcon(PictureBox pb)
        {
            if (pb == null) return;
            int w = Math.Max(1, pb.Width);
            int h = Math.Max(1, pb.Height);
            pb.Image = CreateLogo(w, h);
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.Transparent;
            pb.Cursor = Cursors.Hand;
        }

        // ── Style a TextBox ───────────────────────────────────────────────────
        public static void StyleTextBox(TextBox txt, string placeholder = "")
        {
            txt.BackColor = InputBg;
            txt.ForeColor = TextPrimary;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = FontBody;
        }

        // ── Style a Label as page title ───────────────────────────────────────
        public static void StyleTitle(Label lbl)
        {
            lbl.Font = FontTitle;
            lbl.ForeColor = TextPrimary;
            lbl.BackColor = Color.Transparent;
        }

        // ── Style a Label as section header ──────────────────────────────────
        public static void StyleSubtitle(Label lbl)
        {
            lbl.Font = FontSubtitle;
            lbl.ForeColor = AccentSoft;
            lbl.BackColor = Color.Transparent;
        }

        // ── Style a muted helper label ────────────────────────────────────────
        public static void StyleMuted(Label lbl)
        {
            lbl.Font = FontMuted;
            lbl.ForeColor = TextMuted;
            lbl.BackColor = Color.Transparent;
        }

        // ── Style a DataGridView ──────────────────────────────────────────────
        public static void StyleDataGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = BgCard;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = InputBorder;
            dgv.DefaultCellStyle.BackColor = BgCard;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = FontBody;
            dgv.DefaultCellStyle.SelectionBackColor = Accent;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = BgPanel;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = AccentSoft;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 40, 70);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        // ── Draw the IQTest logo onto any PictureBox or Panel ─────────────────
        /// <summary>
        /// Creates a Bitmap logo: a dark rounded card with "IQ" in bold indigo
        /// and a small "TEST" tag, plus decorative brain-like arc accent.
        /// </summary>
        public static Bitmap CreateLogo(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.Clear(Color.Transparent);

                // Gradient rounded-square badge
                Rectangle rect = new Rectangle(2, 2, width - 4, height - 4);
                using (GraphicsPath path = RoundedRect(rect, (int)(width * 0.24f)))
                using (LinearGradientBrush bg = new LinearGradientBrush(rect, Accent, AccentViolet, LinearGradientMode.ForwardDiagonal))
                {
                    g.FillPath(bg, path);
                }

                // Subtle inner highlight ring
                using (GraphicsPath inner = RoundedRect(new Rectangle(8, 8, width - 16, height - 16), (int)(width * 0.20f)))
                using (Pen ring = new Pen(Color.FromArgb(60, 255, 255, 255), 1.5f))
                {
                    g.DrawPath(ring, inner);
                }

                // "IQ" text centered
                using (Font bigFont = new Font("Segoe UI", height * 0.30f, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    SizeF iqSize = g.MeasureString("IQ", bigFont);
                    g.DrawString("IQ", bigFont, brush,
                        (width - iqSize.Width) / 2f,
                        height * 0.16f);
                }

                // "TEST" tag
                using (Font smallFont = new Font("Segoe UI", height * 0.12f, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
                {
                    SizeF tSize = g.MeasureString("TEST", smallFont);
                    g.DrawString("TEST", smallFont, brush,
                        (width - tSize.Width) / 2f,
                        height * 0.62f);
                }
            }
            return bmp;
        }

        // ── Draw a compact inline logo (for headers) ──────────────────────────
        public static Bitmap CreateLogoInline(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.Clear(Color.Transparent);

                // Circle background
                using (SolidBrush bg = new SolidBrush(Accent))
                    g.FillEllipse(bg, 0, 0, height, height);

                // "IQ" text inside circle
                using (Font f = new Font("Segoe UI", height * 0.38f, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    SizeF sz = g.MeasureString("IQ", f);
                    g.DrawString("IQ", f, brush,
                        (height - sz.Width) / 2f,
                        (height - sz.Height) / 2f);
                }

                // "Test" text beside circle
                using (Font f = new Font("Segoe UI", height * 0.30f, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(TextPrimary))
                {
                    g.DrawString("Test", f, brush, height + 6, (height - f.GetHeight()) / 2f);
                }
            }
            return bmp;
        }

        // ── Helper: rounded rectangle path ───────────────────────────────────
        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ── Helper: rounded Region for buttons ───────────────────────────────
        public static Region RoundedRegion(int w, int h, int radius)
        {
            using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, w, h), radius))
                return new Region(path);
        }

        // ── Custom themed MessageBox ──────────────────────────────────────────
        /// <summary>
        /// Shows a styled dark-theme message dialog instead of the default Windows MessageBox.
        /// iconType: "info", "error", "success", "warning"
        /// </summary>
        public static void ShowMessage(string message, string title = "Notice", string iconType = "info")
        {
            Form dlg = new Form();
            dlg.Text = "";
            dlg.FormBorderStyle = FormBorderStyle.None;
            dlg.StartPosition = FormStartPosition.CenterScreen;
            dlg.BackColor = BgCard;
            dlg.TopMost = true;

            // Rounded border via Paint
            dlg.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(new System.Drawing.Rectangle(0, 0, dlg.Width - 1, dlg.Height - 1), 14))
                using (System.Drawing.Pen pen = new System.Drawing.Pen(Accent, 2))
                    e.Graphics.DrawPath(pen, path);
            };

            // Icon color
            System.Drawing.Color iconColor;
            string iconChar;
            if (iconType == "error")        { iconColor = Danger;  iconChar = "✕"; }
            else if (iconType == "success") { iconColor = Success; iconChar = "✓"; }
            else if (iconType == "warning") { iconColor = Gold;    iconChar = "!"; }
            else                           { iconColor = AccentSoft; iconChar = "i"; }

            // Icon circle
            var lblIcon = new Label
            {
                Text = iconChar,
                Size = new System.Drawing.Size(44, 44),
                Location = new System.Drawing.Point(188, 22),
                ForeColor = System.Drawing.Color.White,
                BackColor = iconColor,
                Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            lblIcon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(new System.Drawing.Rectangle(0, 0, 43, 43), 22))
                using (System.Drawing.SolidBrush br = new System.Drawing.SolidBrush(iconColor))
                    e.Graphics.FillPath(br, path);
                e.Graphics.DrawString(iconChar, lblIcon.Font,
                    System.Drawing.Brushes.White,
                    new System.Drawing.RectangleF(0, 0, 44, 44),
                    new System.Drawing.StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            };
            dlg.Controls.Add(lblIcon);

            // Title
            var lblTitle = new Label
            {
                Text = title,
                Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize = false,
                Size = new System.Drawing.Size(380, 24),
                Location = new System.Drawing.Point(20, 74),
                TextAlign = ContentAlignment.MiddleCenter
            };
            dlg.Controls.Add(lblTitle);

            // Message - calculate required size
            var lblMsg = new Label
            {
                Text = message,
                Font = FontBody,
                ForeColor = TextMuted,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize = true,
                MaximumSize = new System.Drawing.Size(380, 0),
                Location = new System.Drawing.Point(20, 102)
            };
            dlg.Controls.Add(lblMsg);
            
            // Calculate dialog size based on content
            int msgHeight = lblMsg.PreferredHeight;
            int dlgHeight = Math.Max(180, msgHeight + 140); // min 180px, add padding
            dlg.Size = new System.Drawing.Size(420, dlgHeight);

            // OK button - position dynamically
            var btn = new Button
            {
                Text = "OK",
                Size = new System.Drawing.Size(120, 36),
                Location = new System.Drawing.Point(150, dlgHeight - 52),
                DialogResult = DialogResult.OK
            };
            StylePrimaryButton(btn);
            dlg.Controls.Add(btn);
            dlg.AcceptButton = btn;

            dlg.ShowDialog();
            dlg.Dispose();
        }

        // ── Paint a gradient background on a form ─────────────────────────────
        public static void PaintGradientBackground(Form form, PaintEventArgs e)
        {
            if (form.ClientRectangle.Width <= 0 || form.ClientRectangle.Height <= 0) return;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                form.ClientRectangle,
                BgGradTop,
                BgGradBottom,
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, form.ClientRectangle);
            }
        }
    }
}
