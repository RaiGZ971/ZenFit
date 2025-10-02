using System;
using ZenFit.src.modules;

namespace ZenFit.src.console
{
    internal class SelectionPrinter
    {
        public static string home()
        {

            Console.WriteLine("\nWelcome to ZenFit!\n");
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. Login (type 'login')");
            Console.WriteLine("2. Register (type 'register')");
            Console.WriteLine("3. Exit (type 'exit')");

            Console.Write("\nSelection: ");
            string selection = Console.ReadLine().ToLower();

            switch (selection)
            {
                case "login":
                    AuthenticationPrinter.login();
                    Console.Clear();
                    break;
                case "register":
                    AuthenticationPrinter.registration();
                    Console.Clear();
                    break;
                case "exit":
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

            return selection;
        }

        public static void setup()
        {
            string bodyType, goal;
            float weight, height;
            bool valid = true;

            Console.WriteLine("\n Let's SetUp Your Account!\n");
            Console.WriteLine("The honest you are, better the result:\n");
            Console.WriteLine("Pick your body type:");
            Console.WriteLine("* Ectomorph (slender, fast metabolism)\n* Mesomorph (naturally athletic)\n* Endomorph (stores fat easily)\n");
            do
            {
                Console.Write("1. Body Type: ");
                bodyType = Console.ReadLine().ToLower();
            } while (bodyType != "ectomorph" && bodyType != "mesomorph" && bodyType != "endomorph");

            do
            {
                Console.Write("2. Weight(kg): ");
                if (float.TryParse(Console.ReadLine(), out weight))
                {
                    valid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    valid = false;
                }

            } while (!valid);

            do
            {
                Console.Write("3. Height(m): ");
                if (float.TryParse(Console.ReadLine(), out height))
                {
                    valid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    valid = false;
                }

            } while (!valid);

            Console.WriteLine("\nPick your goal:");
            Console.WriteLine("* Fat loss\n* Strength\n* Hypertrophy (muscle growth)\n* Endurance\n");
            do
            {
                Console.Write("4. Goal: ");
                goal = Console.ReadLine().ToLower();
            } while (goal != "fat loss" && goal != "strength" && goal != "hypertrophy" && goal != "endurance");

            BodyStatusSelection user = new BodyStatusSelection(bodyType, height, weight, goal);
            Console.Clear();
        }

        public static string dashboard()
        {
            Console.WriteLine($"\nWelcome to ZenFit - {User.Name}!\n\n");
            Console.WriteLine("1. Generate Workout Plan");
            Console.WriteLine("2. Show Calendar");
            Console.WriteLine("3. Increase Difficulty");
            Console.WriteLine("3. Update Body Status");
            Console.WriteLine("4. Logout");

            Console.Write("\nSelection: ");
            string selection = Console.ReadLine().ToLower();

            switch (selection) 
            {
                case "generate workout plan":
                    Console.Clear();
                    Console.WriteLine("Generating Workout Plan...");
                    break;
                case "show calendar":
                    Console.Clear();
                    Console.WriteLine("Showing Calendar...");
                    break;
                case "increase difficulty":
                    Console.Clear();
                    Console.WriteLine("Increasing Difficulty...");
                    break;
                case "update body status":
                    Console.Clear();
                    Console.WriteLine("Updating Body Status...");
                    break;
                case "logout":
                    Console.Clear();
                    Console.WriteLine("Logging out...");
                    break;
            }

            return selection;
        }
    }
}
