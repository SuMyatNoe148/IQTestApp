using System;
using IQTestApp.Models;
using IQTestApp.Repositories;
using IQTestApp.Utils;

namespace IQTestApp.Service
{
    /// <summary>
    /// Implements user business logic. Depends on <see cref="IUserRepository"/> abstraction (DIP).
    /// Each method has a single responsibility (SRP).
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        /// <summary>Constructor injection — decouples service from concrete repository (DIP).</summary>
        public UserService(IUserRepository userRepo = null)
        {
            _userRepo = userRepo ?? new UserRepository();
        }

        /// <summary>Registers a new user with a hashed password. Returns false if email is taken.</summary>
        public bool Signup(string name, string email, string password, int age)
        {
            if (_userRepo.EmailExists(email)) return false;
            string hashedPassword = PasswordHasher.Hash(password);
            _userRepo.AddUser(new User(name, email, hashedPassword, age));
            return true;
        }

        /// <summary>Authenticates by email + password hash. Returns null on failure.</summary>
        public User Login(string email, string password)
        {
            var user = _userRepo.GetUserByEmail(email);
            if (user == null) return null;
            if (!PasswordHasher.Verify(password, user.Password)) return null;
            return user;
        }

        /// <summary>Returns true if any account already uses the given email.</summary>
        public bool IsEmailTaken(string email) { return _userRepo.EmailExists(email); }

        /// <summary>Verifies a plain-text password against the current session user's stored hash.</summary>
        public bool VerifyCurrentPassword(string password)
        {
            return PasswordHasher.Verify(password, UserSession.CurrentUser.Password);
        }

        /// <summary>Updates display name in DB and refreshes the session.</summary>
        public void UpdateName(string name)
        {
            _userRepo.UpdateName(UserSession.CurrentUser.ID, name);
            UserSession.CurrentUser.Name = name;
        }

        /// <summary>Updates email in DB and refreshes the session.</summary>
        public void UpdateEmail(string email)
        {
            _userRepo.UpdateEmail(UserSession.CurrentUser.ID, email);
            UserSession.CurrentUser.Email = email;
        }

        /// <summary>Hashes and updates password in DB and refreshes the session.</summary>
        public void UpdatePassword(string password)
        {
            string hashed = PasswordHasher.Hash(password);
            _userRepo.UpdatePassword(UserSession.CurrentUser.ID, hashed);
            UserSession.CurrentUser.Password = hashed;
        }
    }
}
