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
    public class PeliculaController : ControllerBase
    {
        private readonly StreamWorksContext _context;
        public PeliculaController(StreamWorksContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<ActionResult<ResultadoPelicula>> Lista()
        {
            ResultadoPelicula resultado = new ResultadoPelicula();
            var listaDTO = new List<PeliculaDTO>();
            var listaDB = await _context.Peliculas.Include(e => e.IdDescripcionNavigation).ToListAsync();
            foreach (var item in listaDB)
            {
                listaDTO.Add(new PeliculaDTO
                {
                    IdPelicula = item.IdPelicula,
                    NombrePelicula = item.Pelicula1,
                    Duracion = item.Duracion,
                    Descripcion = item.IdDescripcionNavigation.DescripcionT,
                    ImagenUrl = item.ImagenUrl
                });
            }
            resultado.ListaPelicula = listaDTO;
            return Ok(resultado);
        }

        [HttpGet]
        [Route("ObtenerPelicula/{idPelicula}")]
        public async Task<ActionResult<PeliculaDTO>> ObtenerPelicula(string idPelicula)
        {
            // Buscar la película por su Id
            var peliculaDB = await _context.Peliculas
                .Include(e => e.IdDescripcionNavigation)
                .FirstOrDefaultAsync(p => p.IdPelicula == idPelicula);

            // Verificar si la película fue encontrada
            if (peliculaDB == null)
            {
                return NotFound(new { mensaje = "Película no encontrada" });
            }

            // Crear el DTO para devolver la información de la película
            PeliculaDTO peliculaDTO = new PeliculaDTO
            {
                IdPelicula = peliculaDB.IdPelicula,
                NombrePelicula = peliculaDB.Pelicula1,
                Duracion = peliculaDB.Duracion,
                Descripcion = peliculaDB.IdDescripcionNavigation.DescripcionT,
                ImagenUrl = peliculaDB.ImagenUrl
            };

            return Ok(peliculaDTO);
        }



    }
}
