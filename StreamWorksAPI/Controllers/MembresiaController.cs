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

    }
}
