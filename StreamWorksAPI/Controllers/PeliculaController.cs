using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamWorks.Models;
using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models.ViewModels;
using StreamWorksAPI.Models;
using Microsoft.IdentityModel.Logging;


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
                    IdPelicula = item.IdPelicula!,
                    NombrePelicula = item.Pelicula1,
                    Duracion = item.Duracion,
                    Descripcion = item.IdDescripcionNavigation!.DescripcionT,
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
                IdPelicula = peliculaDB.IdPelicula!,
                NombrePelicula = peliculaDB.Pelicula1,
                Duracion = peliculaDB.Duracion,
<<<<<<< Updated upstream
                Descripcion = peliculaDB.IdDescripcionNavigation!.DescripcionT,
                ImagenUrl = peliculaDB.ImagenUrl
=======
                Descripcion = peliculaDB.IdDescripcionNavigation.Descripcion1,
                ImagenUrl = peliculaDB.ImagenUrl,
                idDescripcion = peliculaDB.IdDescripcion
>>>>>>> Stashed changes
            };

            return Ok(peliculaDTO);
        }

        [HttpPost]
        [Route("Agregar")]
        public async Task<ActionResult<Pelicula>> agregar([FromBody] Pelicula oPelicula)
        {
            //validaciones
            if (oPelicula == null)
                return BadRequest(new {mensaje = "Objeto no valido" });
            else
            {
                try
                {
                    if (!ModelState.IsValid)
                        return BadRequest(ModelState);
                    _context.Peliculas.Add(oPelicula);
                    await _context.SaveChangesAsync();
                    return Ok(new { mensaje = "Pelicula creada correctamente"});
                }
                catch (Exception err) { return BadRequest(new { mensaje = err.Message }); }
            }
        }

        [HttpPost]
        [Route("Editar/{idPelicula}")]
        public async Task<ActionResult<Pelicula>> editar(string idPelicula, 
            [FromBody] Pelicula oPelicula)
        {
            Pelicula item = _context.Peliculas.Find(idPelicula)!;
            //validaciones
            if (oPelicula == null || item == null)
                return BadRequest(new { mensaje = "Objeto no valido" });
            try
            {
                //modificar los valores
                Pelicula pelicula = new Pelicula
                {
                    IdPelicula = idPelicula is null ? item.IdPelicula : idPelicula,
                    Pelicula1 = oPelicula.Pelicula1 is null ? item.Pelicula1 : oPelicula.Pelicula1,
                    Duracion = oPelicula.Duracion is null ? item.Duracion : oPelicula.Duracion,
                    IdDescripcion =  oPelicula.IdDescripcion is null ? item.IdDescripcion : oPelicula.IdDescripcion,
                    ImagenUrl = oPelicula.ImagenUrl is null ? item.ImagenUrl : oPelicula.ImagenUrl,
                };

                _context.Peliculas.Update(pelicula);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Pelicula editada correctamente" });
            }catch(Exception err) { return BadRequest(new { mensaje = err.Message }); }
        }

        [HttpPost]
        [Route("Eliminar/{idPelicula}")]
        public async Task<ActionResult> eliminar(string idPelicula)
        {
            Pelicula pelicula = _context.Peliculas.Find(idPelicula)!;
            if (pelicula == null)
                return BadRequest(new { mensaje = "Pelicula no valida" });
            try
            {
                _context.Remove(pelicula);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Pelicula eliminada correctamente" });
            }catch(Exception err) { return BadRequest(new { mensaje = err.Message }); }
        }
    }
}
