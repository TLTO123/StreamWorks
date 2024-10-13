using FrontEnd.Models;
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
    }
}
