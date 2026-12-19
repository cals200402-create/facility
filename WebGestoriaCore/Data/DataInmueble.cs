using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace WebGestoriaCore.Data;

public class DataInmueble
{
    private readonly string _connectionString;

    public DataInmueble(IConfiguration configuration)
    {
        _connectionString = ((configuration["AppSettings:UseAWS"]?.ToLower() == "true")
            ? configuration.GetConnectionString("AWS")
            : configuration.GetConnectionString("Local"));
    }

    // ==========================
    // LISTAR
    // ==========================
    public DataTable GetInmuebles(string buscar = "")
    {
        DataTable dt = new DataTable();
        try
        {
            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();
            string query = @"
                SELECT 
                    folioinmueble, 
                    foliogenerico, 
                    estado, 
                    CONCAT(IFNULL(calle,''),' ',IFNULL(noext,''),' ',IFNULL(colonia,'')) AS direccion_completa, 
                    estatusposesion,
                    id_b_cg_inmuebles_estatus
                FROM cginmuebles
                WHERE folioinmueble LIKE @buscar 
                   OR estado LIKE @buscar 
                   OR calle LIKE @buscar
                   OR colonia LIKE @buscar
                ORDER BY id_inmueble DESC";
            using MySqlCommand cmd = new MySqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%");
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener inmuebles: " + ex.Message);
        }
    }

