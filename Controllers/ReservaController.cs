using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AmericanAirlinesApi.Data;
using AmericanAirlinesApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace AmericanAirlinesApi.Controllers
{
    [ApiController]
    [Route ("api/reserva/[controller]")]
    public class ReservaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservaController(AppDbContext context) => _context = context;

        [HttpPost]
        public IActionResult Post(Reserva reserva)
        {
            
            var aeronaveExiste = _context.Voos.Any(a => a.Id == voo.AeronaveId);


        }

        
    }
}