using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StreamWorks.Models;
using StreamWorks.Services;
using System.Diagnostics;

namespace StreamWorks.Controllers
{
    public class AccessController : Controller
    {
        private IServicio_API _servicioApi;

        public AccessController(IServicio_API servicioapi)
        {
            _servicioApi = servicioapi;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegistroUsuario()
        {
            return View();
        }

        public async Task<IActionResult> EligePlan()
        {
            
            List<Membresium> lista = await _servicioApi.ListaMembresia();
            return View(lista);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarUsuario(Usuario usuario)
        {
            bool respuesta;
            respuesta = await _servicioApi.Guardar(usuario);
            if (respuesta)
            {
                return RedirectToAction("Login");
            }
            else
            {
                return NoContent();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
