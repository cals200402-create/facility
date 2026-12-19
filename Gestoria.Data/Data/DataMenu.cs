using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Gestoria.Data.Repository;

namespace Gestoria.Data.Data;

public static class DataMenu
{
	private static readonly GeneralRepository<Menu> _dMenu = new GeneralRepository<Menu>();

	public static List<Menu> ObtenerMenuUsr(int IdUsuario)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("p_IdUsuario", IdUsuario);
		return _dMenu.GetList("SPS_UsuarioMenu", dParams);
	}

	public static async Task<List<Menu>> ObtenerMenuUsrAsync(int IdUsuario)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("p_IdUsuario", IdUsuario);
		return await _dMenu.GetListAsync("SPS_UsuarioMenu", dParams);
	}
}
