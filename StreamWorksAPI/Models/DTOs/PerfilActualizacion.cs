namespace StreamWorksAPI.Models.DTOs
{
    public class PerfilActualizacion
    {
        public string IdPerfil { get; set; } = null!;

        public string NombrePerfil { get; set; } = null!;

        public string Foto { get; set; } = null!;

        public string IdUsuario { get; set; } = null!;

        public int Estado { get; set; }
    }
}
