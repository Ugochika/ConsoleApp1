using System;

namespace ConsoleApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Declare and initialize variables
            string name = "John Doe";
            int age = 25;
            bool isAdmin = true;

            Console.WriteLine("Task 1 - Variable Output:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Is Admin: {isAdmin}");
            Console.WriteLine();

            // Task 2: Check if number is even or odd
            Console.WriteLine("Task 2 - Even/Odd Checker:");
            Console.Write("Enter an integer: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine("Even");
                }
                else
                {
                    Console.WriteLine("Odd");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
            Console.WriteLine();

            // Task 3: Print numbers 1 to 10 using for loop
            Console.WriteLine("Task 3 - Numbers 1 to 10:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();

            // Task 4: Array operations
            Console.WriteLine("Task 4 - Array Operations:");
            int[] numbers = { 2, 4, 6, 8, 10 };

            // Calculate sum
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            Console.WriteLine($"Sum of array elements: {sum}");

            // Print each element
            Console.WriteLine("Array elements:");
            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine();

            // Task 5: Greet method
            Console.WriteLine("Task 5 - Greeting Method:");
            Greet("Alice");

            // Keep console open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Task 5: Greet method
        static void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }
}
