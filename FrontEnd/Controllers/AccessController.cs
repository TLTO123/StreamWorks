using FrontEnd.Models;
using Microsoft.AspNetCore.Mvc;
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
        public ActionResult RegistroUsuario(string IdMembresia)
        {
            Usuario usuario = new Usuario();
            usuario.IdMembresia = IdMembresia;
            return View();
        }

        public async Task<IActionResult> EligePlan()
        {
            List<Membresium> lista = await _servicioApi.ListaMembresia();
            return View(lista);
        }

        [HttpPost]
        public async Task<IActionResult> RegistroUsuario(Usuario usuario)
        {
            ResultadoRUsuario resultado = new ResultadoRUsuario();
            resultado = await _servicioApi.Guardar(usuario);
            if (resultado.Respuesta)
            {
                TempData["Mensaje"] = resultado.Mensaje;
                return RedirectToAction("Login");
            }
            else
            {
                TempData["Mensaje"] = resultado.Mensaje;
                return View();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
