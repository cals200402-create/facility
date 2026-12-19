using System;
using System.Collections.Generic;
using Dapper;
using Gestoria.Data.Repository;
using Gestoria.Model;

namespace Gestoria.Data.Data;

public static class DataTpCartera
{
    private static readonly GeneralRepository<TpCartera> _dtpCartera = new GeneralRepository<TpCartera>();

    public static List<TpCartera> GetByUser(int idUsuario, bool activos = true)
    {
        DynamicParameters dParams = new DynamicParameters();
        dParams.Add("idUsuario", idUsuario);
        dParams.Add("activos", activos);
        try
        {
            return _dtpCartera.GetList("tpcarteraGetByUsuario", dParams);
        }
        catch (Exception)
        {
            return new List<TpCartera>();
        }
    }

    public static TpCartera recuperaTpCartera(int idCartera)
    {
        DynamicParameters dParams = new DynamicParameters();

        // ⭐ CORRECCIÓN 1: El parámetro debe llamarse igual que en el SP (IdCarteraIn)
        dParams.Add("IdCarteraIn", idCartera);

        // ⭐ CORRECCIÓN 2: Apuntamos al nuevo SP V2 que sí devuelve el STATUS
        return _dtpCartera.GetSingle("tpcarteraGetByIdV2", dParams);
    }
}