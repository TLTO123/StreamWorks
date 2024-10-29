using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Custom;
using StreamWorks.Models;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Controllers;
using StreamWorksAPI.Models;
using StreamWorksAPI.Models.DTOs;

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
        public async Task<ActionResult<ResultadoMembresia>> Membresias()
        {
            ResultadoMembresia resultado = new ResultadoMembresia();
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
        public async Task<ActionResult<ResultadoRUsuario>> Registrarse(UsuarioDTO objeto)
        {
            ResultadoRUsuario r = new ResultadoRUsuario();
            var modeloUsuario = new Usuario
            {
                IdUsuario = objeto.IdUsuario,
                Nombres = objeto.Nombres,
                Apellidos = objeto.Apellidos,
                NombreUsuario = objeto.NombreUsuario,
                Clave = _utillidades.EncriptarSHA256(objeto.Clave),
                Correo = objeto.Correo,
                FechaNacimiento = objeto.FechaNacimiento,
                IdMembresia = objeto.IdMembresia,
                IdEstadoUsuario = 1,
                IdTipoUsuario = 2
            };
            if (!_utillidades.ValidarNombres(modeloUsuario.Nombres))
            {
                r.Respuesta = false;
                r.Mensaje = "Ingrese nombres válidos";
                return Ok(r);
            }
            else if(!_utillidades.ValidarNombres(modeloUsuario.Apellidos))
            {
                r.Respuesta =false;
                r.Mensaje = "Ingrese apellidos válidos";
                return Ok(r);
            }
            else if(!_utillidades.ValidarNombreUsuario(modeloUsuario.NombreUsuario))
            {
                r.Respuesta = false;
                r.Mensaje = "El nombre de usuario debe contener mínimo 6 caracteres, una mayúscula, minúscula y un número";
                return Ok(r);
            }
            else if (!_utillidades.ValidarCorreo(modeloUsuario.Correo))
            {
                r.Respuesta = false;
                r.Mensaje = "Ingrese un correo válido";
                return Ok(r);
            }
            else if(!_utillidades.ValidarEdad(modeloUsuario.FechaNacimiento))
            {
                r.Respuesta = false;
                r.Mensaje = "Ingrese una fecha de nacimiento válida";
                return Ok(r);
            }
            else if (!_utillidades.ValidarClave(objeto.Clave))
            {
                r.Respuesta = false;
                r.Mensaje = "Contraseña inválida, debe contener 8 caracteres, una mayúscula, una minúscula y un número";
                return Ok(r);
            }
            await _context.Usuarios.AddAsync(modeloUsuario);
            await _context.SaveChangesAsync();
            if (modeloUsuario.IdUsuario != null)
            {
                r.Respuesta = true;
                r.Mensaje = "Usuario creado correctamente";
                return Ok(r);
            }
            else
            {
                r.Respuesta = false;
                r.Mensaje = "Ocurrió un error al ingresar el usuario";
                return Ok(r);
            }
        }

        [HttpGet]
        [Route("ObtenerUsuario/{idUsuario}")]
        public async Task<ActionResult<UsuarioDTO>> ObtenerUsuario(string idUsuario)
        {
            // Buscar al usuario por su Id
            var usuarioDB = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            // Verificar si el usuario fue encontrado
            if (usuarioDB == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            // Crear el DTO para devolver la información del usuario
            UsuarioDTO usuarioDTO = new UsuarioDTO
            {
                IdUsuario = usuarioDB.IdUsuario,
                NombreUsuario = usuarioDB.NombreUsuario,
                Nombres = usuarioDB.Nombres,
                Apellidos = usuarioDB.Apellidos,
                Correo = usuarioDB.Correo,
                FechaNacimiento = usuarioDB.FechaNacimiento,
                Clave = usuarioDB.Clave,
                IdMembresia = usuarioDB.IdMembresia
            };

            return Ok(usuarioDTO);
        }


        [HttpPut]
        [Route("ActualizarUsuario")]
        public async Task<IActionResult> ActualizarUsuario(UsuarioDTO usuarioDTO)
        {

            
            var usuarioDB = await _context.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == usuarioDTO.IdUsuario);

            if (usuarioDB == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            usuarioDB.Nombres = usuarioDTO.Nombres;
            usuarioDB.Apellidos = usuarioDTO.Apellidos;
            usuarioDB.Correo = usuarioDTO.Correo;
            usuarioDB.IdMembresia = usuarioDTO.IdMembresia;
            usuarioDB.NombreUsuario = usuarioDTO.NombreUsuario;

            _context.Usuarios.Update(usuarioDB);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Usuario actualizado con éxito" , Respuesta = true});
        }


        [HttpPost]
        [Route("Login")]
        public async Task<ActionResult<ResultadoLogin>> Login(LoginDTO objeto)
        {
            ResultadoLogin resultado = new ResultadoLogin();
            var usuarioEncontrado = await _context.Usuarios.Where(u =>
                u.NombreUsuario == objeto.Usuario &&
                u.Correo == objeto.Correo &&
                u.Clave == _utillidades.EncriptarSHA256(objeto.Clave)).FirstOrDefaultAsync();
            if (usuarioEncontrado != null)
            {
                resultado.Mensaje = "Se inició sesión correctamente";
                resultado.Token = _utillidades.GenerarJwt(usuarioEncontrado);
                resultado.Usuario = objeto.Usuario;
                resultado.IdUsuario = usuarioEncontrado.IdUsuario!;
                resultado.IdTipoUsuario = usuarioEncontrado.IdTipoUsuario;
                return Ok(resultado);
            }
            else
            {
                resultado.Mensaje = "No se encontró el usuario";
                resultado.Token = "";
                resultado.Usuario = "";
                resultado.IdUsuario = "";
                return Ok(resultado);
            }
        }


        
    }
}
