namespace StreamWorks.Models
{
    public class Serie
    {
        public string IdSerie { get; set; } = null!;

        public string Serie1 { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public string? ImagenUrl { get; set; }

        public string Usuario { get; set; } = null!;


        public virtual ICollection<Temporada> Temporada { get; set; } = new List<Temporada>();


    }

}