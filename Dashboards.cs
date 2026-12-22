using System;
using System.Windows.Forms;

namespace Lab09
{
    public class DashboardForm : Form
    {
        public DashboardForm(string title, string message)
        {
            Ui.Setup(this, title, 420, 150);
            Ui.Add<Label>(this, message, 20, 30, 390);
            Ui.Add<Button>(this, "Logout", 160, 90, 100).Click += btnLogout_Click;
        }

        private void btnLogout_Click(object sender, EventArgs e) { Close(); }
    }

    public class AdminDashboard : Form
    {
        private TextBox txtSearch;
        private ComboBox cmbRole;
        private DataGridView grid;
        private UserRepository repository = new UserRepository();

        public AdminDashboard()
        {
            Ui.Setup(this, "Super Admin - " + Session.CurrentUser.Username, 640, 400);
            Ui.Add<Label>(this, "Search", 10, 15, 50);
            txtSearch = Ui.Add<TextBox>(this, "", 70, 10, 220);
            cmbRole = Ui.Add<ComboBox>(this, "", 310, 10, 150);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "All", "Admin", "Customer", "Owner" });
            cmbRole.SelectedIndex = 0;

            grid = Ui.Add<DataGridView>(this, "", 10, 50, 620);
            grid.Height = 290;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Ui.Add<Button>(this, "Approve", 10, 355, 100).Click += btnApprove_Click;
            Ui.Add<Button>(this, "Suspend", 120, 355, 100).Click += btnSuspend_Click;
            Ui.Add<Button>(this, "Logout", 530, 355, 100).Click += btnLogout_Click;

            txtSearch.TextChanged += FilterChanged;
            cmbRole.SelectedIndexChanged += FilterChanged;
            Load += FilterChanged;
        }

        private void FilterChanged(object sender, EventArgs e) { LoadUsers(); }

        private void LoadUsers()
        {
            grid.DataSource = repository.Search(txtSearch.Text.Trim(), cmbRole.SelectedItem.ToString());
        }

        private void btnApprove_Click(object sender, EventArgs e) { ChangeStatus("Active", "Approve"); }

        private void btnSuspend_Click(object sender, EventArgs e) { ChangeStatus("Suspended", "Suspend"); }

        private void btnLogout_Click(object sender, EventArgs e) { Close(); }

        private void ChangeStatus(string status, string action)
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("Select a user first.");
                return;
            }
            int id = (int)grid.CurrentRow.Cells["UserId"].Value;
            if (id == Session.CurrentUser.UserId)
            {
                MessageBox.Show("You cannot change your own account.");
                return;
            }
            string name = grid.CurrentRow.Cells["Username"].Value.ToString();
            DialogResult answer = MessageBox.Show(action + " " + name + "?", "Confirm", MessageBoxButtons.YesNo);
            if (answer == DialogResult.Yes)
            {
                repository.SetStatus(id, status);
                LoadUsers();
            }
        }
    }
}
