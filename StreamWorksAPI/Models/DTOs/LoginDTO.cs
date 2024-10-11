namespace StreamWorks.Models.DTOs
{
    public class LoginDTO
    {
        public string Usuario { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Clave { get; set; } = null!;
    }
}
