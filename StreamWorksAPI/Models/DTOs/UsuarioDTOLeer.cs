namespace StreamWorksAPI.Models.DTOs
{
    public class UsuarioDTOLeer
    {
        public string IdUsuario { get; set; } = null!;

        public string NombreUsuario { get; set; } = null!;

        public string Nombres { get; set; } = null!;

        public string Apellidos { get; set; } = null!;

        public string Correo { get; set; } = null!;

        public DateTime FechaNacimiento { get; set; }
        public string IdMembresia { get; set; } = null!;
    }
}