    // ==========================
    // OBTENER POR FOLIO
    // ==========================
    public DataRow ObtenerInmueblePorId(string folio)
    {
        try
        {
            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();
            string query = "SELECT * FROM cginmuebles WHERE folioinmueble = @folio";
            using MySqlCommand cmd = new MySqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@folio", folio);
            DataTable dt = new DataTable();
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            da.Fill(dt);
            return (dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener inmueble: " + ex.Message);
        }
    }

    // ==========================
    // INSERTAR (con IDCARTERA)
    // ==========================
    public int InsertarInmueble(Dictionary<string, object> datos)
    {
        try
        {
            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();

            string query = @"
                INSERT INTO cginmuebles 
                (folioinmueble, foliogenerico, idInventario, calle, noext, noint, 
                 colonia, municipio, estado, cp, referencia_calle, referencia_calle2, 
                 latitud, longitud, link_maps, estatusposesion, 
                 id_b_cg_clasificacion, id_b_cg_region, id_b_cg_inmuebles_estatus,
                 m2_terreno, m2_construccion, m2_estacionamiento, 
                 cajones_estacionamiento, comentario,
                 ue, id_b_cg_regimen, IDCARTERA, status,
                 nombre, direccion, fechaAlta, fechaEdicion, fechaBaja,
                 area_rentable, m2_bodega, m2_local, seguridad,
                 cajones_pensiones, cortesias_boletos, opera_estacionamiento,
                 valet_parking, cajeros_automaticos, practicajas, ventanillas,
                 contrato_renta, m2_precio, m2_rango_inf, m2_rango_sup,
                 id_b_cg_valor_mercado, agua, luz, predial, ingreso, Para_visitar,
                 id_b_cg_subclasificacion)
                VALUES 
                (@folioinmueble, @foliogenerico, @idInventario, @calle, @noext, @noint,
                 @colonia, @municipio, @estado, @cp, @referencia_calle, @referencia_calle2,
                 @latitud, @longitud, @link_maps, @estatusposesion,
                 @id_b_cg_clasificacion, @id_b_cg_region, @id_b_cg_inmuebles_estatus,
                 @m2_terreno, @m2_construccion, @m2_estacionamiento,
                 @cajones_estacionamiento, @comentario,
                 0, 0, @IDCARTERA, 1,
                 @nombre, @direccion, NOW(), NOW(), '1900-01-01 00:00:00',
                 0, 0, 0, '',
                 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);";

            using MySqlCommand cmd = new MySqlCommand(query, cn);

            string folio = GetValue(datos, "folioinmueble", "");
            string calle = GetValue(datos, "calle", "");
            string noext = GetValue(datos, "noext", "");
            string colonia = GetValue(datos, "colonia", "");

            cmd.Parameters.AddWithValue("@folioinmueble", folio);
            cmd.Parameters.AddWithValue("@foliogenerico", GetValue(datos, "foliogenerico", ""));
            cmd.Parameters.AddWithValue("@idInventario", GetIntValue(datos, "idInventario", 0));
            cmd.Parameters.AddWithValue("@calle", calle);
            cmd.Parameters.AddWithValue("@noext", noext);
            cmd.Parameters.AddWithValue("@noint", GetValue(datos, "noint", ""));
            cmd.Parameters.AddWithValue("@colonia", colonia);
            cmd.Parameters.AddWithValue("@municipio", GetValue(datos, "municipio", ""));
            cmd.Parameters.AddWithValue("@estado", GetValue(datos, "estado", ""));
            cmd.Parameters.AddWithValue("@cp", GetIntValue(datos, "cp", 0));
            cmd.Parameters.AddWithValue("@referencia_calle", GetValue(datos, "referencia_calle", ""));
            cmd.Parameters.AddWithValue("@referencia_calle2", GetValue(datos, "referencia_calle2", ""));
            cmd.Parameters.AddWithValue("@nombre", folio + " - " + calle + " " + noext + ", " + colonia);
            cmd.Parameters.AddWithValue("@direccion", calle + " " + noext + " " + GetValue(datos, "noint", "") + ", " + colonia + ", " + GetValue(datos, "municipio", ""));
            cmd.Parameters.AddWithValue("@latitud", GetDecimalValue(datos, "latitud", 0m));
            cmd.Parameters.AddWithValue("@longitud", GetDecimalValue(datos, "longitud", 0m));
            cmd.Parameters.AddWithValue("@link_maps", GetValue(datos, "link_maps", ""));
            cmd.Parameters.AddWithValue("@id_b_cg_inmuebles_estatus", GetIntValue(datos, "id_b_cg_inmuebles_estatus", 0));
            cmd.Parameters.AddWithValue("@estatusposesion", GetNombrePosesion(GetIntValue(datos, "id_b_cg_inmuebles_estatus", 0).ToString()));
            cmd.Parameters.AddWithValue("@id_b_cg_clasificacion", GetIntValue(datos, "id_b_cg_clasificacion", 0));
            cmd.Parameters.AddWithValue("@id_b_cg_region", GetIntValue(datos, "id_b_cg_region", 0));
            cmd.Parameters.AddWithValue("@m2_terreno", GetDecimalValue(datos, "m2_terreno", 0m));
            cmd.Parameters.AddWithValue("@m2_construccion", GetDecimalValue(datos, "m2_construccion", 0m));
            cmd.Parameters.AddWithValue("@m2_estacionamiento", GetDecimalValue(datos, "m2_estacionamiento", 0m));
            cmd.Parameters.AddWithValue("@cajones_estacionamiento", GetIntValue(datos, "cajones_estacionamiento", 0));
            cmd.Parameters.AddWithValue("@comentario", GetValue(datos, "comentario", ""));

            cmd.Parameters.AddWithValue("@IDCARTERA", GetIntValue(datos, "IDCARTERA", 0));

            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                using MySqlCommand cmdId = new MySqlCommand("SELECT LAST_INSERT_ID()", cn);
                return Convert.ToInt32(cmdId.ExecuteScalar());
            }

            return 0;
        }
        catch (Exception ex)
        {
            string errorPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "error_log.txt");
            File.AppendAllText(errorPath, DateTime.Now.ToString() + ": " + ex.ToString() + Environment.NewLine);
            throw new Exception("Error al insertar inmueble: " + ex.Message);
        }
    }

    // ==========================
    // ACTUALIZAR (con IDCARTERA)
    // ==========================
    public bool ActualizarInmueble(Dictionary<string, object> datos)
    {
        try
        {
            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();

            string query = @"
                UPDATE cginmuebles SET 
                    foliogenerico = @foliogenerico,
                    idInventario = @idInventario,
                    calle = @calle,
                    noext = @noext,
                    noint = @noint,
                    colonia = @colonia,
                    municipio = @municipio,
                    estado = @estado,
                    cp = @cp,
                    referencia_calle = @referencia_calle,
                    referencia_calle2 = @referencia_calle2,
                    latitud = @latitud,
                    longitud = @longitud,
                    link_maps = @link_maps,
                    estatusposesion = @estatusposesion,
                    id_b_cg_clasificacion = @id_b_cg_clasificacion,
                    id_b_cg_region = @id_b_cg_region,
                    id_b_cg_inmuebles_estatus = @id_b_cg_inmuebles_estatus,
                    m2_terreno = @m2_terreno,
                    m2_construccion = @m2_construccion,
                    m2_estacionamiento = @m2_estacionamiento,
                    cajones_estacionamiento = @cajones_estacionamiento,
                    comentario = @comentario,
                    nombre = @nombre,
                    direccion = @direccion,
                    IDCARTERA = @IDCARTERA,
                    fechaEdicion = NOW()
                WHERE folioinmueble = @folioinmueble";

            using MySqlCommand cmd = new MySqlCommand(query, cn);

            string folio = GetValue(datos, "folioinmueble", "");
            string calle = GetValue(datos, "calle", "");
            string noext = GetValue(datos, "noext", "");
            string colonia = GetValue(datos, "colonia", "");

            cmd.Parameters.AddWithValue("@folioinmueble", folio);
            cmd.Parameters.AddWithValue("@foliogenerico", GetValue(datos, "foliogenerico", ""));
            cmd.Parameters.AddWithValue("@idInventario", GetIntValue(datos, "idInventario", 0));
            cmd.Parameters.AddWithValue("@calle", calle);
            cmd.Parameters.AddWithValue("@noext", noext);
            cmd.Parameters.AddWithValue("@noint", GetValue(datos, "noint", ""));
            cmd.Parameters.AddWithValue("@colonia", colonia);
            cmd.Parameters.AddWithValue("@municipio", GetValue(datos, "municipio", ""));
            cmd.Parameters.AddWithValue("@estado", GetValue(datos, "estado", ""));
            cmd.Parameters.AddWithValue("@cp", GetIntValue(datos, "cp", 0));
            cmd.Parameters.AddWithValue("@referencia_calle", GetValue(datos, "referencia_calle", ""));
            cmd.Parameters.AddWithValue("@referencia_calle2", GetValue(datos, "referencia_calle2", ""));
            cmd.Parameters.AddWithValue("@nombre", folio + " - " + calle + " " + noext + ", " + colonia);
            cmd.Parameters.AddWithValue("@direccion", calle + " " + noext + " " + GetValue(datos, "noint", "") + ", " + colonia + ", " + GetValue(datos, "municipio", ""));
            cmd.Parameters.AddWithValue("@latitud", GetDecimalValue(datos, "latitud", 0m));
            cmd.Parameters.AddWithValue("@longitud", GetDecimalValue(datos, "longitud", 0m));
            cmd.Parameters.AddWithValue("@link_maps", GetValue(datos, "link_maps", ""));
            cmd.Parameters.AddWithValue("@id_b_cg_inmuebles_estatus", GetIntValue(datos, "id_b_cg_inmuebles_estatus", 0));
            cmd.Parameters.AddWithValue("@estatusposesion", GetNombrePosesion(GetIntValue(datos, "id_b_cg_inmuebles_estatus", 0).ToString()));
            cmd.Parameters.AddWithValue("@id_b_cg_clasificacion", GetIntValue(datos, "id_b_cg_clasificacion", 0));
            cmd.Parameters.AddWithValue("@id_b_cg_region", GetIntValue(datos, "id_b_cg_region", 0));
            cmd.Parameters.AddWithValue("@m2_terreno", GetDecimalValue(datos, "m2_terreno", 0m));
            cmd.Parameters.AddWithValue("@m2_construccion", GetDecimalValue(datos, "m2_construccion", 0m));
            cmd.Parameters.AddWithValue("@m2_estacionamiento", GetDecimalValue(datos, "m2_estacionamiento", 0m));
            cmd.Parameters.AddWithValue("@cajones_estacionamiento", GetIntValue(datos, "cajones_estacionamiento", 0));
            cmd.Parameters.AddWithValue("@comentario", GetValue(datos, "comentario", ""));

            cmd.Parameters.AddWithValue("@IDCARTERA", GetIntValue(datos, "IDCARTERA", 0));

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al actualizar inmueble: " + ex.Message);
        }
    }

    // ==========================
    // ELIMINAR
    // ==========================
    public bool EliminarInmueble(string folio)
    {
        try
        {
            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();
            string query = "DELETE FROM cginmuebles WHERE folioinmueble = @folio";
            using MySqlCommand cmd = new MySqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@folio", folio);
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al eliminar inmueble: " + ex.Message);
        }
    }

    // ==========================
    // LISTAR CARTERAS ACTIVAS (para el <select> de Create)
    // ==========================
    public DataTable GetCarterasActivas()
    {
        DataTable dt = new DataTable();
        try
        {
            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();
            string query = @"
                SELECT IDCARTERA, DESCRIPCIONCARTERA 
                FROM tpcartera 
                WHERE STATUS = 0 
                ORDER BY DESCRIPCIONCARTERA";
            using MySqlCommand cmd = new MySqlCommand(query, cn);
            using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener carteras: " + ex.Message);
        }
    }

    // ==========================
    // ⭐ CLONAR A CARTERA HERMANA Y ASIGNAR A TODOS LOS USUARIOS (CORREGIDO)
    // ==========================
    public void ClonarInmuebleACarteraHermana(int idInmuebleOriginal)
    {
        string queryClonar = @"
            INSERT INTO cginmuebles (
                ue, cr, folioinmueble, foliogenerico, nombre, direccion, cp, estado, 
                municipio, calle, colonia, noext, noint, manzana, lote, referencia_calle, 
                referencia_calle2, latitud, longitud, link_maps, valor_comercial, 
                id_b_cg_regimen, id_b_cg_inmuebles_estatus, estatusposesion, comentario, 
                id_b_cg_clasificacion, id_b_cg_region, id_b_cg_subclasificacion, 
                IDCARTERA, m2_terreno, area_rentable, m2_construccion, m2_estacionamiento, 
                m2_bodega, m2_local, cajones_estacionamiento, seguridad, cajones_pensiones, 
                cortesias_boletos, opera_estacionamiento, operador_estacionamiento, 
                valet_parking, cajeros_automaticos, practicajas, ventanillas, contrato_renta, 
                m2_precio, m2_rango_inf, m2_rango_sup, id_b_cg_valor_mercado, agua, luz, 
                predial, contrato, renta, fecha_inicio, fecha_termino, fecha_obligado, 
                path_foto_planta_emergencia, estado_impermeabilizacion, 
                estado_medidor_energia_electrica, aire_acondiconado, letreros, ingreso, 
                fechaAlta, fechaEdicion, fechaBaja, status, Para_visitar, idInventario
            )
            SELECT 
                ue, cr, folioinmueble, foliogenerico, nombre, direccion, cp, estado, 
                municipio, calle, colonia, noext, noint, manzana, lote, referencia_calle, 
                referencia_calle2, latitud, longitud, link_maps, valor_comercial, 
                id_b_cg_regimen, id_b_cg_inmuebles_estatus, estatusposesion, comentario, 
                id_b_cg_clasificacion, id_b_cg_region, id_b_cg_subclasificacion, 
                CASE IDCARTERA WHEN 49 THEN 50 ELSE 49 END, 
                m2_terreno, area_rentable, m2_construccion, m2_estacionamiento, 
                m2_bodega, m2_local, cajones_estacionamiento, seguridad, cajones_pensiones, 
                cortesias_boletos, opera_estacionamiento, operador_estacionamiento, 
                valet_parking, cajeros_automaticos, practicajas, ventanillas, contrato_renta, 
                m2_precio, m2_rango_inf, m2_rango_sup, id_b_cg_valor_mercado, agua, luz, 
                predial, contrato, renta, fecha_inicio, fecha_termino, fecha_obligado, 
                path_foto_planta_emergencia, estado_impermeabilizacion, 
                estado_medidor_energia_electrica, aire_acondiconado, letreros, ingreso, 
                fechaAlta, fechaEdicion, fechaBaja, status, Para_visitar, idInventario
            FROM cginmuebles 
            WHERE id_inmueble = @IdInmuebleOriginal 
              AND IDCARTERA IN (49, 50);";

        try
        {
            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();

            // 1. Clonar a la cartera hermana
            using MySqlCommand cmdClonar = new MySqlCommand(queryClonar, cn);
            cmdClonar.Parameters.AddWithValue("@IdInmuebleOriginal", idInmuebleOriginal);
            cmdClonar.ExecuteNonQuery();

            // 2. Obtener el ID del clon recién creado
            int idClon = 0;
            using (MySqlCommand cmdId = new MySqlCommand("SELECT LAST_INSERT_ID()", cn))
            {
                idClon = Convert.ToInt32(cmdId.ExecuteScalar());
            }

            // 3. Asignar AMBOS inmuebles (original y clon) a todos los usuarios activos
            if (idClon > 0)
            {
                string queryAsignar = @"
                    INSERT INTO dtinmuebleusuario (IdUsuario, IdInmueble)
                    SELECT U.IdUsuario, I.id_inmueble
                    FROM cgusuarios U
                    CROSS JOIN cginmuebles I
                    WHERE U.Status = 1
                      AND I.id_inmueble IN (@IdOriginal, @IdClon)
                      AND NOT EXISTS (
                          SELECT 1 FROM dtinmuebleusuario IU
                          WHERE IU.IdUsuario = U.IdUsuario AND IU.IdInmueble = I.id_inmueble
                      );";

                using MySqlCommand cmdAsignar = new MySqlCommand(queryAsignar, cn);
                cmdAsignar.Parameters.AddWithValue("@IdOriginal", idInmuebleOriginal);
                cmdAsignar.Parameters.AddWithValue("@IdClon", idClon);
                cmdAsignar.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al clonar y asignar inmueble: " + ex.Message);
        }
    }

    // ==========================
    // HELPERS
    // ==========================
    private string GetValue(Dictionary<string, object> datos, string key, string defaultValue)
    {
        if (!datos.ContainsKey(key) || datos[key] == null)
            return defaultValue;
        return datos[key].ToString();
    }

    private int GetIntValue(Dictionary<string, object> datos, string key, int defaultValue)
    {
        if (datos.ContainsKey(key) && datos[key] != null)
        {
            string valor = datos[key].ToString().Replace(",", "");
            if (int.TryParse(valor, out var result))
                return result;
        }
        return defaultValue;
    }

    private decimal GetDecimalValue(Dictionary<string, object> datos, string key, decimal defaultValue)
    {
        if (datos.ContainsKey(key) && datos[key] != null)
        {
            string valor = datos[key].ToString().Replace(",", "").Trim();

            if (decimal.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;

            if (decimal.TryParse(valor, out result))
                return result;
        }
        return defaultValue;
    }

    private string GetNombrePosesion(string id)
    {
        return id switch
        {
            "1" => "ENTREGA DE LLAVES A VENTAS",
            "2" => "ENTREGA DE LLAVES A BRÓKER REPARADOR",
            "3" => "LOMELIN",
            "4" => "PRIMERA VISITA",
            "5" => "NO VISITADA",
            "6" => "ENTREGA DE LLAVES A SEGURIDAD",
            "7" => "INMUEBLE ENTREGADO",
            "8" => "INVADIDO",
            _ => "",
        };
    }
}