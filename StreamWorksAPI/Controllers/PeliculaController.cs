using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Models;
using StreamWorks.Models.DTOs;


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
                    Descripcion = item.IdDescripcionNavigation.Descripcion1
                });
            }
            resultado.ListaPelicula = listaDTO;
            return Ok(resultado);
        }
    }
}
