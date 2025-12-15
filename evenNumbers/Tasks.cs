using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace evenNumbers
{
    internal class Tasks
    {
        List<Numbers> values = new List<Numbers>();
        int n;
        public void ReadInput()
        {
            bool noError = true;
            string sn;
            while (noError)
            {
                Console.Write("Enter how many even numbers to generate: ");
                sn = Console.ReadLine();
                n = int.Parse(sn);
                if (n >= 0) {
                    noError = false;
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a positive integer.");
                }
            }
        }
        public void GenerateNumbers()
        {
            Random r = new Random();
            while (values.Count < n)
            {
                int number = r.Next(1, 51) * 2;
                Numbers enumbers = new Numbers(number);
                values.Add(enumbers);
                //Console.WriteLine(enumbers);
            }
        }

        public void PrintNumbers()
        {
            int divisibleBy10Count = 0;
            List<int> divisibleBy10List = new List<int>();

            Console.WriteLine("Generated numbers:");
            for (int i = 0; i < values.Count; i++)
            {
                if (values[i].number % 10 == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"{values[i].number} ");
                    Console.ResetColor();
                    divisibleBy10Count++;
                    divisibleBy10List.Add(values[i].number);
                }
                else
                {
                    Console.Write($"{values[i]} ");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Numbers divisible by 10 count: {divisibleBy10Count}");

            CalculateSpecialSum(divisibleBy10List);
        }

        private void CalculateSpecialSum(List<int> numbers)
        {
            double sum = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                sum += numbers[i] * Math.Pow(-2, i);
            }
            Console.WriteLine($"Special sum: {sum}");
        }
    }
}
