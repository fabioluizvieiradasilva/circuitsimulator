using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CircuitSimulator.Domain.Solvers
{
    public class CircuitSolution
    {
        public double TotalVoltage { get; init; }
        public double TotalCurrent { get; init; }
        public double TotalResistance { get; init; }
        public IReadOnlyDictionary<string, double> ComponentCurrents { get; init; } = new Dictionary<string, double>();
    }
}