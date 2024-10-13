using FrontEnd.Models;
using StreamWorks.Models;

namespace StreamWorks.Services
{
    public interface IServicio_API
    {
        Task<List<Membresium>> ListaMembresia();
        Task<ResultadoRUsuario> Guardar(Usuario usuario);
    }
}
