using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CircuitSimulator.Domain.Entities
{
    public class Circuit
    {
        private readonly List<Component> _components = [];
        public IReadOnlyCollection<Component> Components => _components;

        public void AddComponent(Component component)
        {
            if (component == null)
            {
                throw new ArgumentNullException(nameof(component));
            }

            _components.Add(component);
        }
    }
}