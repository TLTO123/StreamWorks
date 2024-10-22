using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Models;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models.ViewModels;
using StreamWorksAPI.Models;


namespace StreamWorks.Controllers
{
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class CapituloController : ControllerBase
    {
        private readonly StreamWorksContext _context;
        public CapituloController(StreamWorksContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("ObtenerCapitulo/{idCapitulo}")]
        public async Task<ActionResult<CapituloDTO>> ObtenerCapitulo(string idCapitulo)
        {
            // Buscar el capítulo por su Id
            var capituloDB = await _context.Capitulos
                .FirstOrDefaultAsync(c => c.IdCapitulo == idCapitulo);

            // Verificar si el capítulo fue encontrado
            if (capituloDB == null)
            {
                return NotFound(new { mensaje = "Capítulo no encontrado" });
            }

            // Crear el DTO para devolver la información del capítulo
            CapituloDTO capituloDTO = new CapituloDTO
            {
                IdCapitulo = capituloDB.IdCapitulo!,
                NombreCapitulo = capituloDB.NombreCapitulo,
            };

            return Ok(capituloDTO);
        }

        [HttpGet]
        [Route("ObtenerCapitulos/{idTemporada}")]
        public IActionResult obtenerCapitulos(string idTemporada)
        {
            var capitulos = _context.Capitulos
                .Where(c => c.IdTemporada == idTemporada);
            if (capitulos == null)
                return BadRequest(new { mensaje = "Capítulos no encontrados" });
            List<CapituloDTO> lista = new List<CapituloDTO>();
            foreach (var item in capitulos)
            {
                lista.Add(new CapituloDTO
                {
                    Descripcion = item.Descripcion,
                    IdCapitulo = item.IdCapitulo!,
                    IdTemporada = item.IdTemporada,
                    NombreCapitulo = item.NombreCapitulo
                });

            }

            return Ok(lista);

        }

        [HttpPost]
        [Route("Agregar")]
        public async Task<ActionResult<Capitulo>> agregar([FromBody] Capitulo capitulo)
        {
            try
            {
                //validar datos
                //agregar a la entidad
                await _context.Capitulos.AddAsync(capitulo);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Capítulo creado correctamente" });
            }
            catch (Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Editar/{idCapitulo}")]
        public async Task<ActionResult<Capitulo>> editar(string idCapitulo,[FromBody] Capitulo oCapitulo)
        {
            try
            {
                var item = await _context.Capitulos.FindAsync(idCapitulo);
                if (item == null)
                    return BadRequest(new { mensaje = "Capítulo no valido" });
                //validar datos
                //asignando los nuevos valores para la entidad a actualizar
                Capitulo capitulo = new Capitulo()
                {
                    IdCapitulo = idCapitulo,
                    NombreCapitulo = oCapitulo.NombreCapitulo is null ? item.NombreCapitulo : oCapitulo.NombreCapitulo,
                    Descripcion = oCapitulo.Descripcion is null ? item.Descripcion : oCapitulo.Descripcion,
                    IdTemporada = oCapitulo.IdTemporada is null ? item.IdTemporada : oCapitulo.IdTemporada
                };

                _context.Capitulos.Update(capitulo);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Capítulo editado correctamente" });

            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Eliminar/{idCapitulo}")]
        public async Task<ActionResult<Capitulo>> eliminar(string idCapitulo)
        {
            var item = await _context.Capitulos.FindAsync(idCapitulo);
            if (item == null)
                return BadRequest(new { mensaje = "Capítulo no valido" });
            try
            {
                _context.Capitulos.Remove(item);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Capítulo eliminado" });
            }catch(Exception err) { return BadRequest(err.Message); }
        }
    }
}
