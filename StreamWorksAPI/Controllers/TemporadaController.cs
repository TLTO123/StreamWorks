using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class TemporadaController : ControllerBase
    {
        private readonly StreamWorksContext _context;

        public TemporadaController(StreamWorksContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<ActionResult<Temporadum>> index()
        {
            try
            {
                List<Temporadum> lista = new List<Temporadum>();
                lista = await _context.Temporada.Include(t => t.IdSerieNavigation).ToListAsync()!;
                return Ok(lista);
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet]
        [Route("ListabySerie/{idSerie}")]
        public async Task<ActionResult<Temporadum>> temporadas(string idSerie)
        {
            try
            {
                //verificando sí existe una serie con el valor recibido
                if (await _context.Series.FindAsync(idSerie) == null)
                    return BadRequest(new { mensaje = "Serie no valida" });
                List<Temporadum> lista = new List<Temporadum>();
                lista = await _context.Temporada
                    //.Include(t => t.IdSerieNavigation)
                    //.Include(t => t.IdSerieNavigation.IdDescripcionNavigation)
                    .Where(t => t.IdSerie == idSerie).ToListAsync()!;
                if (lista == null)
                    return BadRequest(new { mensaje = "No se encontraron temporadas de la serie" });
                lista.ForEach(t => t.IdSerieNavigation = null);
                return Ok(lista);

            }
            catch (Exception err) { return BadRequest(new { mensaje = err.Message }); }
        }

        [HttpGet]
        [Route("Lista/{idTemporada}")]
        public async Task<ActionResult<Temporadum>> one(string idTemporada)
        {
            var temporada = await _context.Temporada
                .FindAsync(idTemporada);
            if (temporada == null)
                return BadRequest(new { mensaje = "Temporada no valida" });
            Temporadum resultado = await _context.Temporada.Include(t => t.IdSerieNavigation).FirstOrDefaultAsync()!;
            return Ok(resultado);
        }

        [HttpPost]
        [Route("Agregar")]
        public async Task<ActionResult<Temporadum>> agregar([FromBody] Temporadum temporadum)
        {
            //validar datos de entrada
            try
            {
                await _context.Temporada.AddAsync(temporadum);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Temporada creada correctamente" });
            }
            catch (Exception err) { return BadRequest(err.Message); }
        }

        [HttpPost]
        [Route("Editar/{idTemporada}")]
        public async Task<ActionResult<Temporadum>> editar([FromBody] Temporadum oTemporada, string idTemporada)
        {
            //validar datos de entrada
            try
            {
                var item = await _context.Temporada.FindAsync(idTemporada);
                if (item == null) return BadRequest(new { mensaje = "Temporada no valida" });

                Temporadum temporadum = new Temporadum()
                {
                    IdTemporada = idTemporada,
                    NombreTemporada = oTemporada.NombreTemporada,
                    IdSerie = oTemporada.IdSerie
                };
                _context.Temporada.Update(temporadum);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Temporada editada correctamente" });
            }
            catch (Exception err) { return BadRequest(new { err.Message }); }
        }

        [HttpPost]
        [Route("Eliminar/{idTemporada}")]
        public async Task<ActionResult<Temporadum>> eliminar(string idTemporada)
        {
            var item = await _context.Temporada.FindAsync(idTemporada);
            if(item == null)  return BadRequest(new {mensaje = "Temporada no valida"});
            try
            {
                _context.Temporada.Remove(item);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Temporada eliminada corractamente" });
            }catch(Exception err) { return BadRequest(new { mensaje = err.Message }); }
        }
    }
}
