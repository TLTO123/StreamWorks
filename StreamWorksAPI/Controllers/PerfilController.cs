using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Custom;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models;
using StreamWorksAPI.Models.DTOs;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class PerfilController : ControllerBase
    {

        private readonly StreamWorksContext _context;
        private readonly Utilities _utillidades;

        public PerfilController(StreamWorksContext context, Utilities utilidades)
        {
            _context = context;
            _utillidades = utilidades;
        }

        [HttpGet]
        [Route("Lista/{idUsuario}")]
        public async Task<ActionResult<ResultadoPerfil>> Lista(string idUsuario)
        {
            ResultadoPerfil resultado = new ResultadoPerfil();
            var listaDTO = new List<PerfilDTO>();
            var listaDB = await _context.Perfils.Where(p => p.IdUsuario == idUsuario).ToListAsync();
            foreach (var item in listaDB)
            {
                listaDTO.Add(new PerfilDTO
                {
                    IdPerfil = item.IdPerfil,
                    NombrePerfil = item.NombrePerfil,
                    Foto = item.Foto,
                    IdUsuario = item.IdUsuario
                });
            }
            resultado.ListaPerfiles = listaDTO;
            return Ok(resultado);
        }

        [HttpGet]
        [Route("PerfilActivo")]
        public async Task<ActionResult<ResultadoPerfil>> PerfilActivo()
        {
            ResultadoEstadoPerfiles resultado = new ResultadoEstadoPerfiles();
            var listaDTO = new List<PerfilDTO>();
            var listaDB = await _context.Perfils.Where(p => p.Estado == 1).ToListAsync();
            foreach (var item in listaDB)
            {
                resultado.Perfil = item.IdPerfil;
            }
            return Ok(resultado);
        }

        [HttpPost]
        [Route("RPerfil")]
        public async Task<ActionResult<ResultadoRPerfil>> RegistrarPerfil(PerfilRegistro objeto)
        {
            ResultadoRPerfil r = new ResultadoRPerfil();
            var modeloPerfil = new Perfil
            {
                IdPerfil = "Z",
                NombrePerfil = objeto.NombrePerfil,
                Foto = objeto.Foto,
                IdUsuario = objeto.IdUsuario,
                Estado = 1
            };
            if (!_utillidades.ValidarNombreUsuario(modeloPerfil.NombrePerfil))
            {
                r.Respuesta = false;
                r.Mensaje = "Ingrese un nombre de perfil válido";
                return Ok(r);
            }
            await _context.Perfils.AddAsync(modeloPerfil);
            await _context.SaveChangesAsync();
            if (modeloPerfil.IdPerfil != null)
            {
                r.Respuesta = true;
                r.Mensaje = "Perfil creado correctamente";
                return Ok(r);
            }
            else
            {
                r.Respuesta = false;
                r.Mensaje = "Ocurrió un error al ingresar el perfil";
                return Ok(r);
            }
        }

        [HttpGet]
        [Route("ObtenerMembresia/{idUsuario}")]
        public async Task<ActionResult<ResultadoOMembresia>> ObtenerMembresia(string idUsuario)
        {
            ResultadoOMembresia r = new ResultadoOMembresia();
            // Buscar el usuario por su Id
            var usuarioDB = await _context.Usuarios.FirstOrDefaultAsync(p => p.IdUsuario == idUsuario);

            // Verificar si el usuario fue encontrado
            if (usuarioDB == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            r.idMembresia = usuarioDB.IdMembresia;

            return Ok(r);
        }

        [HttpPost]
        [Route("APerfil")]
        public async Task<ActionResult<ResultadoPerfil>> ActualizarPerfil(PerfilActualizacion perfil)
        {
            ResultadoRPerfil r = new ResultadoRPerfil();
            var idPerfil = perfil.IdPerfil;
            var PerfilesActualizar = await _context.Perfils
                                       .Where(p => !idPerfil.Contains(p.IdPerfil))
                                       .ToListAsync();
            foreach (var campo in PerfilesActualizar)
            {
                campo.Estado = 0;
            }
            var PerfilActualizar = await _context.Perfils
                                       .Where(p => idPerfil.Contains(p.IdPerfil))
                                       .ToListAsync();
            foreach (var campo in PerfilActualizar)
            {
                campo.Estado = 1;
            }
            await _context.SaveChangesAsync();
            if ( idPerfil != null)
            {
                r.Respuesta = true;
                r.Mensaje = "Perfil creado correctamente";
                return Ok(r);
            }
            else
            {
                r.Respuesta = false;
                r.Mensaje = "Ocurrió un error al ingresar el perfil";
                return Ok(r);
            }
        }
    }
}
