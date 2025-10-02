using System;

namespace ZenFit.src.console
{
    internal class OutputPrinter
    {
        public static void setupSuccess()
        {
            Console.WriteLine("\nAccount setup complete! Let's get started on your fitness journey!\n");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        public static void registrationSuccess()
        {
            Console.WriteLine("\nRegistration successful! You can now proceed to setup account.\n");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
