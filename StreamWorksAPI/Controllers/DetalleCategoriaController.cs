using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleCategoriaController : ControllerBase
    {
        private readonly StreamWorksContext _context;

        public DetalleCategoriaController(StreamWorksContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<ActionResult<DetalleCategorium>> index()
        {
            try
            {
                List<DetalleCategorium> resultado = await _context.DetalleCategoria
                    .Include(c => c.IdCategoriaNavigation)
                    .Include(d => d.IdDescripcionNavigation)
                    .ToListAsync();
                if (resultado == null)
                    return NotFound();
                return Ok(new { Lista = resultado });
            }catch(Exception err) { return BadRequest(new { mensaje = err.Message}); }
        }

        [HttpGet]
        [Route("ListabyCategoria/{idCategoria}")]
        public async Task<ActionResult<DetalleCategorium>> oneCategoria(string idCategoria)
        {
            try
            {
                var resultado = await _context.DetalleCategoria
                    .Include(c => c.IdCategoria)
                    .Include(d => d.IdDescripcion)
                    .FirstOrDefaultAsync(d => d.IdCategoria == idCategoria);
                if (resultado == null)
                    return BadRequest(new { mensaje = "Detalle no encontrado" });
                DetalleCategorium detalleCategorium = new DetalleCategorium()
                {
                    IdCategoria = resultado!.IdCategoria,
                    IdDescripcion = resultado!.IdDescripcion
                };
                return Ok(new { detalleCategorium });
            }
            catch (Exception err) { return BadRequest(new { mensaje = err.Message }); }
        }

        [HttpGet]
        [Route("ListabyDescripcion/{idDescripcion:int}")]
        public async Task<ActionResult<DetalleCategorium>> oneDescripcion(int idDescripcion)
        {
            try
            {
                var resultado = await _context.DetalleCategoria.Include(c => c.IdCategoria)
                    .Include(d => d.IdDescripcion)
                    .FirstOrDefaultAsync(d => d.IdDescripcion == idDescripcion);
                if(resultado == null)
                    return BadRequest(new { mensaje = "Detalle no encontrado"});
                DetalleCategorium detalleCategorium = new DetalleCategorium() { 
                    IdDescripcion = resultado.IdDescripcion!,
                    IdCategoria = resultado!.IdCategoria
                };
                return Ok(new { detalleCategorium });
            }catch(Exception err) { return BadRequest(new { err.Message }); }
        }

        [HttpPost]
        [Route("Agregar")]
        public async Task<ActionResult<DetalleCategorium>> agregar([FromBody] DetalleCategorium oDetalle)
        {
            //validar entrada
            try
            {
                await _context.DetalleCategoria.AddAsync(oDetalle);
                await _context.SaveChangesAsync();
                return Ok(new {mensaje = "Detalle creado correctamente"});
            }catch(Exception err) { return BadRequest(new { mensaje = err.Message }); }
        }

        //[HttpPost]
        //[Route("Ëditar/{id}")]
    }
}
