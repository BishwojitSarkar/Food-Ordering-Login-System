using System.Windows.Forms;

namespace Lab09
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Status { get; set; }

        public abstract Form CreateDashboard();
    }

    public class Admin : User
    {
        public override Form CreateDashboard() { return new AdminDashboard(); }
    }

    public class Customer : User
    {
        public override Form CreateDashboard()
        {
            return new DashboardForm("Customer Dashboard", "Welcome " + Username + "! You can order food here.");
        }
    }

    public class Owner : User
    {
        public override Form CreateDashboard()
        {
            return new DashboardForm("Restaurant Owner Dashboard", "Welcome " + Username + "! You can manage your restaurant here.");
        }
    }

    public static class Session
    {
        public static User CurrentUser { get; set; }
    }
}
