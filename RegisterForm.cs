using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab09
{
    public class RegisterForm : Form
    {
        private TextBox txtUser, txtEmail, txtPass, txtConfirm;
        private ComboBox cmbRole;
        private ErrorProvider errors = new ErrorProvider();
        private UserRepository repository = new UserRepository();

        public RegisterForm()
        {
            Ui.Setup(this, "Register", 370, 270);
            txtUser = AddBox("Username", 20);
            txtEmail = AddBox("Email", 60);
            txtPass = AddBox("Password", 100);
            txtConfirm = AddBox("Confirm", 140);
            txtPass.UseSystemPasswordChar = true;
            txtConfirm.UseSystemPasswordChar = true;
            Ui.Add<Label>(this, "Role", 20, 180, 80);
            cmbRole = Ui.Add<ComboBox>(this, "", 110, 180, 220);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.Add("Customer");
            cmbRole.Items.Add("Owner");
            cmbRole.SelectedIndex = 0;
            Ui.Add<Button>(this, "Create Account", 110, 220, 220).Click += btnCreate_Click;
        }

        private TextBox AddBox(string label, int y)
        {
            Ui.Add<Label>(this, label, 20, y, 80);
            return Ui.Add<TextBox>(this, "", 110, y, 220);
        }

        // Shows or clears the error icon and returns true if the field is OK
        private bool Check(Control control, bool ok, string message)
        {
            errors.SetError(control, ok ? "" : message);
            return ok;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string email = txtEmail.Text.Trim();

            try
            {
                bool valid = Check(txtUser, username.Length >= 3 && username.Length <= 30, "Use 3 to 30 characters");
                valid &= Check(txtEmail, email.Length <= 100 && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"), "Enter a valid email");
                valid &= Check(txtPass, txtPass.Text.Length >= 6, "At least 6 characters");
                valid &= Check(txtConfirm, txtConfirm.Text == txtPass.Text, "Passwords do not match");
                if (!valid) return;

                valid = Check(txtUser, !repository.Exists("Username", username), "Username already taken");
                valid &= Check(txtEmail, !repository.Exists("Email", email), "Email already registered");
                if (!valid) return;

                string role = cmbRole.SelectedItem.ToString();
                repository.Register(username, email, txtPass.Text, role);
                MessageBox.Show(role == "Owner" ? "Registered. Wait for admin approval." : "Registered. You can log in now.");
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}
