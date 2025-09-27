using System;

namespace ZenFit.src.modules
{
    internal class User
    {
        public static string ID { get; set; }
        public string Name { get; set; }
        private string Passcode { get; set; }

        public User(string name, string passcode) {
            Name = name;
            Passcode = passcode;
        }

        public static string getUser(string name, string passcode)
        {
            return "Get User";
        }

        public string getAllUsers()
        {
            return "Get All Users";
        }

        public static string updateUser()
        {
            return "Update User";
        }

        public static string deleteUser()
        {
            return "Delete User";
        }

    }
}
