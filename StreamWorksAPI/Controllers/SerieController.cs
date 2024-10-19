using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Models;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models.ViewModels;
using StreamWorksAPI.Models;


namespace StreamWorks.Controllers
{
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class SerieController : ControllerBase
    {
        private readonly StreamWorksContext _context;
        public SerieController(StreamWorksContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("ListaSerie")]
        public async Task<ActionResult<ResultadoSerie>> ListaSerie()
        {
            ResultadoSerie resultado = new ResultadoSerie();
            var listaDTO = new List<SerieDTO>();
            var listaDB = await _context.Series.Include(e => e.IdDescripcionNavigation).ToListAsync();
            foreach (var item in listaDB)
            {
                listaDTO.Add(new SerieDTO
                {
                    IdSerie = item.IdSerie,
                    Serie1 = item.Serie1,
                    Descripcion = item.IdDescripcionNavigation.Descripcion1,
                    ImagenUrl = item.ImagenUrl
                });
            }
            resultado.ListaSerie = listaDTO;
            return Ok(resultado);
        }

        /*
        [HttpGet]
        [Route("ListaSeriePelicula")]
        public async Task<ActionResult<ResultadoSerie>> ListaSeriePelicula()
        {
            PeliculaSerieViewModel resultado = new PeliculaSerieViewModel();
            var listaDTO = new List<SerieDTO>();
            var listaDB = await _context.Series.Include(e => e.IdDescripcionNavigation).ToListAsync();
            foreach (var item in listaDB)
            {
                listaDTO.Add(new SerieDTO
                {
                    IdSerie = item.IdSerie,
                    Serie1 = item.Serie1,
                    Descripcion = item.IdDescripcionNavigation.Descripcion1,
                    ImagenUrl = item.ImagenUrl
                });
            }
            resultado.ListaSerie = listaDTO;
            return Ok(resultado);

            
        }
        */
        
    }
}
