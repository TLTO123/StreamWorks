using FrontEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Common;
using StreamWorks.Models;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;


namespace StreamWorks.Services
{
    public class Servicio_API : IServicio_API
    {
        private static string _baseURL = null!;

        public Servicio_API()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            _baseURL = builder.GetSection("ApiSettings:baseURL").Value!;
        }

        public async Task<List<Membresium>> ListaMembresia()
        {
            List<Membresium> listaMembresia = new List<Membresium>();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            var response = await cliente.GetAsync("api/Acceso/Membresias");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoMembresia>(json_respuesta)!;
                listaMembresia = resultado.ListaMembresia;
            }

            return listaMembresia;
        }

        public async Task<ResultadoRUsuario> Guardar(Usuario usuario)
        {
            ResultadoRUsuario resultadoR = new ResultadoRUsuario();
            resultadoR.Respuesta = false;
            resultadoR.Mensaje = "Ocurrió un error en el servidor";
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            var content = new StringContent(JsonConvert.SerializeObject(usuario), Encoding.UTF8, "application/json");
            var response = await cliente.PostAsync("api/Acceso/Registrarse/", content);
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoRUsuario>(json_respuesta)!;
                resultadoR.Respuesta = resultado.Respuesta;
                resultadoR.Mensaje = resultado.Mensaje;
            }
            return resultadoR;
        }

        


        public async Task<ResultadoLogin> IniciarSesion(Credenciales credenciales)
        {
            ResultadoLogin resultadoL = new ResultadoLogin();
            resultadoL.Mensaje = "Ocurrió un error en el servidor";
            resultadoL.Token = "";
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            var content = new StringContent(JsonConvert.SerializeObject(credenciales), Encoding.UTF8, "application/json");
            var response = await cliente.PostAsync("api/Acceso/Login/", content);
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoLogin>(json_respuesta)!;
                resultadoL.Mensaje = resultado.Mensaje;
                resultadoL.Token = resultado.Token;
                resultadoL.Usuario = resultado.Usuario;
                resultadoL.IdUsuario = resultado.IdUsuario;
                resultadoL.idTipoUsuario = resultado.idTipoUsuario;
            }
            return resultadoL;
        }

        public async Task<List<Pelicula>> ListaPelicula(string token)
        {
            List<Pelicula> listaPelicula = new List<Pelicula>();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await cliente.GetAsync("api/Pelicula/Lista");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoPelicula>(json_respuesta)!;
                listaPelicula = resultado.ListaPelicula;
            }

            return listaPelicula;
        }

        public async Task<List<Perfil>> ListaPerfiles(string token, string idUsuario)
        {
            List<Perfil> listaPerfil = new List<Perfil>();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await cliente.GetAsync($"api/Perfil/Lista/{idUsuario}");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoPerfil>(json_respuesta)!;
                listaPerfil = resultado.ListaPerfiles;
            }

            return listaPerfil;
        }

        public async Task<Pelicula> ObtenerPelicula(string token, string idPelicula)
        {
            Pelicula pelicula = null;
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Cambia la URL para incluir el ID de la película
            var response = await cliente.GetAsync($"api/Pelicula/ObtenerPelicula/{idPelicula}");

            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                pelicula = JsonConvert.DeserializeObject<Pelicula>(json_respuesta)!; // Deserializa un solo objeto Pelicula
            }

            return pelicula;
        }

        public async Task<Capitulo> ObtenerCapitulo(string token, string idCapitulo)
        {
            Capitulo capitulo = null;
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Cambia la URL para incluir el ID del capítulo
            var response = await cliente.GetAsync($"api/Capitulo/ObtenerCapitulo/{idCapitulo}");

            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                capitulo = JsonConvert.DeserializeObject<Capitulo>(json_respuesta)!; // Deserializa un solo objeto Capitulo
            }

            return capitulo;
        }


        public async Task<Serie> ObtenerSerie(string token, string idSerie)
        {
            Serie serie = new Serie();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await cliente.GetAsync($"api/Serie/ObtenerSerie/{idSerie}");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                serie = JsonConvert.DeserializeObject<Serie>(json_respuesta)!;
            }
            return serie;
        }

        public async Task<Usuario> ObtenerUsuario(string token, string idUsuario)
        {
            Usuario usuario = null;
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Cambia la URL para incluir el ID del usuario
            var response = await cliente.GetAsync($"api/Acceso/ObtenerUsuario/{idUsuario}");

            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                usuario = JsonConvert.DeserializeObject<Usuario>(json_respuesta); // Deserializa un solo objeto Usuario
            }

            return usuario;
        }


        public async Task<List<Serie>> ListaSerie(string token)
        {
            List<Serie> listaSerie = new List<Serie>();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await cliente.GetAsync("api/Serie/ListaSerie");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoSerie>(json_respuesta)!;
                listaSerie = resultado.ListaSerie;
            }

            return listaSerie;
        }

        public async Task<PeliculaSerieViewModel> ObtenerSeriesYPeliculas(string token)
        {
            PeliculaSerieViewModel viewModel = new PeliculaSerieViewModel();

            // Cliente HTTP
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // ----- OBTENER SERIES -----
            var responseSeries = await cliente.GetAsync("api/Serie/ListaSerie");
            if (responseSeries.IsSuccessStatusCode)
            {
                var jsonRespuestaSeries = await responseSeries.Content.ReadAsStringAsync();
                var resultadoSeries = JsonConvert.DeserializeObject<ResultadoSerie>(jsonRespuestaSeries)!;
                viewModel.ListaSerie = resultadoSeries.ListaSerie;
            }

            // ----- OBTENER PELÍCULAS -----
            var responsePeliculas = await cliente.GetAsync("api/Pelicula/ListaPelicula");
            if (responsePeliculas.IsSuccessStatusCode)
            {
                var jsonRespuestaPeliculas = await responsePeliculas.Content.ReadAsStringAsync();
                var resultadoPeliculas = JsonConvert.DeserializeObject<ResultadoPelicula>(jsonRespuestaPeliculas)!;
                viewModel.ListaPelicula = resultadoPeliculas.ListaPelicula;
            }

            return viewModel;
        }

        public async Task<ResultadoRPerfil> GuardarPerfil(Perfil perfil, string token)
        {
            ResultadoRPerfil resultadoR = new ResultadoRPerfil();
            resultadoR.Respuesta = false;
            resultadoR.Mensaje = "Ocurrió un error en el servidor";
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",token);
            var content = new StringContent(JsonConvert.SerializeObject(perfil), Encoding.UTF8, "application/json");
            var response = await cliente.PostAsync("api/Perfil/RPerfil/", content);
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoRPerfil>(json_respuesta)!;
                resultadoR.Respuesta = resultado.Respuesta;
                resultadoR.Mensaje = resultado.Mensaje;
            }
            return resultadoR;
        }

        public async Task<ResultadoRPerfil> ActualizarPerfil(Perfil perfil, string token)
        {
            ResultadoRPerfil resultadoR = new ResultadoRPerfil();
            resultadoR.Respuesta = false;
            resultadoR.Mensaje = "Ocurrió un error en el servidor";
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var content = new StringContent(JsonConvert.SerializeObject(perfil), Encoding.UTF8, "application/json");
            var response = await cliente.PostAsync("api/Perfil/APerfil/", content);
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoRPerfil>(json_respuesta)!;
                resultadoR.Respuesta = resultado.Respuesta;
                resultadoR.Mensaje = resultado.Mensaje;
            }
            return resultadoR;
        }

        public async Task<ResultadoObtenerPerfil> ObtenerPerfil(string token)
        {
            ResultadoObtenerPerfil op = new ResultadoObtenerPerfil();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await cliente.GetAsync("api/Perfil/PerfilActivo");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoObtenerPerfil>(json_respuesta)!;
                op.Perfil = resultado.Perfil;
            }

            return op;
        }

        public async Task<ResultadoRUsuario> GuardarUsuario(Usuario usuario, string token)
        {
            ResultadoRUsuario resultadoR = new ResultadoRUsuario();
            resultadoR.Respuesta = false;
            resultadoR.Mensaje = "Ocurrió un error en el servidor";

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(JsonConvert.SerializeObject(usuario), Encoding.UTF8, "application/json");
            var response = await cliente.PutAsync("api/Acceso/ActualizarUsuario", content);  // Cambia la ruta al endpoint adecuado

            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoRUsuario>(json_respuesta)!;
                resultadoR.Respuesta = resultado.Respuesta;
                resultadoR.Mensaje = resultado.Mensaje;
            }

            return resultadoR;
        }





        /*
        public async Task<Usuario> ActualizarUsuario(string token, Usuario usuario)
        {
            var cliente = new HttpClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var jsonContent = new StringContent(JsonConvert.SerializeObject(usuario), Encoding.UTF8, "application/json");
            var response = await cliente.PutAsync("/api/Acceso/ActualizarUsuario", jsonContent);

            // Suponiendo que el contenido del response es el usuario actualizado
            if (response.IsSuccessStatusCode)
            {
                var jsonRespuesta = await response.Content.ReadAsStringAsync();
                var usuarioActualizado = JsonConvert.DeserializeObject<Usuario>(jsonRespuesta);
                return usuarioActualizado;
            }

            throw new Exception("Error al actualizar el usuario");
        }*/

        public async Task<ResultadoRUsuario> ActualizarUsuario(string token, Usuario usuario)
        {
            ResultadoRUsuario resultadoR = new ResultadoRUsuario();
            resultadoR.Respuesta = false; // Inicializamos por defecto
            resultadoR.Mensaje = "Ocurrió un error en el servidor"; // Mensaje por defecto

            try
            {
                // Creación del HttpClient con BaseAddress
                var cliente = new HttpClient();
                cliente.BaseAddress = new Uri(_baseURL!);  // _baseURL debe ser la dirección base de tu API
                cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token); // Autorización

                // Serializamos el objeto Usuario en JSON
                var content = new StringContent(JsonConvert.SerializeObject(usuario), Encoding.UTF8, "application/json");

                // Realizamos la solicitud PUT al endpoint de ActualizarUsuario
                var response = await cliente.PutAsync("api/Acceso/ActualizarUsuario", content);  // Cambia la ruta según tu API

                // Verificamos si la respuesta fue exitosa
                if (response.IsSuccessStatusCode)
                {
                    var json_respuesta = await response.Content.ReadAsStringAsync();  // Leer respuesta como string JSON
                    var resultado = JsonConvert.DeserializeObject<ResultadoRUsuario>(json_respuesta);  // Deserializar JSON en objeto de tipo ResultadoRUsuario

                    // Asignamos los valores del resultado
                    resultadoR.Respuesta = resultado.Respuesta;
                    resultadoR.Mensaje = resultado.Mensaje;
                }
            }
            catch (Exception ex)
            {
                // En caso de excepción, capturamos el error
                Debug.WriteLine("Error al actualizar usuario: " + ex.Message);
                resultadoR.Mensaje = "Error al procesar la solicitud: " + ex.Message;
            }

            return resultadoR;  // Devolvemos el resultado
        }

        public async Task<ResultadoHistorial> GuardarHistorial(string token, Historial historial)
        {
            ResultadoHistorial resultadoR = new ResultadoHistorial();
            resultadoR.Respuesta = false;
            resultadoR.Mensaje = "Ocurrió un error en el servidor";

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(JsonConvert.SerializeObject(historial), Encoding.UTF8, "application/json");
            var response = await cliente.PostAsync("api/Historial/RegistrarHistorial/", content);
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoRUsuario>(json_respuesta)!;
                resultadoR.Respuesta = resultado.Respuesta;
                resultadoR.Mensaje = resultado.Mensaje;
            }

            return resultadoR;
        }

        public async Task<ResultadoOMembresia> ObtenerMembresia(string token, string idUsuario)
        {
            ResultadoOMembresia r = new ResultadoOMembresia();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await cliente.GetAsync($"api/Perfil/ObtenerMembresia/{idUsuario}");
            if (response.IsSuccessStatusCode)
            {
                var jsonRespuesta = await response.Content.ReadAsStringAsync();
                var resultadoPeliculas = JsonConvert.DeserializeObject<ResultadoOMembresia>(jsonRespuesta)!;
                r.idMembresia = resultadoPeliculas.idMembresia;
            }

            return r;
        }

        public async Task<List<HistorialRegistro>> listaHistorial(string token, string codigoPerfil)
        {

            List<HistorialRegistro> lista = new List<HistorialRegistro>();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await cliente.GetAsync($"api/Historial/ObtenerHistorial/{codigoPerfil}");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<HistorialRegistroR>(json_respuesta)!;
                lista = resultado.lista;
            }

            return lista;
        }

     //CRUD Usuarios
       public async Task<List<UsuarioLeer>> ListaUsuario(string token)
        {
            List<UsuarioLeer> lista = new List<UsuarioLeer>();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await cliente.GetAsync("api/Usuario/ListaUsuarios");
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                var resultado = JsonConvert.DeserializeObject<ResultadoLeerUsuario>(json_respuesta)!;
                lista = resultado.ListaUsuarios;
            }
            return lista;
        }
    }
}
