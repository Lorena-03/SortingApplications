using System;

namespace SortingApplications
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SORTING METHODS APPLICATION\n");

            StudentGradesProblem();
            ProductPricesProblem();
            ExamTimesProblem();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Problem 1: Sorting student grades
        static void StudentGradesProblem()
        {
            Console.WriteLine("Problem 1: Student Grades");

            int[] grades = { 85, 70, 90, 60, 75 };

            Console.WriteLine("Original grades:");
            PrintArray(grades);

            Array.Sort(grades);

            Console.WriteLine("Sorted grades (ascending):");
            PrintArray(grades);

            Console.WriteLine("Lowest grade: " + grades[0]);
            Console.WriteLine("Highest grade: " + grades[grades.Length - 1]);
            Console.WriteLine();
        }

        // Problem 2: Sorting product prices
        static void ProductPricesProblem()
        {
            Console.WriteLine("Problem 2: Product Prices");

            double[] prices = { 25.50, 10.99, 18.75, 5.99, 30.00 };

            Console.WriteLine("Original prices:");
            PrintArray(prices);

            Array.Sort(prices);

            Console.WriteLine("Prices from cheapest to most expensive:");
            PrintArray(prices);
            Console.WriteLine();
        }

        // Problem 3: Sorting exam times
        static void ExamTimesProblem()
        {
            Console.WriteLine("Problem 3: Exam Completion Times");

            int[] times = { 45, 60, 30, 50, 40 };

            Console.WriteLine("Original times (minutes):");
            PrintArray(times);

            Array.Sort(times);

            Console.WriteLine("Sorted times (fastest first):");
            PrintArray(times);

            Console.WriteLine("Fastest time: " + times[0] + " minutes");
            Console.WriteLine();
        }

        // Generic method to print arrays
        static void PrintArray<T>(T[] array)
        {
            foreach (var item in array)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }
    }
}
