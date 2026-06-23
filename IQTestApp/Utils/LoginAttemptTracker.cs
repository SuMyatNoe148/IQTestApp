using System;
using System.Collections.Generic;

namespace IQTestApp.Utils
{
    /// <summary>
    /// Tracks failed login attempts per email and enforces account lockout.
    /// Accounts are locked for <see cref="LockoutDurationMinutes"/> minutes after
    /// <see cref="MaxFailedAttempts"/> consecutive failures.
    /// </summary>
    public static class LoginAttemptTracker
    {
        public const int MaxFailedAttempts = 5;
        public const int LockoutDurationMinutes = 15;

        private static readonly Dictionary<string, int> _failedAttempts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, DateTime> _lockoutUntil = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Returns true if the given email is currently locked out.
        /// </summary>
        public static bool IsLockedOut(string email)
        {
            DateTime until;
            if (_lockoutUntil.TryGetValue(email, out until))
            {
                if (DateTime.Now < until) return true;
                // Lockout expired — clear it
                _lockoutUntil.Remove(email);
                _failedAttempts.Remove(email);
            }
            return false;
        }

        /// <summary>
        /// Returns how many minutes remain in the lockout period.
        /// </summary>
        public static int GetRemainingLockoutMinutes(string email)
        {
            DateTime until;
            if (_lockoutUntil.TryGetValue(email, out until))
                return (int)Math.Ceiling((until - DateTime.Now).TotalMinutes);
            return 0;
        }

        /// <summary>
        /// Records a failed login attempt. Triggers lockout if threshold is reached.
        /// </summary>
        public static void RecordFailure(string email)
        {
            if (!_failedAttempts.ContainsKey(email))
                _failedAttempts[email] = 0;

            _failedAttempts[email]++;

            if (_failedAttempts[email] >= MaxFailedAttempts)
            {
                _lockoutUntil[email] = DateTime.Now.AddMinutes(LockoutDurationMinutes);
                _failedAttempts[email] = 0;
            }
        }

        /// <summary>
        /// Returns remaining attempts before lockout.
        /// </summary>
        public static int GetRemainingAttempts(string email)
        {
            int attempts;
            if (_failedAttempts.TryGetValue(email, out attempts))
                return MaxFailedAttempts - attempts;
            return MaxFailedAttempts;
        }

        /// <summary>
        /// Clears failed attempts after a successful login.
        /// </summary>
        public static void RecordSuccess(string email)
        {
            _failedAttempts.Remove(email);
            _lockoutUntil.Remove(email);
        }
    }
}
