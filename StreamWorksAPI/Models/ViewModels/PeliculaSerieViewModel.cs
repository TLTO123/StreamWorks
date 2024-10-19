using StreamWorks.Models.DTOs;

namespace StreamWorksAPI.Models.ViewModels
{
    public class PeliculaSerieViewModel
    {
        public List<SerieDTO> ListaSerie { get; set; } = null!;
        public List<PeliculaDTO> ListaPelicula { get; set; } = null!;
    }
}
