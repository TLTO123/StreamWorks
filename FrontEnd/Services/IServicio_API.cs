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

        Task<List<UsuarioLeer>> ListaUsuario(string token);

        Task<Pelicula> ObtenerPelicula(string token, string idPelicula);

        Task<List<Serie>> ListaSerie(string token);

        Task<List<HistorialRegistro>> listaHistorial(string token, string codigoPerfil);

        Task<ResultadoObtenerPerfil> ObtenerPerfil(string token);

        Task<PeliculaSerieViewModel> ObtenerSeriesYPeliculas(string token);

        Task<Serie> ObtenerSerie(string token, string idSerie);

        Task<Capitulo> ObtenerCapitulo(string token, string idCapitulo);

        Task<List<Perfil>> ListaPerfiles(string token,string idUsuario);

        Task<ResultadoRPerfil> GuardarPerfil(Perfil perfil, string token);

        Task<ResultadoRPerfil> ActualizarPerfil(Perfil perfil ,string token);

        Task<ResultadoRUsuario> GuardarUsuario(Usuario usuario, string token);

        Task<ResultadoRUsuario> ActualizarUsuario(string token, Usuario usuario);

        Task<Usuario> ObtenerUsuario(string token, string idUsuario);

        Task<ResultadoHistorial> GuardarHistorial(string token, Historial historial);
        Task<ResultadoOMembresia> ObtenerMembresia(string token, string idUsuario);
    }
}
