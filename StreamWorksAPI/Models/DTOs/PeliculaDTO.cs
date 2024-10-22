namespace StreamWorks.Models.DTOs
{
    public class PeliculaDTO
    {
        public string IdPelicula { get; set; } = null!;

        public string NombrePelicula { get; set; } = null!;

        public string Duracion { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public string? ImagenUrl { get; set; }

        public int? idDescripcion { get; set; }
    }
}
