using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Lab09
{
    public class LoginForm : Form
    {
        private TextBox txtUser, txtPass;
        private Button btnLogin;
        private int failedAttempts = 0;
        private UserRepository repository = new UserRepository();

        public LoginForm()
        {
            Ui.Setup(this, "Login - 24-58515-2", 340, 220);
            Ui.Add<Label>(this, "Username", 20, 20, 80);
            txtUser = Ui.Add<TextBox>(this, "", 110, 20, 200);
            Ui.Add<Label>(this, "Password", 20, 60, 80);
            txtPass = Ui.Add<TextBox>(this, "", 110, 60, 200);
            txtPass.UseSystemPasswordChar = true;
            btnLogin = Ui.Add<Button>(this, "Login", 110, 100, 95);
            btnLogin.Click += btnLogin_Click;
            Ui.Add<Button>(this, "Register", 215, 100, 95).Click += btnRegister_Click;
            Ui.Add<Button>(this, "Injection Demo (unsafe)", 110, 150, 200).Click += btnDemo_Click;
            AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            User user;
            try
            {
                user = repository.FindByUsername(txtUser.Text.Trim());
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return;
            }

            if (user == null || !PasswordHelper.Verify(txtPass.Text, user.PasswordHash))
            {
                failedAttempts++;
                if (failedAttempts >= 3)
                {
                    btnLogin.Enabled = false;
                    MessageBox.Show("3 failed attempts. Login is disabled.");
                }
                else
                {
                    MessageBox.Show("Wrong username or password. Attempts left: " + (3 - failedAttempts));
                }
                return;
            }

            if (user.Status == "Pending")
            {
                MessageBox.Show("Your account is waiting for admin approval.");
                return;
            }
            if (user.Status == "Suspended")
            {
                MessageBox.Show("Your account is suspended. Contact the admin.");
                return;
            }

            failedAttempts = 0;
            Session.CurrentUser = user;
            Hide();
            using (Form dashboard = user.CreateDashboard())
            {
                dashboard.ShowDialog();
            }
            Session.CurrentUser = null;
            txtUser.Clear();
            txtPass.Clear();
            Show();
            txtUser.Focus();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterForm form = new RegisterForm()) form.ShowDialog();
        }

        private void btnDemo_Click(object sender, EventArgs e)
        {
            using (UnsafeLoginForm form = new UnsafeLoginForm()) form.ShowDialog();
        }
    }
}
