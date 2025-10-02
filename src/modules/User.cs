using System;
using System.Net.NetworkInformation;
using ZenFit.src.utils;

namespace ZenFit.src.modules
{
    internal class User
    {
        public static string ID { get; set; }
        public static string Name { get; set; }
        public static string Passcode { get; set; }

        public User(string name, string password)
        {
            ID = Generate.ID();
            Name = name;
            Passcode = Authentication.getHash(password);
        }
        public static void getUser()
        {
            Console.WriteLine("User Details:");
            Console.WriteLine($"User: {Name}\nPasscode: {Passcode} \nID: {ID}");
        }

        public static string getAllUsers()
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
