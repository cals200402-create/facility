using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestoria.Data.Data;
using Microsoft.AspNetCore.Mvc;

namespace WebGestoriaCore.ViewComponents;

public class MenuViewComponent : ViewComponent
{
	public async Task<IViewComponentResult> InvokeAsync()
	{
		try
		{
			int idUsuario = int.Parse(base.HttpContext.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "0");
			if (idUsuario == 0)
			{
				return Content("");
			}
			List<Menu> menus = await DataMenu.ObtenerMenuUsrAsync(idUsuario);
			List<Menu> menuPrincipal = menus.Where((Menu m) => !m.IdPadre.HasValue).ToList();
			foreach (Menu menu in menuPrincipal)
			{
				menu.Submenus = menus.Where((Menu m) => m.IdPadre == menu.IdMenu).ToList();
			}
			return View(menuPrincipal);
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error en MenuViewComponent: " + ex.Message);
			return Content("");
		}
	}
}
