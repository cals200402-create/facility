using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Gestoria.Data.Repository;
using Gestoria.Model;

namespace Gestoria.Data.Data;

public static class DataCapturaComprobante
{
	private static readonly GeneralRepository<FactDetalleGrl> _dFactDG = new GeneralRepository<FactDetalleGrl>();

	public static List<FactDetalleGrl> GetFactDetalleGrl(long IdFactDetalle, long IdInmueble, int Periodo, int opcion, int IdCartera, int IdUsuario)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactDetalle_In", IdFactDetalle);
		dParams.Add("IdInmueble_In", IdInmueble);
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("Opcion_In", opcion);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		return _dFactDG.GetList("fact_detalle_Get", dParams);
	}

	public static FactDetalleGrl GetFactDetalleGrl_(long IdFactDetalle, long IdInmueble, int Periodo, int opcion, int IdCartera, int IdUsuario)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactDetalle_In", IdFactDetalle);
		dParams.Add("IdInmueble_In", IdInmueble);
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("Opcion_In", opcion);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		return _dFactDG.GetSingle("fact_detalle_Get", dParams);
	}

	public static List<FactDetalleGrl> GetFactDetalleByInmueble(int Periodo, long IdInmueble, int IdCartera, int IdUsuario, int Pagada, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("IdInmueble_In", IdInmueble);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Pagada_In", Pagada);
		dParams.Add("Opcion_In", Opcion);
		return _dFactDG.GetList("fact_detalle_Get_By_Inmueble", dParams);
	}

	public static List<FactDetalleGrl> GetFactDetalleGrlFechaPago(long IdFactDetalle, long IdInmueble, int Periodo, int opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactDetalle_In", IdFactDetalle);
		dParams.Add("IdInmueble_In", IdInmueble);
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("Opcion_In", opcion);
		return _dFactDG.GetList("fact_detalle_Get_Pagada_FechaPago", dParams);
	}

	public static FactDetalleGrl GetFactDetalleGrlFechaPago_(long IdFactDetalle, long IdInmueble, int Periodo, int opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactDetalle_In", IdFactDetalle);
		dParams.Add("IdInmueble_In", IdInmueble);
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("Opcion_In", opcion);
		return _dFactDG.GetSingle("fact_detalle_Get_Pagada_FechaPago", dParams);
	}

	public static List<FactDetalleGrl> GetFactDetalleByClasificacion(int Periodo, string Clasificacion, int IdCartera, int IdUsuario, int Pagada, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("ClasificacionGentera_In", Clasificacion);
		dParams.Add("ClasificacionDylsa_In", Clasificacion);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Pagada_In", Pagada);
		dParams.Add("Opcion_In", Opcion);
		return _dFactDG.GetList("fact_detalle_Get_By_Clasificacion", dParams);
	}

	public static List<FactDetalleGrl> GetFactDetalleByClasificacionTransferencia(int Periodo, string Clasificacion, int IdCartera, int IdUsuario, int Pagada, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("ClasificacionGentera_In", Clasificacion);
		dParams.Add("ClasificacionDylsa_In", Clasificacion);
		dParams.Add("IdCartera_In", IdCartera);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Pagada_In", Pagada);
		dParams.Add("Opcion_In", Opcion);
		return _dFactDG.GetList("fact_detalle_Get_By_Clasificacion_Transferencia", dParams);
	}

	public static List<FactDetalleGrl> GetFactDetalleReporte(int Periodo, long IdInmueble, string estado, string Clasificacion, DateTime DateIni, DateTime DateFin, int Filtro, int IdUsuario, bool PeriodoTodo, int Opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("IdInmueble_In", IdInmueble);
		dParams.Add("estado_In", estado);
		dParams.Add("Clasificacion_In", Clasificacion);
		dParams.Add("PeriodoTodo_In", PeriodoTodo);
		dParams.Add("DateIni_In", DateIni);
		dParams.Add("DateFin_In", DateFin);
		dParams.Add("Filtro_In", Filtro);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Opcion_In", Opcion);
		return _dFactDG.GetList("fact_detalle_Get_Reporte", dParams);
	}

	public static DataTable GetReporteFacturacionMasiva(string Periodo, long IdGasto, int IdCartera, int IdInmueble, int Opcion, int IdUsuario)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("VPeriodo", Periodo);
		dParams.Add("VIdGasto", IdGasto);
		dParams.Add("VIdCartera", IdCartera);
		dParams.Add("VIdInmueble", IdInmueble);
		dParams.Add("VOpcion", Opcion);
		dParams.Add("IdUsuario_In", IdUsuario);
		return _dFactDG.GetDataTable("Get_ReporteFacturacionMasiva_SP", dParams);
	}

	public static DataTable GetFactDetalleReporteTable(int Periodo, long IdInmueble, string estado, string Clasificacion, DateTime DateIni, DateTime DateFin, int Filtro, int IdUsuario, bool PeriodoTodo, int Opcion, int IdCartera)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("Periodo_In", Periodo);
		dParams.Add("IdInmueble_In", IdInmueble);
		dParams.Add("estado_In", estado);
		dParams.Add("Clasificacion_In", Clasificacion);
		dParams.Add("PeriodoTodo_In", PeriodoTodo);
		dParams.Add("DateIni_In", DateIni);
		dParams.Add("DateFin_In", DateFin);
		dParams.Add("Filtro_In", Filtro);
		dParams.Add("IdUsuario_In", IdUsuario);
		dParams.Add("Opcion_In", Opcion);
		dParams.Add("IdCartera_In", IdCartera);
		return _dFactDG.GetDataTable("fact_detalle_Get_Reporte", dParams);
	}

	public static bool InsertFactDetalleGrl(FactDetalleGrl factDetalleGrl, int opcion)
	{
		factDetalleGrl = ValidaModel(factDetalleGrl);
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdInmueble_In", factDetalleGrl.IdInmueble);
		dParams.Add("Concepto_In", factDetalleGrl.Concepto);
		dParams.Add("NoFacturaComprobante_In", factDetalleGrl.NoFacturaComprobante);
		dParams.Add("ImporteDylsa_In", factDetalleGrl.ImporteDylsa);
		dParams.Add("IVAImporteDylsa_In", factDetalleGrl.IVAImporteDylsa);
		dParams.Add("ImporteGentera_In", factDetalleGrl.ImporteGentera);
		dParams.Add("IVAImporteGentera_In", factDetalleGrl.IVAImporteGentera);
		dParams.Add("ReembolsoDylsa_In", factDetalleGrl.ReembolsoDylsa);
		dParams.Add("ReembolsoGentera_In", factDetalleGrl.ReembolsoGentera);
		dParams.Add("Fecha_In", factDetalleGrl.Fecha);
		dParams.Add("Periodo_In", factDetalleGrl.Periodo);
		dParams.Add("AdicionalDylsa_In", factDetalleGrl.AdicionalDylsa);
		dParams.Add("AdicionalGentera_In", factDetalleGrl.AdicionalGentera);
		dParams.Add("ClasificacionDylsa_In", factDetalleGrl.ClasificacionDylsa);
		dParams.Add("ClasificacionGentera_In", factDetalleGrl.ClasificacionGentera);
		dParams.Add("IdCartera_In", factDetalleGrl.IdCartera);
		dParams.Add("Opcion_In", opcion);
		return _dFactDG.Execute("fact_detalle_Insert", dParams) > 0;
	}

	public static bool UpdateFactDetalleGrl(FactDetalleGrl factDetalleGrl, int opcion)
	{
		factDetalleGrl = ValidaModel(factDetalleGrl);
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactDetalle_In", factDetalleGrl.IdFactDetalle);
		dParams.Add("IdInmueble_In", factDetalleGrl.IdInmueble);
		dParams.Add("Concepto_In", factDetalleGrl.Concepto);
		dParams.Add("NoFacturaComprobante_In", factDetalleGrl.NoFacturaComprobante);
		dParams.Add("ImporteDylsa_In", factDetalleGrl.ImporteDylsa);
		dParams.Add("IVAImporteDylsa_In", factDetalleGrl.IVAImporteDylsa);
		dParams.Add("ImporteGentera_In", factDetalleGrl.ImporteGentera);
		dParams.Add("IVAImporteGentera_In", factDetalleGrl.IVAImporteGentera);
		dParams.Add("ReembolsoDylsa_In", factDetalleGrl.ReembolsoDylsa);
		dParams.Add("ReembolsoGentera_In", factDetalleGrl.ReembolsoGentera);
		dParams.Add("Fecha_In", factDetalleGrl.Fecha);
		dParams.Add("Periodo_In", factDetalleGrl.Periodo);
		dParams.Add("AdicionalDylsa_In", factDetalleGrl.AdicionalDylsa);
		dParams.Add("AdicionalGentera_In", factDetalleGrl.AdicionalGentera);
		dParams.Add("ClasificacionDylsa_In", factDetalleGrl.ClasificacionDylsa);
		dParams.Add("ClasificacionGentera_In", factDetalleGrl.ClasificacionGentera);
		dParams.Add("IdCartera_In", factDetalleGrl.IdCartera);
		dParams.Add("Opcion_In", opcion);
		return _dFactDG.Execute("fact_detalle_Update", dParams) > 0;
	}

	public static bool UpdateFactDetalleGrlTransferencia(long IdFactDetalle, int opcion, int PagadaDylsa)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactDetalle_In", IdFactDetalle);
		dParams.Add("Opcion_In", opcion);
		dParams.Add("PagadaDylsa_In", PagadaDylsa);
		return _dFactDG.Execute("fact_detalle_Update_Transferencia", dParams) > 0;
	}

	public static bool DeleteFactDetalleGrl(FactDetalleGrl factDetalleGrl, int opcion)
	{
		factDetalleGrl = ValidaModel(factDetalleGrl);
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactDetalle_In", factDetalleGrl.IdFactDetalle);
		dParams.Add("MotivoCancelacion_In", factDetalleGrl.MotivoCancelacion);
		dParams.Add("Opcion_In", opcion);
		return _dFactDG.Execute("fact_detalle_Delete", dParams) > 0;
	}

	private static FactDetalleGrl ValidaModel(FactDetalleGrl factDetalleGrl)
	{
		if (factDetalleGrl.AdicionalDylsa == null)
		{
			factDetalleGrl.AdicionalDylsa = "";
		}
		if (factDetalleGrl.AdicionalGentera == null)
		{
			factDetalleGrl.AdicionalGentera = "";
		}
		if (factDetalleGrl.ClasificacionDylsa == null)
		{
			factDetalleGrl.ClasificacionDylsa = "";
		}
		if (factDetalleGrl.ClasificacionGentera == null)
		{
			factDetalleGrl.ClasificacionGentera = "";
		}
		if (factDetalleGrl.Concepto == null)
		{
			factDetalleGrl.Concepto = "";
		}
		if (factDetalleGrl.MotivoCancelacion == null)
		{
			factDetalleGrl.MotivoCancelacion = "";
		}
		if (factDetalleGrl.NoFacturaComprobante == null)
		{
			factDetalleGrl.NoFacturaComprobante = "";
		}
		if (factDetalleGrl.ReembolsoDylsa == null)
		{
			factDetalleGrl.ReembolsoDylsa = "";
		}
		if (factDetalleGrl.ReembolsoGentera == null)
		{
			factDetalleGrl.ReembolsoGentera = "";
		}
		return factDetalleGrl;
	}
}
