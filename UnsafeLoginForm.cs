using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Lab09
{
    // FOR CLASS DEMONSTRATION ONLY. This is intentionally vulnerable.
    public class UnsafeLoginForm : Form
    {
        private TextBox txtUser, txtPass;

        public UnsafeLoginForm()
        {
            Ui.Setup(this, "UNSAFE Login (demo only)", 340, 150);
            Ui.Add<Label>(this, "Username", 20, 20, 80);
            txtUser = Ui.Add<TextBox>(this, "", 110, 20, 200);
            Ui.Add<Label>(this, "Password", 20, 60, 80);
            txtPass = Ui.Add<TextBox>(this, "", 110, 60, 200);
            Ui.Add<Button>(this, "Unsafe Login", 110, 100, 200).Click += btnLogin_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // BAD: user input is joined into the SQL text
            string sql = "SELECT Username FROM Users WHERE Username='" + txtUser.Text +
                         "' AND PasswordHash='" + txtPass.Text + "'";
            try
            {
                using (SqlConnection con = new SqlConnection(UserRepository.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    object name = cmd.ExecuteScalar();
                    string result = name == null ? "Login failed." : "HACKED! Logged in as " + name;
                    MessageBox.Show(result + "\n\nSQL that ran:\n" + sql);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL error: " + ex.Message);
            }
        }
    }
}
