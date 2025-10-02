using System;
using ZenFit.src.modules;

namespace ZenFit.src.modules
{
    internal class BodyStatusSelection
    {
        public static string ID { get; set; }
        public static string Body_Type { get; set; }
        public static float Height { get; set; }
        public static float Weight { get; set; }
        public static float BMI { get; set; }
        public static string Classification { get; set; }
        public static string Goal { get; set; }

        public BodyStatusSelection(string bodyType, float height, float weight, string goal)
        {
            object[] bmiClassification = getBodyMassIndex(height, weight);

            ID = User.ID;
            Body_Type = bodyType;
            Height = height;
            Weight = weight;
            BMI = (float)bmiClassification[0];
            Classification = (string)bmiClassification[1];
            Goal = goal;
        }
        public static void getStatusSelection()
        {
            Console.WriteLine($"Status Selection:\n" +
                $"ID: {ID}\n" +
                $"Body Type: {Body_Type}\n" +
                $"Height (m): {Height}\n" +
                $"Weight (kg): {Weight}\n" +
                $"BMI: {BMI}\n" +
                $"Classification: {Classification}\n" +
                $"Goal: {Goal}");

        }

        public static string updateStatusSelection()
        {
            return "Update Status";
        }

        public static string deleteStatusSelection()
        {
            return "Delete Status";
        }

        public static object[] getBodyMassIndex(float height, float weight)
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

            return [bmi, classification];
        }
    }
}
