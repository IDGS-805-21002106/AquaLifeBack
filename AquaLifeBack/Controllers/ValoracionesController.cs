using AquaLifeBack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic;
using System.Linq; 
using System.Threading.Tasks;

namespace AquaLifeBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValoracionesController : ControllerBase
    {
        private readonly BdaquaContext _context;

        public ValoracionesController(BdaquaContext context)
        {
            _context = context;
        }

        [HttpGet("Publicas")]
        public async Task<ActionResult<IEnumerable<Valoracion>>> GetValoracionesPublicas()
        {
            return await _context.Valoraciones
                .Include(v => v.Usuario)
                .Where(v => v.Aprobada)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
        }

        [HttpGet("Pendientes")]
        public async Task<ActionResult<IEnumerable<Valoracion>>> GetValoracionesPendientes()
        {
            return await _context.Valoraciones
                .Include(v => v.Usuario)
                .Where(v => !v.Aprobada)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult> PostValoracion(Valoracion valoracion)
        {
            valoracion.Fecha = DateTime.Now;
            valoracion.Aprobada = false;
            _context.Valoraciones.Add(valoracion);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Valoración enviada y pendiente de aprobación" });
        }

        [HttpPut("Aprobar/{id}")]
        public async Task<ActionResult> AprobarValoracion(int id)
        {
            var valoracion = await _context.Valoraciones.FindAsync(id);
            if (valoracion == null) return NotFound();

            valoracion.Aprobada = true;
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Valoración aprobada" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteValoracion(int id)
        {
            var valoracion = await _context.Valoraciones.FindAsync(id);
            if (valoracion == null) return NotFound();
 
            _context.Valoraciones.Remove(valoracion);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Valoración eliminada" });
        }
    }
}
