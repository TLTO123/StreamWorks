using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoUsuarioController : ControllerBase
    {
        private readonly StreamWorksContext _db;

        public TipoUsuarioController(StreamWorksContext db) 
        {
            _db = db;
        }

        [HttpGet]
        [Route("Tipos")]
        public IActionResult Index()
        {
            //creando una lista vacía para guardar los tipos de usuarios
            List<TipoUsuario> tiposusuarios = new List<TipoUsuario>();
            try
            {
                //obteniendo los tipos de empleados y almacenando en la lista
                tiposusuarios = _db.TipoUsuarios.ToList();
                //retornando respuesta
                return Ok(tiposusuarios);
            }catch(Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpGet]
        [Route("Tipos/{idTipo:int}")]
        public IActionResult One(int idTipo)
        {
            //creando un objeto para almacenar un registro con el id
            TipoUsuario tipousuario = _db.TipoUsuarios.Find(idTipo)!;
            //verificando sí existe
            if (tipousuario == null)
                return BadRequest("Tipo de usuario no valido");
            try
            {
                //obteniendo todo el registro con el idTipo
                //tipousuario = _db.TipoUsuarios.Where(tu => tu.IdTipoUsuario == idTipo).FirstOrDefault()!;
                return Ok(tipousuario);
            }catch(Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpPost]
        [Route("Agregar")]
        public IActionResult agregar([FromBody]TipoUsuario oTipoUsuario)
        {
            //validar campos
            try
            {
                //agregar registro a la tabla
                _db.TipoUsuarios.Add(oTipoUsuario);
                //guardando cambios para la db
                _db.SaveChanges();
                return Ok("Tipo de usuario creado correctamente");
            }catch(Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpPost]
        [Route("Editar/{idTipo:int}")]
        public IActionResult editar(int idTipo, [FromBody] TipoUsuario oTipo)
        {
            //buscar existencia
            TipoUsuario tipo = _db.TipoUsuarios.Find(idTipo)!;
            //verificando existencia
            if (tipo == null)
                return BadRequest("Tipo de usuario no valido");
            try
            {
                //asinando los nuevos valores al registro
                tipo.TipoUsuario1 = oTipo.TipoUsuario1 is null ? tipo.TipoUsuario1 : oTipo.TipoUsuario1;
                //actualizando
                _db.TipoUsuarios.Update(tipo);
                _db.SaveChanges();
                return Ok("Tipo de usuario editado corretamente");
            }catch(Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpPost]
        [Route("Eliminar/{idTipo:int}")]
        public IActionResult eliminar(int idTipo)
        {
            //verificando existencia
            TipoUsuario tipo = _db.TipoUsuarios.Find(idTipo)!;
            if (tipo == null)
                return BadRequest("Tipo de usuario no valido");
            try
            {
                _db.TipoUsuarios.Remove(tipo);
                _db.SaveChanges();
                return Ok("Tipo de usuario eliminado");
            }
            catch (Exception err)
            {
                return BadRequest(err.Message);
            }
            
        }
    }
}
