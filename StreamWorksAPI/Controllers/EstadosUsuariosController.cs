using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstadosUsuariosController : ControllerBase
    {
        //declarando un modelo de la base
        public readonly StreamWorksContext _db;

        public EstadosUsuariosController(StreamWorksContext context)
        {
            _db = context;
        }

        [HttpGet]
        [Route("Estados")]
        public ActionResult Index()
        {
            //creando una lsita vacia para guardar los estados
            List<EstadoUsuario> estados = new List<EstadoUsuario>();
            try
            {
                //obtener una lista de los errores
                estados = _db.EstadoUsuarios.ToList();
                return Ok(estados);
            }catch(Exception err){
                return BadRequest(err.Message);
            }
        }

        //método para obtener un estado por id
        [HttpGet]
        [Route("Estados/{idEstado:int}")]
        public IActionResult One(int idEstado)
        {
            EstadoUsuario estado = _db.EstadoUsuarios.Find(idEstado);
            if (estado == null)
            {
                return NotFound(new { mensaje = "Estado no encontrado" });
            }
            try
            {
                //obteniendo de la db el registro con el idEstado, y guardarlo en el objeto estado
                estado = _db.EstadoUsuarios.Where(e => e.IdEstadoUsuario == idEstado).FirstOrDefault()!;
                //retornando respuestado
                return Ok(estado);
            }catch(Exception err)
            {
                return BadRequest(err.Message);
            }
        }

    }
}
