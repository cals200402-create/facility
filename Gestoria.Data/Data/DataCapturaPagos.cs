using System.Collections.Generic;
using Dapper;
using Gestoria.Data.Repository;
using Gestoria.Model;

namespace Gestoria.Data.Data;

public static class DataCapturaPagos
{
	private static readonly GeneralRepository<FactPagoGrl> _dFactPG = new GeneralRepository<FactPagoGrl>();

	public static List<FactPagoGrl> GetFactPagoGrl(long IdFactura, int opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactura_In", IdFactura);
		dParams.Add("Opcion_In", opcion);
		return _dFactPG.GetList("fact_pago_Get", dParams);
	}

	public static FactPagoGrl GetFactPagoGrl_(long IdFactura, int opcion)
	{
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactura_In", IdFactura);
		dParams.Add("Opcion_In", opcion);
		return _dFactPG.GetSingle("fact_pago_Get", dParams);
	}

	public static bool InsertFactPagoGrl(FactPagoGrl factPagoGrl, int opcion)
	{
		factPagoGrl = ValidaModel(factPagoGrl);
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactura_In", factPagoGrl.IdFactura);
		dParams.Add("Observaciones_In", factPagoGrl.Observaciones);
		dParams.Add("Importe_In", factPagoGrl.Importe);
		dParams.Add("IVA_In", factPagoGrl.IVA);
		dParams.Add("Fecha_In", factPagoGrl.Fecha);
		dParams.Add("Origen_In", factPagoGrl.Origen);
		dParams.Add("IdCartera_In", factPagoGrl.IdCartera);
		dParams.Add("Opcion_In", opcion);
		return _dFactPG.Execute("fact_pago_Insert", dParams) > 0;
	}

	public static bool UpdateFactPagoGrl(FactPagoGrl factPagoGrl, int opcion)
	{
		factPagoGrl = ValidaModel(factPagoGrl);
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactura_In", factPagoGrl.IdFactura);
		dParams.Add("Observaciones_In", factPagoGrl.Observaciones);
		dParams.Add("Importe_In", factPagoGrl.Importe);
		dParams.Add("IVA_In", factPagoGrl.IVA);
		dParams.Add("Fecha_In", factPagoGrl.Fecha);
		dParams.Add("Origen_In", factPagoGrl.Origen);
		dParams.Add("IdCartera_In", factPagoGrl.IdCartera);
		dParams.Add("Opcion_In", opcion);
		return _dFactPG.Execute("fact_pago_Update", dParams) > 0;
	}

	public static bool DeleteFactPagoGrl(FactPagoGrl factPagoGrl, int opcion)
	{
		factPagoGrl = ValidaModel(factPagoGrl);
		DynamicParameters dParams = new DynamicParameters();
		dParams.Add("IdFactura_In", factPagoGrl.IdFactura);
		dParams.Add("MotivoCancelacion_In", factPagoGrl.MotivoCancelacion);
		dParams.Add("Opcion_In", opcion);
		return _dFactPG.Execute("fact_pago_delete", dParams) > 0;
	}

	private static FactPagoGrl ValidaModel(FactPagoGrl factPagoGrl)
	{
		if (factPagoGrl.MotivoCancelacion == null)
		{
			factPagoGrl.MotivoCancelacion = "";
		}
		if (factPagoGrl.Observaciones == null)
		{
			factPagoGrl.Observaciones = "";
		}
		return factPagoGrl;
	}
}
