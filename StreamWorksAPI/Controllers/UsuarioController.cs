using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly StreamWorksContext _db;

        public UsuarioController(StreamWorksContext db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("Usuarios")]
        public IActionResult index()
        {
            List<Usuario> usuarios = new List<Usuario>();
            try
            {
                usuarios = _db.Usuarios
                    .Include(u => u.oEstadoUsuario)
                    .Include(u => u.oMembresia)
                    .Include(u => u.oTipoUsuario).ToList()!;
                return Ok(usuarios);
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpGet]
        [Route("Usuarios/{idUsuario}")]
        public IActionResult one(string idUsuario)
        {
            Usuario usuario = _db.Usuarios.Find(idUsuario)!;
            if (usuario == null)
                return BadRequest("Usuario no valido");
            try
            {
                usuario = _db.Usuarios
                    .Include(u => u.oEstadoUsuario)
                    .Include(u => u.oTipoUsuario)
                    .Include(u => u.oMembresia)
                    .Where(u => u.IdUsuario == idUsuario).FirstOrDefault()!;
                return Ok(usuario);
            }catch(Exception err) { return BadRequest(err.Message); }
             
        }

        [HttpPost]
        [Route("Agregar")]
        public IActionResult agregar([FromBody] Usuario oUsuario)
        {
            //validar campos
            try
            {
                _db.Usuarios.Add(oUsuario);
                _db.SaveChanges();
                return Ok("Usuario creado correctamente");
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Editar/{idUsuario}")]
        public IActionResult editar(string idUsuario, [FromBody] Usuario oUsuario)
        {
            //validar campos
            Usuario usuario = _db.Usuarios.Find(idUsuario)!;
            if (usuario == null)
                return BadRequest("Usuario no valido");
            try
            {
                //asignando valores a modificar en la entidad
                usuario.NombreUsuario = oUsuario.NombreUsuario is null ? usuario.NombreUsuario : oUsuario.NombreUsuario;
                usuario.Nombres = oUsuario.Nombres is null ? usuario.Nombres : oUsuario.Nombres;
                usuario.Apellidos = oUsuario.Apellidos is null ? usuario.Apellidos: oUsuario.Apellidos;
                usuario.Correo = oUsuario.Correo is null ? usuario.Correo: oUsuario.Correo;
                usuario.Edad = oUsuario.Edad is null ? usuario.Edad: oUsuario.Edad;
                usuario.Clave = oUsuario.Clave is null ? usuario.Clave : oUsuario.Clave;
                usuario.IdMembresia = oUsuario.IdMembresia is null ? usuario.IdMembresia: oUsuario.IdMembresia;
                usuario.IdTipoUsuario = oUsuario.IdTipoUsuario is null ? usuario.IdTipoUsuario: oUsuario.IdTipoUsuario;
                usuario.IdEstadoUsuario = oUsuario.IdEstadoUsuario is null ? usuario.IdEstadoUsuario : oUsuario.IdEstadoUsuario;

                //actualizar la entidad 
                _db.Usuarios.Update(usuario);
                _db.SaveChanges();
                return Ok("Usuario editado correctamente");
            }
            catch (Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Eliminar/{idUsuario}")]
        public IActionResult eliminar(string idUsuario)
        {
            Usuario usuario = _db.Usuarios.Find(idUsuario)!;
            if (usuario == null)
                return BadRequest("Usuario no valido");
            try
            {
                _db.Usuarios.Remove(usuario);
                _db.SaveChanges();
                return Ok("Usuario eliminado correctamente");
            }catch(Exception err) { return BadRequest(err.Message); }
            
        }
    }
}
