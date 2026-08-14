using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CircuitSimulator.Application.Services;
using CircuitSimulator.Domain.Components;
using CircuitSimulator.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CircuitSimulator.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CircuitsController : ControllerBase
    {
        private readonly CircuitService _circuitService;
        private readonly ILogger<CircuitsController> _logger;

        public CircuitsController(ILogger<CircuitsController> logger, CircuitService circuitService)
        {
            _logger = logger;
            _circuitService = circuitService;
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            var circuit = new Circuit();

            circuit.AddComponent(
                new VoltageSource(
                    "V1",
                    "Fonte 12V",
                    12));

            circuit.AddComponent(
                new Resistor(
                    "R1",
                    "Resistor 10 Ohms",
                    10));

            circuit.AddComponent(
                new Resistor(
                    "R2",
                    "Resistor 20 Ohms",
                    20));

            var result = _circuitService.SolveCircuit(circuit);

            return Ok(result);            
        }


    }
}