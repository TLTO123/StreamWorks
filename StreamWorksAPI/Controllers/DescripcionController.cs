using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DescripcionController : ControllerBase
    {
        private readonly StreamWorksContext _db;

        public DescripcionController(StreamWorksContext db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("Lista")]
        public IActionResult index()
        {
            List<Descripcion> descripciones = new List<Descripcion>();
            try
            {
                descripciones = _db.Descripcion.ToList()!;
                if (descripciones == null)
                    return NotFound();
                return Ok(descripciones);
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpGet]
        [Route("Lista/{idDescripcion:int}")]
        public IActionResult one(int idDescripcion)
        {
            Descripcion descripcion = new Descripcion();
            try
            {
                descripcion = _db.Descripcion.Find(idDescripcion)!;
                if (descripcion == null)
                    return NotFound();
                return Ok(descripcion);
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Agregar")]
        public IActionResult agregar([FromBody] Descripcion descripcion)
        {
            //validar datos
            try
            {
                _db.Descripcion.Add(descripcion);
                _db.SaveChanges();
                return Ok("Descripción creada correctamente");
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Editar/{idDescripcion:int}")]
        public IActionResult editar(int idDescripcion, [FromBody] Descripcion oDescripcion)
        {
            //validar entrada de datos
            Descripcion descripcion = _db.Descripcion.Find(idDescripcion)!;
            if (descripcion == null)
                return BadRequest("Descripción no valida");
            try
            {
                //asingar nuevos valores para el registro de la entidad entidad 
                descripcion.DescripcionT = oDescripcion.DescripcionT is null ? descripcion.DescripcionT : oDescripcion.DescripcionT;
                descripcion.Año = oDescripcion.Año is null ? descripcion.Año : oDescripcion.Año;

                //actualizar
                _db.Descripcion.Update(descripcion);
                _db.SaveChanges();
                return Ok("Descripción editada correctamente");
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Eliminar/{idDescripcion:int}")]
        public IActionResult eliminar(int idDescripcion)
        {
            try
            {
                Descripcion descripcion = _db.Descripcion.Find(idDescripcion)!;
                if (descripcion == null)
                    return BadRequest("Descripción no valida");
                _db.Descripcion.Remove(descripcion);
                _db.SaveChanges();
                return Ok("Descripción eliminada correctamente");
            } catch(Exception err) { return BadRequest(err.Message); }
        }
    }
}
