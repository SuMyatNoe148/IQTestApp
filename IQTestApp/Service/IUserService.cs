using IQTestApp.Models;

namespace IQTestApp.Service
{
    /// <summary>
    /// Abstraction for user business logic. Enables Dependency Inversion (SOLID-D).
    /// </summary>
    public interface IUserService
    {
        bool Signup(string name, string email, string password, int age);
        User Login(string email, string password);
        bool IsEmailTaken(string email);
        bool VerifyCurrentPassword(string password);
        void UpdateName(string name);
        void UpdateEmail(string email);
        void UpdatePassword(string password);
    }
}
