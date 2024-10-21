using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembresiaController : ControllerBase
    {
        private readonly StreamWorksContext _db;

        public MembresiaController(StreamWorksContext context)
        {
            _db = context;
        }

        [HttpGet]
        [Route("Membresias")]
        public IActionResult Index()
        {
            try
            {
                List<Membresium> membresias = new List<Membresium>();
                membresias = _db.Membresia.ToList()!;
                return Ok(membresias);
            }catch(Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpGet]
        [Route("Membresias/{idMembresia}")]
        public IActionResult One(string idMembresia)
        {
            Membresium membresia = _db.Membresia.Find(idMembresia)!;
            if (membresia == null)
                return BadRequest("Membresia no valida");
            else
                return Ok(membresia);
        }

        [HttpPost]
        [Route("Agregar")]
        public IActionResult agregar([FromBody] Membresium oMembresia)
        {
            //validar datos
            try
            {
                _db.Membresia.Add(oMembresia);
                _db.SaveChanges();
                return Ok("Membresia creada correctamente");
            }catch (Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpPost]
        [Route("Editar/{idMembresia}")]
        public IActionResult editar(string idMembresia, [FromBody] Membresium oMembresia)
        {
            //validar campos
            Membresium membresium = _db.Membresia.Find(idMembresia)!;
            if (membresium == null)
                return BadRequest("Membresia no valida");
            try
            {
                membresium.Membresia = oMembresia.Membresia is null ? membresium.Membresia : oMembresia.Membresia;
                membresium.CalidadVideo = oMembresia.CalidadVideo is null ? membresium.CalidadVideo : oMembresia.CalidadVideo;
                membresium.CantidadPerfiles = oMembresia.CantidadPerfiles is 0 ? membresium.CantidadPerfiles : oMembresia.CantidadPerfiles;
                membresium.Costo = oMembresia.Costo is 0 ? membresium.Costo : oMembresia.Costo;
                membresium.Descripcion = oMembresia.Descripcion is null ? membresium.Descripcion : oMembresia.Descripcion;

                _db.Membresia.Update(membresium);
                _db.SaveChanges();
                return Ok("Membresia editada correctamente");
            }catch(Exception err)
            {
                return BadRequest(err);
            }
        }

        [HttpPost]
        [Route("Eliminar/{idMembresia}")]
        public IActionResult eliminar(string idMembresia)
        {
            Membresium membresium = _db.Membresia.Find(idMembresia)!;
            if (membresium == null)
                return BadRequest("Membresia no valida");
            try
            {
                _db.Membresia.Remove(membresium);
                _db.SaveChanges();
                return Ok("Membria eliminada correctamente");
            }catch(Exception err) { return BadRequest(err.Message); }
        }
    }
}
