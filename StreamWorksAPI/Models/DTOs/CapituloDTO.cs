using StreamWorksAPI.Models;

namespace StreamWorks.Models.DTOs
{
    public class CapituloDTO
    {
        public string IdCapitulo { get; set; } = null!;

        public string NombreCapitulo { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public string IdTemporada { get; set; } = null!;

    }
}
