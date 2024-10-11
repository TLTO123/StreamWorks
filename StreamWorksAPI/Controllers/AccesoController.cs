using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Custom;
using StreamWorks.Models;
using StreamWorks.Models.DTOs;

namespace StreamWorks.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class AccesoController : ControllerBase
    {
        private readonly StreamWorksContext _context;
        private readonly Utilities _utillidades;

        public AccesoController(StreamWorksContext context, Utilities utilidades)
        {
            _context = context;
            _utillidades = utilidades;
        }

        [HttpGet]
        [Route("Membresias")]
        public async Task<ActionResult<ResultadoAPI>> Membresias()
        {
            ResultadoAPI resultado = new ResultadoAPI();
            var listaDTO = new List<MembresiaDTO>();
            var listaDB = await _context.Membresia.ToListAsync();
            foreach(var item in listaDB)
            {
                listaDTO.Add(new MembresiaDTO
                {
                    IdMembresia = item.IdMembresia,
                    Membresia = item.Membresia,
                    Descripcion = item.Descripcion,
                    Costo = item.Costo,
                    CantidadPerfiles= item.CantidadPerfiles,
                    CalidadVideo = item.CalidadVideo    
                });
            }
            resultado.ListaMembresia = listaDTO;
            return Ok(resultado);
        }

        [HttpPost]
        [Route("Registrarse")]
        public async Task<IActionResult> Registrarse(UsuarioDTO objeto)
        {
            var modeloUsuario = new Usuario
            {
                IdUsuario = "Z",
                Nombres = objeto.Nombres,
                Apellidos = objeto.Apellidos,
                NombreUsuario = objeto.NombreUsuario,
                Clave = _utillidades.EncriptarSHA256(objeto.Clave),
                Correo = objeto.Correo,
                FechaNacimiento = objeto.FechaNacimiento,
                IdMembresia = "M1",
                IdEstadoUsuario = 1,
                IdTipoUsuario = 1
            };
            await _context.Usuarios.AddAsync(modeloUsuario);
            await _context.SaveChangesAsync();
            if (modeloUsuario.IdUsuario != null)
            {
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true });
            }
            else
            {
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false });
            }
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDTO objeto)
        {
            var usuarioEncontrado = await _context.Usuarios.Where(u =>
                u.NombreUsuario == objeto.Usuario &&
                u.Correo == objeto.Correo &&
                u.Clave == _utillidades.EncriptarSHA256(objeto.Clave)).FirstOrDefaultAsync();
            if (usuarioEncontrado != null)
            {
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, token = _utillidades.GenerarJwt(usuarioEncontrado) });
            }
            else
            {
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false, token = "" });

            }
        }
    }
}
