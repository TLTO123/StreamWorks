using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Models.DTOs;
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
                    IdHistorial = modeloHistorial.IdHistorial
                };
                 _context.DetalleHistorials.Add(modeloHistoriald);
                 _context.SaveChanges();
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

        [HttpGet]
        [Route("ObtenerHistorial/{idperfil}")]
        public async Task<ActionResult<HistorialLista>> obtenerLista(string idperfil)
        {
            HistorialLista r = new HistorialLista();
            ResultadoListaHistorial obtener = new ResultadoListaHistorial();
            var listaDTO = new List<ResultadoListaHistorial>();
            // Buscar los historiales por el perfil
            var HistorialDB =   from d in  _context.DetalleHistorials
                                   join p in _context.Peliculas on d.IdDescripcion equals p.IdDescripcion
                                   join desc in _context.Descripcion on p.IdDescripcion equals desc.IdDescripcion
                          select new ResultadoListaHistorial
                              {
                                  NombrePelicula = p.Pelicula1,
                                  descripcion = desc.DescripcionT,
                                  foto = p.ImagenUrl!
                              };
            foreach (var item in HistorialDB)
            {
                listaDTO.Add(new ResultadoListaHistorial
                {
                    NombrePelicula = item.NombrePelicula,
                    descripcion = item.descripcion,
                    foto = item.foto
                });
            }
            r.lista = listaDTO;
            return Ok(r);
        }

    }    
}
