using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQTestApp.Models
{
    /// <summary>
    /// Represents a registered application user. Maps directly to the Users DB table.
    /// </summary>
    public class User
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int Age { get; set; }

        /// <summary>Used when creating a new user before DB assigns an ID.</summary>
        public User(string name, string email, string password, int age = 0)
        {
            Name     = name;
            Email    = email;
            Password = password;
            Age      = age;
        }

        /// <summary>Used when loading a user from the database.</summary>
        public User(int id, string name, string email, string password, int age = 0)
        {
            ID       = id;
            Name     = name;
            Email    = email;
            Password = password;
            Age      = age;
        }
    }
}
