using System;
using CalculatorOperations;
using CalculatorValidation;

namespace CreditCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SWE40006 Credit Calculator");
            Console.WriteLine("--------------------------");

            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\nSelect an operation:");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");

            Console.Write("Enter choice (1-4): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            double result;

            switch (choice)
            {
                case 1:
                    // Uses CalculatorOperations.dll
                    result = Operations.Add(num1, num2);
                    break;

                case 2:
                    result = Operations.Subtract(num1, num2);
                    break;

                case 3:
                    result = Operations.Multiply(num1, num2);
                    break;

                case 4:
                    // Uses CalculatorValidation.dll
                    if (!Validation.CanDivide(num2))
                    {
                        Console.WriteLine("Cannot divide by zero.");
                        Console.WriteLine("\nPress any key to exit...");
                        Console.ReadKey();
                        return;
                    }

                    result = Operations.Divide(num1, num2);
                    break;

                default:
                    return;
            }

            Console.WriteLine("Result: " + result);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}