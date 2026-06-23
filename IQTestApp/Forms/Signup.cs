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
    public partial class Signup : ThemedForm
    {
        private readonly UserService _userService = new UserService();

        public Signup()
        {
            InitializeComponent();
        }

        protected override void ApplyTheme()
        {
            // Right panel: logo centered
            panel1.BackColor = UITheme.BgPanel;
            pictureBox1.Visible = false;
            int logoSize = 150;
            var logoPb = new PictureBox
            {
                Size = new System.Drawing.Size(logoSize, logoSize),
                Location = new System.Drawing.Point((panel1.Width - logoSize) / 2, (panel1.Height - logoSize) / 2 - 40),
                BackColor = System.Drawing.Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = UITheme.CreateLogo(logoSize, logoSize)
            };
            panel1.Controls.Add(logoPb);
            logoPb.BringToFront();

            var lblAppName = new Label
            {
                Text = "IQ Test",
                Font = UITheme.FontSubtitle,
                ForeColor = UITheme.AccentSoft,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize = true
            };
            panel1.Controls.Add(lblAppName);
            lblAppName.Location = new System.Drawing.Point((panel1.Width - lblAppName.Width) / 2, logoPb.Bottom + 14);
            lblAppName.BringToFront();

            // Title label: clamp width to left panel area (not overflow into right panel)
            label1.Font = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
            label1.ForeColor = UITheme.TextPrimary;
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.AutoSize = false;
            label1.Size = new System.Drawing.Size(panel1.Left - 20, 40);
            label1.Location = new System.Drawing.Point(20, label1.Location.Y);
            label1.TextAlign = ContentAlignment.MiddleLeft;

            foreach (Control c in this.Controls)
            {
                if (c is Label && c != label1 && c != lblLogin)
                    UITheme.StyleMuted((Label)c);
                if (c is TextBox)
                    UITheme.StyleTextBox((TextBox)c);
            }

            UITheme.StylePrimaryButton(btnSignup);
            lblLogin.ForeColor = UITheme.Accent;
            lblLogin.Font = UITheme.FontBody;
            cbShowPassword.ForeColor = UITheme.TextMuted;
            cbShowPassword.BackColor = System.Drawing.Color.Transparent;
            cbShowPassword.FlatStyle = FlatStyle.Flat;
            btnQuitApp.ForeColor = UITheme.TextMuted;
            btnQuitApp.BackColor = System.Drawing.Color.Transparent;
        }

        private void lblLogin_Click(object sender, EventArgs e)
        {
            Login lForm = new Login();
            lForm.Show();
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
                txtConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
                txtConfirmPassword.PasswordChar = '*';
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string ageText = txtAge.Text.Trim();

            
            if (ValidateSignupForm(name, email, password, ageText))
            {
            int age;
            int.TryParse(ageText, out age);
                if (_userService.Signup(name, email, password, age))
                {
                    UITheme.ShowMessage("Your account has been created successfully!", "Signup Successful", "success");
                    this.Hide();
                    Login lForm = new Login();
                    lForm.Show();
                }
                else
                {
                    UITheme.ShowMessage("This email is already registered. Please use a different email.", "Email Taken", "error");
                }
            }
        }

        private bool ValidateSignupForm(string name, string email, string password, string ageText)
        {
            
            if (string.IsNullOrWhiteSpace(name))
            {
                UITheme.ShowMessage("Name is required.", "Validation Error", "warning");
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                UITheme.ShowMessage("Email is required.", "Validation Error", "warning");
                return false;
            }

            if (!IsValidEmail(email))
            {
                UITheme.ShowMessage("Invalid email format. Please check and try again.", "Invalid Email", "error");
                return false;
            }

            string passwordError = PasswordValidator.Validate(password);
            if (passwordError != null)
            {
                UITheme.ShowMessage(passwordError, "Password Requirements", "warning");
                return false;
            }

            if (password != txtConfirmPassword.Text)
            {
                UITheme.ShowMessage("Passwords do not match. Please re-enter.", "Password Mismatch", "error");
                return false;
            }

            if (string.IsNullOrWhiteSpace(ageText))
            {
                UITheme.ShowMessage("Age is required.", "Validation Error", "warning");
                return false;
            }

            int age;
            if (!int.TryParse(ageText, out age))
            {
                UITheme.ShowMessage("Age must be a number.", "Validation Error", "warning");
                return false;
            }

            if (age < 13 || age > 19)
            {
                UITheme.ShowMessage("Age must be between 13 and 19. This app is for teenagers.", "Age Restriction", "info");
                return false;
            }

            return true;
        }

        /*private bool IsValidEmail(string email)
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
        }*/

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);

                // Check if the email contains '@' and '.' after '@'
                int atIndex = email.IndexOf('@');
                if (atIndex < 1 || atIndex == email.Length - 1)
                    return false;

                string domainPart = email.Substring(atIndex + 1);
                if (!domainPart.Contains('.'))
                    return false;

                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
