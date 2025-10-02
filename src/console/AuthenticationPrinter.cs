using System;
using ZenFit.src.modules;


namespace ZenFit.src.console
{
    internal class AuthenticationPrinter
    {
        public static void registration()
        {
            string name, passcode, confirmPasscode;
            do
            {
                Console.Write("Name: ");
                name = Console.ReadLine();

                Console.Write("Passcode: ");
                passcode = Console.ReadLine();

                Console.Write("Confirm Passcode: ");
                confirmPasscode = Console.ReadLine();

            }while(passcode != confirmPasscode || name.Length == 0);
                
            User user = new User(name, passcode);
        }

        public static void login()
        {
            string name, passcode;
            do
            {
                Console.Write("Name: ");
                name = Console.ReadLine();

                Console.Write("Passcode: ");
                passcode = Console.ReadLine();

            }while(name.Length == 0);

            User.Name = name;
            User.Passcode = passcode;
        }
    }
}
