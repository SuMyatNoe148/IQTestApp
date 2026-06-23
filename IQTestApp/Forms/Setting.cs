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
    public partial class Setting : ThemedForm
    {
        private UserService service;

        public Setting()
        {
            InitializeComponent();
            service = new UserService();
        }

        protected override void ApplyTheme()
        {

            UITheme.StyleHomeIcon(pbHome);

            foreach (Control c in this.Controls)
            {
                if (c is TextBox) UITheme.StyleTextBox((TextBox)c);
                if (c is Label) { Label lbl = (Label)c; lbl.BackColor = System.Drawing.Color.Transparent; lbl.ForeColor = UITheme.TextMuted; }
                if (c is Button) UITheme.StylePrimaryButton((Button)c);
                if (c is CheckBox) { CheckBox cb = (CheckBox)c; cb.ForeColor = UITheme.TextMuted; cb.BackColor = System.Drawing.Color.Transparent; cb.FlatStyle = FlatStyle.Flat; }
            }
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if(cbShowPassword.Checked)
            {
                txtCurrentPassword.PasswordChar = '\0';
                txtNewPassword.PasswordChar = '\0';
                txtConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                txtCurrentPassword.PasswordChar = '*';
                txtNewPassword.PasswordChar = '*';
                txtConfirmPassword.PasswordChar = '*';
            }
        }

        private void btnNameUpdate_Click(object sender, EventArgs e)
        {
            string newName = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(newName) || newName.Length < 2)
            {
                UITheme.ShowMessage("Name must be at least 2 characters.", "Validation Error", "warning");
                return;
            }
            if (newName == UserSession.CurrentUser.Name)
            {
                UITheme.ShowMessage("Name cannot be the same as before.", "No Change", "warning");
                return;
            }
            service.UpdateName(newName);
            UITheme.ShowMessage("Name is updated successfully.", "Success", "success");
        }

        private void Setting_Load(object sender, EventArgs e)
        {
            txtName.Text = UserSession.CurrentUser.Name;
            txtEmail.Text = UserSession.CurrentUser.Email;
        }

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (UITheme.ConfirmExit()) Application.Exit();
        }

        private void btnEmailUpdate_Click(object sender, EventArgs e)
        {
            string newEmail = txtEmail.Text.Trim();
            if (newEmail == UserSession.CurrentUser.Email)
            {
                UITheme.ShowMessage("Email cannot be the same as before.", "No Change", "warning");
                return;
            }
            if (service.IsEmailTaken(newEmail))
            {
                UITheme.ShowMessage("This email is already in use by another account.", "Email Taken", "error");
                return;
            }
            service.UpdateEmail(newEmail);
            UITheme.ShowMessage("Email is updated successfully.", "Success", "success");
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!service.VerifyCurrentPassword(txtCurrentPassword.Text))
            {
                UITheme.ShowMessage("The current password you entered is incorrect. Please try again.", "Incorrect Password", "error");
                return;
            }
            string passwordError = Utils.PasswordValidator.Validate(txtNewPassword.Text);
            if (passwordError != null)
            {
                UITheme.ShowMessage(passwordError, "Password Requirements", "warning");
                return;
            }
            if(txtNewPassword.Text != txtConfirmPassword.Text)
            {
                UITheme.ShowMessage("The new password and confirmation password do not match. Please check and try again.", "Password Mismatch", "error");
                return;
            }
            if(service.VerifyCurrentPassword(txtNewPassword.Text))
            {
                UITheme.ShowMessage("New Password cannot be the same as old password.", "No Change", "warning");
                return;
            }
            service.UpdatePassword(txtNewPassword.Text);
            UITheme.ShowMessage("Password has been changed successfully.", "Success", "success");
            var loginForm = new Login();
            loginForm.Show();
            this.Close();
        }
    }
}
