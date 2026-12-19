using Gestoria.Data.Data;
using Gestoria.Data.Service;
using Gestoria.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebGestoriaCore.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuService sMenu;

        public MenuController(MenuService menuService)
        {
            sMenu = menuService;
        }
        [HttpGet]
        // GET: MenuController
        public async Task<IActionResult> ObtenerMenu()
        {
            int idUsuario = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var menus = await sMenu.ObtenerMenuUsrAsync(idUsuario);
            return PartialView("_MenuPartial", menus);
        }
    }
}
