using Microsoft.AspNetCore.Mvc;
using StreamWorks.Models;
using StreamWorks.Services;

namespace FrontEnd.Controllers
{
    public class AdminController : Controller
    {
        private IServicio_API _servicioApi;

        public AdminController(IServicio_API servicioApi)
        {
            _servicioApi = servicioApi;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("token") == "")
            {
                return RedirectToAction("Login", "Access");
            }
            else
            {
                ResultadoLeerUsuario r = new ResultadoLeerUsuario();
                List<UsuarioLeer> lista = await _servicioApi.ListaUsuario(HttpContext.Session.GetString("token")!);
                r.ListaUsuarios = lista;
                return View(r);
            }  
        }

        public IActionResult FormularioUsuario()
        {
            return View();
        }
    }
}
