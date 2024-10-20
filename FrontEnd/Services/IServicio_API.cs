using FrontEnd.Models;
using Microsoft.AspNetCore.Mvc;
using StreamWorks.Models;
using System.Threading.Tasks;

namespace StreamWorks.Services
{
    public interface IServicio_API
    {
        Task<List<Membresium>> ListaMembresia();
        Task<ResultadoRUsuario> Guardar(Usuario usuario);
        Task<ResultadoLogin> IniciarSesion(Credenciales credenciales);
        Task<List<Pelicula>> ListaPelicula(string token);

        Task<Pelicula> ObtenerPelicula(string token, string idPelicula);

        Task<List<Serie>> ListaSerie(string token);

        Task<PeliculaSerieViewModel> ObtenerSeriesYPeliculas(string token);

        Task<Serie> ObtenerSerie(string token, string idSerie);

        Task<Capitulo> ObtenerCapitulo(string token, string idCapitulo);

        Task<List<Perfil>> ListaPerfiles(string token,string idUsuario);

        Task<ResultadoRPerfil> GuardarPerfil(Perfil perfil, string token);

        Task<ResultadoOMembresia> ObtenerMembresia(string token, string idUsuario);

    }
}
