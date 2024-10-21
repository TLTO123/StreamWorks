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
        [Route("Lista")]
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
        [Route("Lista/{idUsuario}")]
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

        //[HttpPost]
        //[Route("Editar/{idUsuario}")]
        //public IActionResult editar(string idUsuario, [FromBody] Usuario oUsuario)
        //{
        //    //validar campos
        //    Usuario usuario = _db.Usuarios.Find(idUsuario)!;
        //    if (usuario == null)
        //        return BadRequest("Usuario no valido");
        //    try
        //    {

        //    }catch(Exception err) { return BadRequest(err.Message); }
        //}
    }
}
