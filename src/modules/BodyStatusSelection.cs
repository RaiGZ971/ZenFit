using System;

namespace ZenFit.src.modules
{
    internal class BodyStatusSelection
    {
        public static void createStatusSelection()
        {
            Console.WriteLine("Create Status");
        }

        public static string getStatusSelection()
        {
            return "Get Status";
        }

        public static string updateStatusSelection()
        {
            return "Update Status";
        }

        public static string deleteStatusSelection()
        {
            return "Delete Status";
        }

        public static string getBodyMassIndex(float height, float weight)
        {

            string classification;
            float bmi = weight / (height * height);

            if (bmi < 18.5)
                classification = "Underweight";
            else if (bmi >= 18.5 && bmi <= 24.9)
                classification = "Normal weight";
            else if (bmi >= 25 && bmi <= 29.9)
                classification = "Overweight";
            else if (bmi >= 30 && bmi <= 34.9)
                classification = "Obesity";
            else
                classification = "Extreme Obesity";

            return classification;
        }
    }
}
