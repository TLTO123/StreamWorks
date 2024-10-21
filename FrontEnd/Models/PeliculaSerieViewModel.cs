

using StreamWorks.Models;

namespace StreamWorks.Models
{
    public class PeliculaSerieViewModel
    {
        public List<Serie> ListaSerie { get; set; } = null!;
        public List<Pelicula> ListaPelicula { get; set; } = null!;
        public string Usuario { get; set; } = null!;

        public string IdUsuario { get; set; } = null!;

    }
}
