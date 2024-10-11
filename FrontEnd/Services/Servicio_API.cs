using Newtonsoft.Json;
using StreamWorks.Models;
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
                var resultado = JsonConvert.DeserializeObject<ResultadoApi>(json_respuesta)!;
                listaMembresia = resultado.ListaMembresia;
            }

            return listaMembresia;
        }

        public async Task<bool> Guardar(Usuario usuario)
        {
            bool respuesta = false;
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseURL!);
            var content = new StringContent(JsonConvert.SerializeObject(usuario), Encoding.UTF8, "application/json");
            var response = await cliente.PostAsync("api/Acceso/Registrarse/", content);

            if (response.IsSuccessStatusCode)
            {
                respuesta = true;
            }

            return respuesta;
        }


    }
}
