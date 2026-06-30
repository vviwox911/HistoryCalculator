using HistoryCalculator.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HistoryCalculator.Servises
{
    public class HistoryService
    {
        private readonly List<CalculationEntry> _entries = new();

        public void Add(CalculationEntry entry) => _entries.Add(entry);

        public IEnumerable<CalculationEntry> GetLast(int n) => _entries.TakeLast(n);

        public void Clear() => _entries.Clear();

        public int Count() => _entries.Count;

    }
}
