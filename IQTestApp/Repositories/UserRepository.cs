using System;
using System.Data.SqlClient;
using IQTestApp.Data;
using IQTestApp.Models;

namespace IQTestApp.Repositories
{
    /// <summary>
    /// Concrete SQL Server implementation of <see cref="IUserRepository"/>.
    /// Encapsulates all user data access logic (SRP, OCP).
    /// </summary>
    public class UserRepository : IUserRepository
    {
        public void AddUser(User user)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "INSERT INTO Users (Name, Email, Password, Age) VALUES (@Name, @Email, @Password, @Age)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name",     user.Name);
                    cmd.Parameters.AddWithValue("@Email",    user.Email);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@Age",      user.Age);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public User GetUserByEmail(string email)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "SELECT Id, Name, Email, Password, Age FROM Users WHERE Email = @Email";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return new User(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                            );
                        return null;
                    }
                }
            }
        }

        public bool EmailExists(string email)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public void UpdateName(int userId, string name)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "UPDATE Users SET Name = @Name WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Id",   userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateEmail(int userId, string email)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "UPDATE Users SET Email = @Email WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Id",    userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdatePassword(int userId, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "UPDATE Users SET Password = @Password WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Id",       userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
