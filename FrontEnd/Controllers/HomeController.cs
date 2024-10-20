using Microsoft.AspNetCore.Mvc;
using StreamWorks.Models;
using StreamWorks.Services;
using System.Diagnostics;
using System.Dynamic;

namespace StreamWorks.Controllers
{
    public class HomeController : Controller
    {
        private IServicio_API _servicioApi;
        private IWebHostEnvironment _Environment;

        public HomeController(IServicio_API servicioapi, IWebHostEnvironment environment)
        {
            _servicioApi = servicioapi;
            _Environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("token") == "")
            {
                return RedirectToAction("Login", "Access");
            }
            else
            {
                PeliculaSerieViewModel viewModel = new PeliculaSerieViewModel();



                List<Serie> listaSeries = await _servicioApi.ListaSerie(HttpContext.Session.GetString("token")!);


                List<Pelicula> listaPeliculas = await _servicioApi.ListaPelicula(HttpContext.Session.GetString("token")!);


                viewModel.ListaSerie = listaSeries;
                viewModel.ListaPelicula = listaPeliculas;
                viewModel.Usuario = HttpContext.Session.GetString("username")!;
                return View(viewModel);
            }
        }

        public async Task<IActionResult> Pelicula(string idPelicula)
        {
            if (HttpContext.Session.GetString("token") == "")
            {
                return RedirectToAction("Login", "Access");
            }
            else
            {
                // Llamamos al método para obtener una sola película
                Pelicula pelicula = await _servicioApi.ObtenerPelicula(HttpContext.Session.GetString("token")!, idPelicula);

                // Verificamos si la película fue encontrada
                if (pelicula == null)
                {
                    return NotFound("Película no encontrada");
                }


                pelicula.Usuario = HttpContext.Session.GetString("username")!;
                // Devolvemos la vista con la película obtenida
                return View(pelicula);
            }
        }

        public async Task<IActionResult> VerCapitulo(string idCapitulo)
        {
            if (HttpContext.Session.GetString("token") == "")
            {
                return RedirectToAction("Login", "Access");
            }
            else
            {
                // Llamamos al método para obtener un solo capítulo
                Capitulo capitulo = await _servicioApi.ObtenerCapitulo(HttpContext.Session.GetString("token")!, idCapitulo);

                // Verificamos si el capítulo fue encontrado
                if (capitulo == null)
                {
                    return NotFound("Capítulo no encontrado");
                }

                capitulo.Usuario = HttpContext.Session.GetString("username")!;
                // Devolvemos la vista con el capítulo obtenido
                return View(capitulo);
            }
        }


        public async Task<IActionResult> VerPelicula(string idPelicula)
        {
            if (HttpContext.Session.GetString("token") == "")
            {
                return RedirectToAction("Login", "Access");
            }
            else
            {
                // Llamamos al método para obtener una sola película
                Pelicula pelicula = await _servicioApi.ObtenerPelicula(HttpContext.Session.GetString("token")!, idPelicula);

                // Verificamos si la película fue encontrada
                if (pelicula == null)
                {
                    return NotFound("Película no encontrada");
                }


                pelicula.Usuario = HttpContext.Session.GetString("username")!;
                // Devolvemos la vista con la película obtenida
                return View(pelicula);
            }
        }

        public async Task<IActionResult> Serie(string idSerie)
        {
            if (HttpContext.Session.GetString("token") == "")
            {
                return RedirectToAction("Login", "Access");
            }
            else
            {
                // Llamamos al método para obtener una sola serie
                Serie serie = await _servicioApi.ObtenerSerie(HttpContext.Session.GetString("token")!, idSerie);

                // Verificamos si la serie fue encontrada
                if (serie == null)
                {
                    return NotFound("Serie no encontrada");
                }

                serie.Usuario = HttpContext.Session.GetString("username")!;

                // Devolvemos la vista con la serie obtenida
                return View(serie);
            }
        }

        public async Task<IActionResult> VerSerie(string idSerie)
        {
            if (HttpContext.Session.GetString("token") == "")
            {
                return RedirectToAction("Login", "Access");
            }
            else
            {
                // Llamamos al método para obtener una sola serie
                Serie serie = await _servicioApi.ObtenerSerie(HttpContext.Session.GetString("token")!, idSerie);

                // Verificamos si la serie fue encontrada
                if (serie == null)
                {
                    return NotFound("Serie no encontrada");
                }

                serie.Usuario = HttpContext.Session.GetString("username")!;

                // Devolvemos la vista con la serie obtenida
                return View(serie);
            }
        }

        public ActionResult CerrarSesion()
        {
            HttpContext.Session.SetString("token", "");
            return RedirectToAction("Login", "Access");

        }

        [HttpGet]
        public async Task<IActionResult> VerPerfiles()
        {
            ViewData["Perfiles"] = await _servicioApi.ListaPerfiles(HttpContext.Session.GetString("token")!, HttpContext.Session.GetString("userid")!);
            return View();
        }

         [HttpPost]
          public async Task<ActionResult> VerPerfiles(Perfil perfil, IFormFile image)
          {
              string? imagePath = null;
              if (image != null)
              {
                  var fileName = $"{Guid.NewGuid()}-{Path.GetFileName(image.FileName)}";
                  var filePath = Path.Combine(_Environment.WebRootPath, "images", fileName);

                  using (var stream = new FileStream(filePath, FileMode.Create))
                  {
                      await image.CopyToAsync(stream);
                  }

                  imagePath = Path.Combine("images", fileName);
              }
              perfil.IdUsuario = HttpContext.Session.GetString("userid")!;
              ResultadoRPerfil resultado = new ResultadoRPerfil();
              resultado = await _servicioApi.GuardarPerfil(perfil, HttpContext.Session.GetString("token")!);
              if (resultado.Respuesta)
              {
                  TempData["Mensaje"] = resultado.Mensaje;
                  return RedirectToAction("VerPerfiles");
              }
              else
              {
                  TempData["Mensaje"] = resultado.Mensaje;
                return RedirectToAction("VerPerfiles");
              }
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
