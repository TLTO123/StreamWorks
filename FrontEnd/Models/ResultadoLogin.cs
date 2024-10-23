namespace StreamWorks.Models
{
    public class ResultadoLogin
    {
        public string Token { get; set; } = null!;
        public string Mensaje { get; set; } = null!;

        public string Usuario { get; set; } = null!;

        public string IdUsuario { get; set;} = null!;

        public int idTipoUsuario { get; set; }
    }
}
