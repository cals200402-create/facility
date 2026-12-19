using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gestoria.Data.Data;

namespace Gestoria.Data.Service;

public class MenuService
{
	public List<Menu> ObtenerMenuUsuario(int idUsuario)
	{
		List<Menu> menus = DataMenu.ObtenerMenuUsr(idUsuario);
		List<Menu> menuPrincipal = menus.Where((Menu m) => !m.IdPadre.HasValue).ToList();
		foreach (Menu menu in menuPrincipal)
		{
			menu.Submenus = menus.Where((Menu m) => m.IdPadre == menu.IdMenu).ToList();
		}
		return menuPrincipal;
	}

	public async Task<List<Menu>> ObtenerMenuUsrAsync(int idUsuario)
	{
		List<Menu> menus = await DataMenu.ObtenerMenuUsrAsync(idUsuario);
		List<Menu> menuPrincipal = menus.Where((Menu m) => !m.IdPadre.HasValue).ToList();
		foreach (Menu menu in menuPrincipal)
		{
			menu.Submenus = menus.Where((Menu m) => m.IdPadre == menu.IdMenu).ToList();
		}
		return menuPrincipal;
	}
}
