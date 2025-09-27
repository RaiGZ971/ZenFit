using System;
using ZenFit.src.modules;


namespace ZenFit.src
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter weight(kg): ");
                float weight = float.Parse(Console.ReadLine());

                Console.Write("Enter height(m): ");
                float height = float.Parse(Console.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }  
        }
    }
}