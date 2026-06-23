using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IQTestApp.Service;
using IQTestApp.Utils;

namespace IQTestApp.Forms
{
    public partial class Login : ThemedForm
    {
        private readonly UserService _userService = new UserService();

        public Login()
        {
            InitializeComponent();
        }

        protected override void ApplyTheme()
        {
            // Hide original designer image, replace with themed logo
            panel1.BackColor = UITheme.BgPanel;
            pictureBox1.Visible = false;
            var logoPb = new PictureBox
            {
                Size = new System.Drawing.Size(140, 140),
                Location = new System.Drawing.Point((panel1.Width - 140) / 2, 80),
                BackColor = System.Drawing.Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = UITheme.CreateLogo(140, 140)
            };
            panel1.Controls.Add(logoPb);
            logoPb.BringToFront();

            // App name under logo
            var lblAppName = new Label
            {
                Text = "IQ Test App",
                Font = UITheme.FontSubtitle,
                ForeColor = UITheme.TextPrimary,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize = true
            };
            lblAppName.Location = new System.Drawing.Point((panel1.Width - 120) / 2, 230);
            panel1.Controls.Add(lblAppName);
            lblAppName.BringToFront();

            var lblTagline = new Label
            {
                Text = "Test your intelligence.",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize = true
            };
            lblTagline.Location = new System.Drawing.Point((panel1.Width - 145) / 2, 260);
            panel1.Controls.Add(lblTagline);
            lblTagline.BringToFront();

            // Style form controls
            label1.Font = UITheme.FontTitle;
            label1.ForeColor = UITheme.TextPrimary;
            label1.BackColor = System.Drawing.Color.Transparent;

            UITheme.StyleMuted(label3);
            UITheme.StyleMuted(label4);
            UITheme.StyleMuted(label5);
            UITheme.StyleTextBox(txtEmail);
            UITheme.StyleTextBox(txtPassword);
            UITheme.StylePrimaryButton(btnLogin);

            lblRegister.ForeColor = UITheme.Accent;
            lblRegister.Font = UITheme.FontBody;
            cbShowPassword.ForeColor = UITheme.TextMuted;
            cbShowPassword.BackColor = System.Drawing.Color.Transparent;
            cbShowPassword.FlatStyle = FlatStyle.Flat;

            btnQuitApp.ForeColor = UITheme.TextMuted;
            btnQuitApp.BackColor = System.Drawing.Color.Transparent;
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            Signup sForm = new Signup();
            sForm.Show();
            this.Hide();
        }

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (UITheme.ConfirmExit()) Application.Exit();
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (!ValidateLoginForm(email, password)) return;

            if (LoginAttemptTracker.IsLockedOut(email))
            {
                int mins = LoginAttemptTracker.GetRemainingLockoutMinutes(email);
                UITheme.ShowMessage(string.Format("Account is temporarily locked. Please try again in {0} minute(s).", mins), "Account Locked", "error");
                return;
            }

            var user = _userService.Login(email, password);
            if (user != null)
            {
                LoginAttemptTracker.RecordSuccess(email);
                UserSession.CurrentUser = user;
                this.Hide();
                new Home().Show();
            }
            else
            {
                LoginAttemptTracker.RecordFailure(email);
                if (LoginAttemptTracker.IsLockedOut(email))
                    UITheme.ShowMessage(string.Format("Too many failed attempts. Account locked for {0} minutes.", LoginAttemptTracker.LockoutDurationMinutes), "Account Locked", "error");
                else
                {
                    int remaining = LoginAttemptTracker.GetRemainingAttempts(email);
                    UITheme.ShowMessage(string.Format("Invalid email or password. {0} attempt(s) remaining before lockout.", remaining), "Login Failed", "warning");
                }
            }
        }

        private bool ValidateLoginForm(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                UITheme.ShowMessage("Email is required.", "Validation Error", "warning");
                return false;
            }

            if (!IsValidEmail(email))
            {
                UITheme.ShowMessage("Invalid email format.", "Validation Error", "warning");
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                UITheme.ShowMessage("Password is required.", "Validation Error", "warning");
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
