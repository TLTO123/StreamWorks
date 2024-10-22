namespace StreamWorks.Models
{
    public class Pelicula
    {
        public string IdPelicula { get; set; } = null!;

        public string NombrePelicula { get; set; } = null!;

        public string Duracion { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public string? ImagenUrl { get; set; }

        public int IdDescripcion { get; set; }
        public string Usuario { get; set; } = null!;

    }
}
