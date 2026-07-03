using HistoryCalculator.Enums;
using HistoryCalculator.Models;

namespace HistoryCalculator.Services
{
    public class CalculatorService
    {
        public CalculatorMode Mode { get; private set; } = CalculatorMode.Standard;

        public void SwitchMode()
        {
            Mode = Mode == CalculatorMode.Standard
                ? CalculatorMode.Scientific
                : CalculatorMode.Standard;
        }

        public CalculationEntry Calculate(double a, string op, double b)
        {
            double result = op switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => b == 0
                     ? throw new DivideByZeroException("Divide by zero is not allowed.")
                     : a / b,
                _ => throw new ArgumentException($"Invalid operator: {op}. Supported operators are +, -, *, /.")
            };
            
            return new CalculationEntry($"{a} {op} {b}", result, DateTime.Now);
        }

        public CalculationEntry CalculateScientific(string op, double a)
        {
            double result = op switch
            {
                "sin" => Math.Sin(a * Math.PI / 180),
                "cos" => Math.Cos(a * Math.PI / 180),
                "tan" => Math.Tan(a * Math.PI / 180),
                "sqrt" => a < 0
                          ? throw new ArgumentException("The square root of a negative number")
                          : Math.Sqrt(a),
                "log" => a <= 0
                         ? throw new ArgumentException("The number must be above zero")
                         : Math.Log10(a),
                "abs" => Math.Abs(a),
                 _ => throw new ArgumentException($"Unknown operation {op}")


            };

            return new CalculationEntry($"{op}({a})", result, DateTime.Now);
        }
    }
}
    

