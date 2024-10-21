namespace StreamWorks.Models.DTOs
{
    public class UsuarioDTO
    {

        public string IdUsuario { get; set; } = null!;

        public string NombreUsuario { get; set; } = null!;

        public string Nombres { get; set; } = null!;

        public string Apellidos { get; set; } = null!;

        public string Correo { get; set; } = null!;

        public DateTime FechaNacimiento { get; set; }

        public string Clave { get; set; } = null!;

        public string IdMembresia { get; set; } = null!;

    }
}
