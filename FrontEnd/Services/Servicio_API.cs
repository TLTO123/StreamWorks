using Newtonsoft.Json;
using StreamWorks.Models;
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
    }
}
