using HistoryCalculator.Enums;
using HistoryCalculator.Models;

namespace HistoryCalculator.Servises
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
    }
    
}
