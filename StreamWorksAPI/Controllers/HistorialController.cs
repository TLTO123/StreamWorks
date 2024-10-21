using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StreamWorksAPI.Models;
using StreamWorksAPI.Models.DTOs;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class HistorialController : ControllerBase
    {
        private readonly StreamWorksContext _context;
        public HistorialController(StreamWorksContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Route("RegistrarHistorial")]
        public async Task<ActionResult<ResultadoHistorial>>RegistrarHistorial(HistorialDTO historial)
        {
            ResultadoHistorial r = new ResultadoHistorial();
            var modeloHistorial = new Historial
            {
                IdPerfil = historial.IdPerfil
            };
            await _context.Historials.AddAsync(modeloHistorial);
            await _context.SaveChangesAsync();
            if (modeloHistorial.IdPerfil != null)
            {
                var modeloHistoriald = new DetalleHistorial
                {
                    IdDescripcion = historial.IdDescripcion,
                    IdHistorial = historial.IdHistorial
                };
                await _context.DetalleHistorials.AddAsync(modeloHistoriald);
                await _context.SaveChangesAsync();
                if (modeloHistoriald.IdHistorial != 0)
                {
                    r.Respuesta = true;
                    r.Mensaje = "Historial creado correctamente";
                    return Ok(r);
                }
                else
                {
                    r.Respuesta = false;
                    r.Mensaje = "Ocurrió un error al ingresar el detalle historial";
                    return Ok(r);
                }
            }
            else
            {
                r.Respuesta = false;
                r.Mensaje = "Ocurrió un error al ingresar el historial";
                return Ok(r);
            }
        }
    }    
}
