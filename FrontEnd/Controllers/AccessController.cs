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
            usuario.IdUsuario = "Z";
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

        [HttpPost]
        public async Task<IActionResult> Login(Credenciales credenciales)
        {
            ResultadoLogin resultado = new ResultadoLogin();
            resultado = await _servicioApi.IniciarSesion(credenciales);
            if (resultado.Token!="")
            {
                TempData["Mensaje"] = resultado.Mensaje;
                // Se guarda el token,el nombre y id de usuario en una variable de sesión
                HttpContext.Session.SetString("token", resultado.Token);
                HttpContext.Session.SetString("username", resultado.Usuario);
                HttpContext.Session.SetString("userid", resultado.IdUsuario);
                HttpContext.Session.SetString("idTipoUsuario", resultado.idTipoUsuario.ToString());
                if (HttpContext.Session.GetString("idTipoUsuario")=="2")
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    return RedirectToAction("Index", "Admin");
                }
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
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
