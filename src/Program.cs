using System;
using ZenFit.src.console;
using ZenFit.src.modules;


namespace ZenFit.src
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("This is just for demonstrating the use of revert command.");
            asdfladfk;
            string homeSelection, dashboardSelection = "";
            try
            {
                do
                {
                    homeSelection = SelectionPrinter.home();

                    switch (homeSelection)
                    {
                        case "login":
                            User.getUser();
                            dashboardSelection = SelectionPrinter.dashboard();
                            break;
                        case "register":
                            User.getUser();
                            OutputPrinter.registrationSuccess();
                            SelectionPrinter.setup();
                            BodyStatusSelection.getStatusSelection();
                            OutputPrinter.setupSuccess();
                            dashboardSelection = SelectionPrinter.dashboard();
                            break;
                    }

                    if(dashboardSelection.Length != 0)
                    {
                        do
                        {
                            switch(dashboardSelection)
                            {
                                case "generate workout plan":
                                    Console.WriteLine("LOGIC: Generating Workout Plan");
                                    break;
                                case "show calendar":
                                    Console.WriteLine("LOGIC: Showing Calendar");
                                    break;
                                case "increase difficulty":
                                    Console.WriteLine("LOGIC: Increasing Difficulty");
                                    break;
                                case "update body status":
                                    Console.WriteLine("LOGIC: Updating Body Status");
                                    break;
                                case "logout":
                                    Console.WriteLine("LOGIC: Logging out");
                                    break;
                            }
                        } while (dashboardSelection != "logout");
                    }

                    Console.Clear();
                } while (homeSelection != "exit");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}