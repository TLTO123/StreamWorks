using Microsoft.AspNetCore.Mvc;
using StreamWorks.Models;
using StreamWorks.Services;
using System.Diagnostics;

namespace StreamWorks.Controllers
{
    public class HomeController : Controller
    {
        private IServicio_API _servicioApi;


        public HomeController(IServicio_API servicioapi)
        {
            _servicioApi = servicioapi;
        }

        public async Task<IActionResult> Index()
        {
            List<Pelicula> lista = await _servicioApi.ListaPelicula(HttpContext.Session.GetString("token")!);
            return View(lista);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
