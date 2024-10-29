using StreamWorks.Models.DTOs;
using StreamWorksAPI.Models.DTOs;

namespace StreamWorksAPI.Controllers
{
    public class ResultadoUsuario
    {
        public List<UsuarioDTOLeer> Usuarios { get; set; } = null!;
    }
}
