using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Models;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models.ViewModels;
using StreamWorksAPI.Models;
using System.Diagnostics;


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
                    Descripcion = item.IdDescripcionNavigation.DescripcionT,
                    ImagenUrl = item.ImagenUrl
                });
            }
            resultado.ListaSerie = listaDTO;
            return Ok(resultado);
        }

        [HttpGet]
        [Route("ObtenerSerie/{idSerie}")]
        public async Task<ActionResult<SerieDTO>> ObtenerSerie(string idSerie)
        {
            // Buscar la serie por su Id
            var serieDB = await _context.Series
                                        .Include(e => e.IdDescripcionNavigation)
                                        .Include(s => s.Temporada)
                                        .ThenInclude(t => t.Capitulos)
                                        .FirstOrDefaultAsync(s => s.IdSerie == idSerie);

            if (serieDB == null || serieDB.Temporada == null || !serieDB.Temporada.Any())
            {
                return NotFound(new { mensaje = "Serie o temporadas no encontradas" });
            }
            else
            {
                Debug.WriteLine($"Serie: {serieDB.Serie1}, Temporadas: {serieDB.Temporada?.Count}, Capituloss: {serieDB.Temporada?.Sum(t => t.Capitulos?.Count ?? 0)}");
            }



            // Crear el DTO para devolver la información de la serie
            SerieDTO serieDTO = new SerieDTO
            {
                IdSerie = serieDB.IdSerie,
                Serie1 = serieDB.Serie1,
                Descripcion = serieDB.IdDescripcionNavigation?.DescripcionT!, 
                ImagenUrl = serieDB.ImagenUrl,
                Temporada = serieDB.Temporada?.Select(t => new TemporadaDTO
                {
                    IdTemporada = t.IdTemporada,
                    NombreTemporada = t.NombreTemporada,
                    Capitulos = t.Capitulos?.Select(c => new CapituloDTO
                    {
                        IdCapitulo = c.IdCapitulo,
                        NombreCapitulo = c.NombreCapitulo,
                        Descripcion = c.Descripcion
                    }).ToList() ?? new List<CapituloDTO>() 
                }).ToList() ?? new List<TemporadaDTO>() 
            };


            return Ok(serieDTO);
        }

    }
}
