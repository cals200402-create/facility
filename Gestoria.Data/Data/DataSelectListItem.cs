using System;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gestoria.Data.Repository;

namespace Gestoria.Data.Data;

public static class DataSelectListItem
{
	private static readonly GeneralRepository<dynamic> _dSelItem = new GeneralRepository<object>();

	public static DataTable fDGInmueblesByUsuario(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", periodo);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Pagada_In", Pagada);
		dParams.Add("Opcion_In", Opcion);
		try
		{
			return _dSelItem.GetDataTable("fact_detalle_Get_Inmueble", dParams);
		}
		catch (Exception)
		{
			return new DataTable();
		}
	}

	public static async Task<DataTable> FDGInmueblesByUsuarioAsync(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", periodo);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Pagada_In", Pagada);
		dParams.Add("Opcion_In", Opcion);
		try
		{
			return await _dSelItem.GetDataTableAsync("fact_detalle_Get_Inmueble", dParams);
		}
		catch (Exception)
		{
			return new DataTable();
		}
	}

	public static DataTable fDGClasificacionByUsuario(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", periodo);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Pagada_In", Pagada);
		dParams.Add("Opcion_In", Opcion);
		try
		{
			return _dSelItem.GetDataTable("fact_detalle_Get_Clasificacion", dParams);
		}
		catch (Exception)
		{
			return new DataTable();
		}
	}

	public static DataTable fDGClasificacionTransferenciaByUsuario(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", periodo);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Pagada_In", Pagada);
		dParams.Add("Opcion_In", Opcion);
		try
		{
			return _dSelItem.GetDataTable("fact_detalle_Get_Clasificacion_Transferencia", dParams);
		}
		catch (Exception)
		{
			return new DataTable();
		}
	}

	public static DataTable CgTramites()
	{
		try
		{
			return _dSelItem.GetDataTable("CgTramitesGet");
		}
		catch (Exception)
		{
			return new DataTable();
		}
	}

	public static DataTable InmueblesByUsuario(int IdCartera, int IdUsuario)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		try
		{
			return _dSelItem.GetDataTable("inmueblesGetByUsuario", dParams);
		}
		catch (Exception)
		{
			return new DataTable();
		}
	}

	public static DataTable InmuebleGetEstados(int IdUsuario)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdUsuario_In", IdUsuario);
		try
		{
			return _dSelItem.GetDataTable("inmuebleGetEstados", dParams);
		}
		catch (Exception)
		{
			return new DataTable();
		}
	}
}
