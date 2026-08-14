using CircuitSimulator.Domain.Entities;
using CircuitSimulator.Domain.Enums;

namespace CircuitSimulator.Domain.Components
{
    public class VoltageSource: Component
    {
        public VoltageSource(string id, string name, double voltage) : base(id, name, ComponentType.VoltageSource)
        {
            if (voltage <= 0)
            {
                throw new ArgumentException("Voltage must be greater than zero.", nameof(voltage));
            }
            Voltage = voltage;
        }

        public double Voltage { get; }

        public override double GetValue()
        {
            return Voltage;
        }
    }
}
        
    
