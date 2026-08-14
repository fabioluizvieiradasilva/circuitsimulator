using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CircuitSimulator.Domain.Components;
using CircuitSimulator.Domain.Entities;

namespace CircuitSimulator.Domain.Solvers
{
    public class CircuitSolver : ICircuitSolver
    {
        public CircuitSolution Solve(Circuit circuit)
        {
            ArgumentNullException.ThrowIfNull(circuit, nameof(circuit));

            var voltageSource = circuit.Components.OfType<VoltageSource>().FirstOrDefault();

            if (voltageSource == null)
            {
                throw new InvalidOperationException("Circuit must contain at least one voltage source.");
            }

            var resistors = circuit.Components.OfType<Resistor>().ToList();

            if (!resistors.Any())
            {
                throw new InvalidOperationException("Circuit must contain at least one resistor.");
            }

            var totalResistance = resistors.Sum(r => r.Resistance);
            var totalCurrent = voltageSource.Voltage / totalResistance;

            var currents = resistors.ToDictionary(r => r.Id, _ => totalCurrent);

            return new CircuitSolution
            {
                TotalVoltage = voltageSource.Voltage,
                TotalCurrent = totalCurrent,
                TotalResistance = totalResistance,
                ComponentCurrents = currents
            };
        }
    }
}