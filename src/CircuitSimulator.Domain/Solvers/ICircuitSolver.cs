using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CircuitSimulator.Domain.Entities;

namespace CircuitSimulator.Domain.Solvers
{
    public interface ICircuitSolver
    {
        CircuitSolution Solve(Circuit circuit);
    }
}