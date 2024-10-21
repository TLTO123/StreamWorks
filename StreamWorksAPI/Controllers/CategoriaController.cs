using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly StreamWorksContext _db;

        public CategoriaController(StreamWorksContext db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("Categorias")]
        public IActionResult index()
        {
            List<Categorium> categorias = new List<Categorium>();
            try
            {
                categorias = _db.Categoria.ToList()!;
                return Ok(categorias);
            }
            catch (Exception err) { return BadRequest(err.Message); }

        }

        [HttpGet]
        [Route("Categorias/{idCategoria}")]
        public IActionResult one(string idCategoria) 
        {
            try
            {
                Categorium categoria = _db.Categoria.Find(idCategoria)!;
                if (categoria == null)
                    return BadRequest("Categoria no valida");
                return Ok(categoria);
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Agregar")]
        public IActionResult agregar([FromBody] Categorium categoria)
        {
            //validar datos de entrada
            try
            {
                _db.Categoria.Add(categoria);
                _db.SaveChanges();
                return Ok("Categoria creada correctamente");
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Editar/{idCategoria}")]
        public IActionResult editar(string idCategoria, [FromBody] Categorium oCategoria)
        {
            Categorium categoria = _db.Categoria.Find(idCategoria)!;
            if (categoria == null)
                return BadRequest("Categoria no valida");
            try
            {
                //validar campos

                //asinar al objeto categoria los nuevos valores
                categoria.NombreCategoria = oCategoria.NombreCategoria is null ? categoria.NombreCategoria : oCategoria.NombreCategoria;

                //actualizando la entidad
                _db.Categoria.Update(categoria);
                _db.SaveChanges();
                return Ok("Categoria editada correctamente");
            }catch(Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Eliminar/{idCategoria}")]
        public IActionResult eliminar(string idCategoria)
        {
            Categorium categoria = _db.Categoria.Find(idCategoria)!;
            if (categoria == null)
                return BadRequest("Categoria no valida");
            try
            {
                _db.Categoria.Remove(categoria);
                _db.SaveChanges();
                return Ok("Categoria eliminada corractamente");
            }catch(Exception err) { return BadRequest(err.Message); }
        }
    }
}
