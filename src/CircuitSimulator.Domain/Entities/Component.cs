using CircuitSimulator.Domain.Enums;

namespace CircuitSimulator.Domain.Entities
{
    public abstract class Component
    {
        protected Component(string id, string name, ComponentType type)
        {
            Id = id;
            Name = name;
            Type = type;            
        }
        public string Id { get; }

        public string Name { get; }

        public ComponentType Type { get; }

        public abstract double GetValue();        

    }
}