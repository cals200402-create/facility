using Microsoft.AspNetCore.Mvc;

namespace WebGestoriaCore.Controllers
{
    public class InicioController : Controller
    {
        // Esta acción carga la pantalla de bienvenida con la imagen de los edificios
        public IActionResult Index() => View();
    }
}