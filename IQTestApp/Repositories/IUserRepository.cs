using IQTestApp.Models;

namespace IQTestApp.Repositories
{
    /// <summary>
    /// Abstraction for user data access. Enables Dependency Inversion (SOLID-D).
    /// </summary>
    public interface IUserRepository
    {
        void AddUser(User user);
        User GetUserByEmail(string email);
        bool EmailExists(string email);
        void UpdateName(int userId, string name);
        void UpdateEmail(int userId, string email);
        void UpdatePassword(int userId, string password);
    }
}
