using HistoryCalculator.Enums;
using HistoryCalculator.Services;

namespace HistoryCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            var calc = new CalculatorService();
            var history = new HistoryService();

            while (true)
            {
                Console.WriteLine($"\n=== History Calculator [{calc.Mode}] ===");
                Console.WriteLine("[1] Calculate");
                Console.WriteLine("[2] View History");
                Console.WriteLine("[3] Switch Mode");
                Console.WriteLine("[0] Exit");
                Console.Write("Your choice: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1" when calc.Mode == CalculatorMode.Standard:
                        Console.Write("First number: ");
                        if (!double.TryParse(Console.ReadLine()?.Trim(), out double a))
                        {
                            Console.WriteLine("Invalid input.");
                            break;
                        }
                        Console.Write("Operation (+, -, *, /): ");
                        string op = Console.ReadLine()?.Trim() ?? "+";

                        Console.Write("Second number:");
                        if (!double.TryParse(Console.ReadLine()?.Trim(), out double b))
                        {
                            Console.WriteLine("Invalid input.");
                            break;
                        }

                        try
                        {
                            var entry = calc.Calculate(a, op, b);
                            Console.WriteLine($"{entry.Expression} = {Math.Round(entry.Result, 4)}");
                            history.Add(entry);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case "1" when calc.Mode == CalculatorMode.Scientific:
                        Console.WriteLine("sin, cos, tan, sqrt, log, abs");
                        Console.Write("Operation: ");
                        string sciOp = Console.ReadLine()?.Trim() ?? "";
                        Console.Write("Value: ");
                        if(!double.TryParse(Console.ReadLine()?.Trim(), out double val))
                        {
                            Console.WriteLine("Invalid input.");
                            break;
                        }

                        try
                        {
                            var entry = calc.CalculateScientific(sciOp, val);
                            Console.WriteLine($"► {entry.Expression} = {Math.Round(entry.Result, 4)}");
                            history.Add(entry);
                        }
                        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
                        break;


                    case "2":
                        if(history.Count == 0)
                        {
                            Console.WriteLine("History is empty");
                            break;
                        }
                        foreach(var e in history.GetLast(5))
                            Console.WriteLine($"{e.Expression} = {e.Result}");
                        break;

                    case "3":
                        calc.SwitchMode();
                        Console.WriteLine($"Mode switched to {calc.Mode}");
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}
            