using StreamWorks.Models;

namespace StreamWorks.Services
{
    public interface IServicio_API
    {
        Task<List<Membresium>> ListaMembresia();
        Task<bool> Guardar(Usuario usuario);
    }
}
