using System.Text.RegularExpressions;

namespace IQTestApp.Utils
{
    /// <summary>
    /// Validates password strength according to business rules.
    /// </summary>
    public static class PasswordValidator
    {
        /// <summary>
        /// Validates that a password meets all strength requirements.
        /// Returns null if valid, or an error message string if invalid.
        /// </summary>
        public static string Validate(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Password is required.";

            if (password.Length < 8)
                return "Password must be at least 8 characters long.";

            if (!Regex.IsMatch(password, @"[A-Z]"))
                return "Password must contain at least one uppercase letter.";

            if (!Regex.IsMatch(password, @"[a-z]"))
                return "Password must contain at least one lowercase letter.";

            if (!Regex.IsMatch(password, @"[0-9]"))
                return "Password must contain at least one number.";

            if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
                return "Password must contain at least one special character (e.g. !@#$%).";

            return null;
        }
    }
}
