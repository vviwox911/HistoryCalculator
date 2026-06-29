using System;
using System.Collections.Generic;
using System.Text;

namespace HistoryCalculator.Models
{
    public record CalculationEntry(string Expression, double Result, DateTime CreatedAt);
    
}
