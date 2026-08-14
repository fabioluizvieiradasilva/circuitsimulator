using CircuitSimulator.Domain.Entities;
using CircuitSimulator.Domain.Solvers;

namespace CircuitSimulator.Application.Services
{
    public class CircuitService
    {
        private readonly ICircuitSolver _circuitSolver;

        public CircuitService(ICircuitSolver circuitSolver)
        {
            _circuitSolver = circuitSolver;
        }

        public CircuitSolution SolveCircuit(Circuit circuit)
        {
            return _circuitSolver.Solve(circuit);
        }
    }
}