using StreamWorks.Models;

namespace StreamWorks.Models
{
    public class Temporada
    {
        public string IdTemporada { get; set; } = null!;

        public string NombreTemporada { get; set; } = null!;

        public string IdSerie { get; set; } = null!;

        public virtual ICollection<Capitulo> Capitulos { get; set; } = new List<Capitulo>();


    }
}
