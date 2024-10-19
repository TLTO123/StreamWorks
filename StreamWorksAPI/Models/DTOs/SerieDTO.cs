using StreamWorksAPI.Models;

namespace StreamWorks.Models.DTOs
{
    public class SerieDTO
    {
        public string IdSerie { get; set; } = null!;

        public string Serie1 { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public string? ImagenUrl { get; set; }

        public virtual ICollection<TemporadaDTO> Temporada { get; set; } = new List<TemporadaDTO>();

    }
}
