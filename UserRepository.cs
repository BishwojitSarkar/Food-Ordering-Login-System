using System.Data;
using System.Data.SqlClient;

namespace Lab09
{
    public class UserRepository
    {
        // Change the Server name if your SQL Server is different
        public const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=Lab09_24-58515-2;Integrated Security=True";

        public User FindByUsername(string username)
        {
            string sql = "SELECT UserId, Username, PasswordHash, Role, Status FROM Users WHERE Username=@u";
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    User user = CreateUser(reader["Role"].ToString());
                    user.UserId = (int)reader["UserId"];
                    user.Username = reader["Username"].ToString();
                    user.PasswordHash = reader["PasswordHash"].ToString();
                    user.Status = reader["Status"].ToString();
                    return user;
                }
            }
        }

        // Only creates the object. The dashboard is chosen later by polymorphism.
        private User CreateUser(string role)
        {
            switch (role)
            {
                case "Admin": return new Admin();
                case "Owner": return new Owner();
                default: return new Customer();
            }
        }

        // column is only ever "Username" or "Email" from our own code
        public bool Exists(string column, string value)
        {
            string sql = column == "Email"
                ? "SELECT COUNT(*) FROM Users WHERE Email=@v"
                : "SELECT COUNT(*) FROM Users WHERE Username=@v";
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@v", value);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void Register(string username, string email, string password, string role)
        {
            string sql = "INSERT INTO Users (Username, Email, PasswordHash, Role, Status) VALUES (@u,@e,@p,@r,@s)";
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", PasswordHelper.Hash(password));
                cmd.Parameters.AddWithValue("@r", role);
                cmd.Parameters.AddWithValue("@s", role == "Owner" ? "Pending" : "Active");
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Search(string text, string role)
        {
            string sql = "SELECT UserId, Username, Email, Role, Status FROM Users " +
                         "WHERE (Username LIKE @t OR Email LIKE @t) AND (@r='All' OR Role=@r)";
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, con))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@t", "%" + text + "%");
                adapter.SelectCommand.Parameters.AddWithValue("@r", role);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void SetStatus(int userId, string status)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Status=@s WHERE UserId=@id", con))
            {
                cmd.Parameters.AddWithValue("@s", status);
                cmd.Parameters.AddWithValue("@id", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
