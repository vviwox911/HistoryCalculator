using System;
using System.Collections.Generic;

namespace HistoryCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> history = new List<string>();

            while (true)
            {
                Console.WriteLine("\n=== History Calculator ===");
                Console.WriteLine("[1] Calculate");
                Console.WriteLine("[2] View History");
                Console.WriteLine("[0] Exit");
                Console.WriteLine("Your choice: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "0":
                        break;
                    case "1":
                        Calculate(history);
                        break;
                    case "2":
                        ShowHistory(history);
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                static void Calculate(List<string> history)
                {
                    Console.WriteLine("First number: ");
                    if (!double.TryParse(Console.ReadLine(), out double a))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                        return;
                    }
                    Console.WriteLine("Operator (+, -, *, /): ");
                    string? op = Console.ReadLine();

                    Console.WriteLine("Second number: ");
                    if (!double.TryParse(Console.ReadLine(), out double b))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                        return;
                    }


                    double result;
                    switch (op)
                    {
                        case "+":
                            result = a + b;
                            break;
                        case "-":
                            result = a - b;
                            break;
                        case "*":
                            result = a * b;
                            break;
                        case "/":
                            if (b == 0)
                            {
                                Console.WriteLine("Invalid operation. Division by zero is not allowed.");
                                return;
                            }
                            result = a / b;
                            break;
                        default:
                            Console.WriteLine("Invalid operator. Please use +, -, *, or /.");
                            return;
                    }

                    string entry = $"{a} {op} {b} = {result}";
                    Console.WriteLine($"{entry}");
                    history.Add(entry);


                }

                static void ShowHistory(List<string> history)
                {
                    if(history.Count == 0)
                    {
                        Console.WriteLine("History is empty.");
                        return;
                    }

                    Console.WriteLine("--- History ---");
                    foreach(string entry in history)
                    {
                        Console.WriteLine($"  {entry}");
                    }
                    
                }
            }
        }
    }
}
