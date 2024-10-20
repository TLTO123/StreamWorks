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
                IdCapitulo = capituloDB.IdCapitulo,
                NombreCapitulo = capituloDB.NombreCapitulo,
            };

            return Ok(capituloDTO);
        }




    }
}
