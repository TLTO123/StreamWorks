using StreamWorksAPI.Models;

namespace StreamWorks.Models.DTOs
{
    public class TemporadaDTO
    {
        public string IdTemporada { get; set; } = null!;

        public string NombreTemporada { get; set; } = null!;

        public string IdSerie { get; set; } = null!;

        public virtual ICollection<CapituloDTO> Capitulos { get; set; } = new List<CapituloDTO>();


    }
}
