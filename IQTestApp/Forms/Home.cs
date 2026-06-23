using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IQTestApp.Forms;
using IQTestApp.Utils;

namespace IQTestApp
{
    public partial class Home : ThemedForm
    {
        public Home()
        {
            InitializeComponent();
        }

        protected override void ApplyTheme()
        {

            // ── Left panel: logo + greeting ───────────────────────────────────
            // Use the panel's real width so layout is correct under DPI scaling.
            int panelW = panel1.Width;
            panel1.BackColor = UITheme.BgPanel;
            pictureBox1.Visible = false;

            const int logoSize = 160;
            var logoPb = new PictureBox
            {
                Size     = new System.Drawing.Size(logoSize, logoSize),
                Location = new System.Drawing.Point((panelW - logoSize) / 2, 120),
                BackColor = System.Drawing.Color.Transparent,
                SizeMode  = PictureBoxSizeMode.Zoom,
                Image     = UITheme.CreateLogo(logoSize, logoSize)
            };
            panel1.Controls.Add(logoPb);
            logoPb.BringToFront();

            var lblWelcome = new Label
            {
                Text      = string.Format("Hello, {0}!", UserSession.CurrentUser != null ? UserSession.CurrentUser.Name : "Player"),
                Font      = UITheme.FontSubtitle,
                ForeColor = UITheme.TextPrimary,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize  = true
            };
            panel1.Controls.Add(lblWelcome);
            lblWelcome.Location = new System.Drawing.Point((panelW - lblWelcome.Width) / 2, logoPb.Bottom + 24);
            lblWelcome.BringToFront();

            var lblSub = new Label
            {
                Text      = "Ready to test your IQ?",
                Font      = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize  = true
            };
            panel1.Controls.Add(lblSub);
            lblSub.Location = new System.Drawing.Point((panelW - lblSub.Width) / 2, lblWelcome.Bottom + 6);
            lblSub.BringToFront();

            // ── Right panel: nav buttons (centered in the area right of panel1) ─
            int formW      = this.ClientSize.Width;
            const int btnW = 220;
            const int btnH = 52;
            int rightStart = panel1.Right;
            int rightWidth = formW - rightStart;
            int btnX       = rightStart + (rightWidth - btnW) / 2;
            const int startY = 140;
            const int gap    = 18;

            var buttons = new[]
            {
                new { Button = BtnStart,    Text = "Start Test",  Style = "primary" },
                new { Button = BtnScore,    Text = "History",     Style = "secondary" },
                new { Button = BtnSettings, Text = "Settings",    Style = "secondary" },
                new { Button = BtnAbout,    Text = "About",       Style = "secondary" },
                new { Button = BtnQuitGame, Text = "Quit",        Style = "danger" }
            };

            for (int i = 0; i < buttons.Length; i++)
            {
                var btn = buttons[i].Button;
                var label = buttons[i].Text;
                var style = buttons[i].Style;
                // Set size BEFORE applying style so Region is built with correct dimensions
                btn.Size     = new System.Drawing.Size(btnW, btnH);
                btn.Location = new System.Drawing.Point(btnX, startY + i * (btnH + gap));
                btn.Text     = label;
                btn.TextAlign = ContentAlignment.MiddleCenter;
                btn.Padding   = new Padding(0);

                if (style == "primary")   UITheme.StylePrimaryButton(btn);
                else if (style == "danger") UITheme.StyleDangerButton(btn);
                else                      UITheme.StyleSecondaryButton(btn);
            }

            btnQuitApp.ForeColor = UITheme.TextMuted;
            btnQuitApp.BackColor = System.Drawing.Color.Transparent;
        }

        private void BtnQuitGame_Click(object sender, EventArgs e)
        {
            if (UITheme.ConfirmExit()) Application.Exit();
        }

        private void BtnQuitApp_Click(object sender, EventArgs e)
        {
            if (UITheme.ConfirmExit()) Application.Exit();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            StartTest startTest = new StartTest();
            startTest.Show();
            this.Hide();
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
            this.Hide();
        }

        private void BtnScore_Click(object sender, EventArgs e)
        {
            History history = new History();
            history.Show();
            this.Hide();
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            Setting setting = new Setting();
            setting.Show();
            this.Hide();
        }
    }
}
