using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models.ViewModels;
using StreamWorksAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace StreamWorksAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class PeliculaSerieController : ControllerBase
    {

        private readonly StreamWorksContext _context;
        public PeliculaSerieController(StreamWorksContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("ListaSeriePelicula")]
        public async Task<ActionResult<PeliculaSerieViewModel>> ListaSeriePelicula()
        {
            // Instanciamos el ViewModel que contendrá las listas de series y películas
            PeliculaSerieViewModel resultado = new PeliculaSerieViewModel();

            // ----- SERIES -----
            var listaSeriesDTO = new List<SerieDTO>();
            var listaSeriesDB = await _context.Series.Include(e => e.IdDescripcionNavigation).ToListAsync();
            foreach (var item in listaSeriesDB)
            {
                listaSeriesDTO.Add(new SerieDTO
                {
                    IdSerie = item.IdSerie,
                    Serie1 = item.Serie1,
                    Descripcion = item.IdDescripcionNavigation.DescripcionT,
                    ImagenUrl = item.ImagenUrl
                });
            }
            resultado.ListaSerie = listaSeriesDTO;

            // ----- PELÍCULAS -----
            var listaPeliculasDTO = new List<PeliculaDTO>();
            var listaPeliculasDB = await _context.Peliculas.Include(e => e.IdDescripcionNavigation).ToListAsync();
            foreach (var item in listaPeliculasDB)
            {
                listaPeliculasDTO.Add(new PeliculaDTO
                {
                    IdPelicula = item.IdPelicula!,
                    NombrePelicula = item.Pelicula1,
                    Descripcion = item.IdDescripcionNavigation!.DescripcionT,
                    ImagenUrl = item.ImagenUrl
                });
            }
            resultado.ListaPelicula = listaPeliculasDTO;

            
            return Ok(resultado); 
        }

    }
}
