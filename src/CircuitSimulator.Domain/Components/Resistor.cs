using CircuitSimulator.Domain.Entities;
using CircuitSimulator.Domain.Enums;

namespace CircuitSimulator.Domain.Components
{
    public class Resistor: Component
    {
        public Resistor(string id, string name, double resistance) : base(id, name, ComponentType.Resistor)
        {
            if (resistance <= 0)
            {
                throw new ArgumentException("Resistance must be greater than zero.", nameof(resistance));
            }
            Resistance = resistance;
        }

        public double Resistance { get; }

        public override double GetValue()
        {
            return Resistance;
        }
    }
}