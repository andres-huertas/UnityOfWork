using Aplicacion.DTO;
using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;
using WebTestUI.Models;

namespace WebTestUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUbicacionService _ubicacionService;
        public HomeController(ILogger<HomeController> logger, IUbicacionService ubicacionService)
        {
            _logger = logger;
            _ubicacionService = ubicacionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Pais()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Pais(UbicacionDto nome, CancellationToken cancellationToken)
        {
            await _ubicacionService.RegistrarTodo(nome, cancellationToken);
            return RedirectToAction("Pais");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
