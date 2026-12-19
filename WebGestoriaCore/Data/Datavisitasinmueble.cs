using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.Json;
using MySql.Data.MySqlClient;
using WebGestoriaCore.Models;

namespace WebGestoriaCore.Data;

public class Datavisitasinmueble
{
    private readonly DatabaseHelper _db;

    private readonly string _jsonPath;

    private List<ServicioJson> _serviciosCache;

    private DateTime _ultimaActualizacionCache;

    public Datavisitasinmueble(DatabaseHelper db)
    {
        _db = db;
        _jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "servicios.json");
        _serviciosCache = new List<ServicioJson>();
        _ultimaActualizacionCache = DateTime.MinValue;
    }

    // ============================================================
    // ⭐ CORREGIDO: se agregó el parámetro idCartera y el filtro
    //    AND cg.IDCARTERA = @idCartera
    // ============================================================
    public DataTable ObtenerInmueblesPorUsuario(int idUsuario, int idCartera)
    {
        string query = @"
            SELECT DISTINCT 
                cg.folioinmueble,
                cg.foliogenerico,
                cg.estado,
                cg.colonia,
                CONCAT(
                    COALESCE(cg.calle, ''), ' ',
                    COALESCE(cg.noext, ''), ' - ',
                    COALESCE(cg.cp, ''), ' ',
                    COALESCE(cg.estado, '')
                ) AS direccion,
                cg.estatusposesion,
                l_cgCI.textCatG as clasificacion, 
                IFNULL(l_cgII.textCatG,'') as inventario
            FROM cginmuebles cg
            INNER JOIN dtinmuebleusuario iu ON iu.IdInmueble = cg.id_inmueble
            LEFT JOIN l_catalogogral l_cgCI ON l_cgCI.valCatG = cg.id_b_cg_clasificacion 
                AND l_cgCI.claveCatG IN('FM_ClsI')
            LEFT JOIN l_catalogogral l_cgII ON l_cgII.valCatG = cg.idInventario 
                AND l_cgII.claveCatG IN('FM_InvI')
            WHERE cg.status = 1 
                AND iu.IdUsuario = @idUsuario
                AND cg.IDCARTERA = @idCartera
            ORDER BY cg.estado ASC, CAST(SUBSTRING(cg.folioinmueble, 2) AS UNSIGNED) ASC";

        return _db.GetDataTable(query,
            new MySqlParameter("@idUsuario", idUsuario),
            new MySqlParameter("@idCartera", idCartera));
    }

    public DataTable ObtenerTodosLosInmuebles()
    {
        string query = @"
            SELECT DISTINCT 
                folioinmueble,
                foliogenerico,
                estado,
                colonia,
                CONCAT(
                    COALESCE(calle, ''), ' ',
                    COALESCE(noext, ''), ' - ',
                    COALESCE(cp, ''), ' ',
                    COALESCE(estado, '')
                ) AS direccion,
                estatusposesion
            FROM cginmuebles
            WHERE status = 1
            ORDER BY estado, colonia";

        return _db.GetDataTable(query);
    }

    private List<ServicioJson> CargarServiciosDesdeJson()
    {
        try
        {
            if (_serviciosCache.Count > 0 && (DateTime.Now - _ultimaActualizacionCache).TotalMinutes < 5.0)
            {
                return _serviciosCache;
            }
            if (!File.Exists(_jsonPath))
            {
                Console.WriteLine("⚠️ Archivo no encontrado: " + _jsonPath);
                return new List<ServicioJson>();
            }
            string json = File.ReadAllText(_jsonPath);
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = null
            };
            List<ServicioJson> servicios = JsonSerializer.Deserialize<List<ServicioJson>>(json, options);
            if (servicios != null)
            {
                _serviciosCache = servicios;
                _ultimaActualizacionCache = DateTime.Now;
                Console.WriteLine($"✅ Servicios cargados: {servicios.Count}");
            }
            else
            {
                _serviciosCache = new List<ServicioJson>();
            }
            return _serviciosCache;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error cargando servicios.json: " + ex.Message);
            return new List<ServicioJson>();
        }
    }

    private string ObtenerNombreServicio(int idServicio)
    {
        try
        {
            List<ServicioJson> servicios = CargarServiciosDesdeJson();
            ServicioJson servicio = servicios.Find((ServicioJson s) => s.Id == idServicio);
            if (servicio == null || string.IsNullOrEmpty(servicio.Nombre))
            {
                return $"Servicio {idServicio}";
            }
            return servicio.Nombre.Trim();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error obteniendo nombre del servicio {idServicio}: {ex.Message}");
            return $"Servicio {idServicio}";
        }
    }

    // ============================================================
    // ⭐ CORREGIDO: se agregó el parámetro idCartera y el filtro
    //    AND IDCARTERA = @idCartera
    // ============================================================
    public VisitaInmuebleCompletoMV ObtenerInmueblePorFolio(string folio, int idCartera)
    {
        VisitaInmuebleCompletoMV model = new VisitaInmuebleCompletoMV();

        string query = @"
            SELECT * 
            FROM cginmuebles 
            WHERE (folioinmueble = @folio OR foliogenerico = @folio)
              AND IDCARTERA = @idCartera
              AND status = 1 
            LIMIT 1";

        DataTable dt = _db.GetDataTable(query,
            new MySqlParameter("@folio", folio),
            new MySqlParameter("@idCartera", idCartera));

        if (dt.Rows.Count > 0)
        {
            DataRow row = dt.Rows[0];
            model.id_inmueble = Convert.ToInt32(row["id_inmueble"]);
            model.folio_inmueble = row["folioinmueble"]?.ToString();
            model.folio_generico = row["foliogenerico"]?.ToString();
            model.estado = row["estado"]?.ToString();
            model.municipio = row["municipio"]?.ToString();
            model.colonia = row["colonia"]?.ToString();
            model.calle = row["calle"]?.ToString();
            model.no_exterior = row["noext"]?.ToString();
            model.no_interior = row["noint"]?.ToString();
            model.manzana = row["manzana"]?.ToString();
            model.lote = row["lote"]?.ToString();
            model.referencia_calle = row["referencia_calle"]?.ToString();
            model.referencia_calle_2 = row["referencia_calle2"]?.ToString();
            model.cp = row["cp"]?.ToString();
            model.comentario = row["comentario"]?.ToString();
            model.latitud = (row["latitud"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["latitud"]);
            model.longitud = (row["longitud"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["longitud"]);
            model.link_maps = row["link_maps"]?.ToString();
        }
        return model;
    }

    public DataTable ObtenerHistorialVisitas(string folio, string searchTicket = "", string searchFecha = "")
    {
        try
        {
            string query = @"
                SELECT 
                    CASE 
                        WHEN fv.estatus_visita = 2 THEN 'Sin acceso'
                        WHEN fv.estatus_visita = 3 THEN 'Finalizado'
                        WHEN fv.estatus_visita = 1 THEN 'En proceso'
                        ELSE 'Pendiente'
                    END AS Estatus,
                    CASE 
                        WHEN fv.id_estatus_servicio = 1 THEN 'Atendido'
                        WHEN fv.id_estatus_servicio = 2 THEN 'Cancelado'
                        ELSE 'Pendiente'
                    END AS Estatus_Servicio,
                    fv.numero_ticket AS Ticket,
                    fv.id_servicio AS IdServicio,
                    DATE_FORMAT(fv.fecha_visita, '%d/%m/%Y') AS Fecha,
                    DATE_FORMAT(fv.fecha_visita, '%H:%i') AS Hora,
                    fv.fecha_visita AS FechaOrden
                FROM fm_inmueblevisita fv
                INNER JOIN cginmuebles cg ON fv.id_inmueble = cg.id_inmueble
                WHERE (cg.folioinmueble = @folio OR cg.foliogenerico = @folio)
                    AND fv.fecha_visita IS NOT NULL
                    AND fv.fecha_visita != '1900-01-01 00:00:00'
                    AND fv.status = 1";

            List<MySqlParameter> parameters = new List<MySqlParameter>
            {
                new MySqlParameter("@folio", folio)
            };

            if (!string.IsNullOrEmpty(searchTicket))
            {
                query += " AND fv.numero_ticket LIKE @searchTicket";
                parameters.Add(new MySqlParameter("@searchTicket", "%" + searchTicket + "%"));
            }
            if (!string.IsNullOrEmpty(searchFecha))
            {
                query += " AND DATE_FORMAT(fv.fecha_visita, '%d/%m/%Y') LIKE @searchFecha";
                parameters.Add(new MySqlParameter("@searchFecha", "%" + searchFecha + "%"));
            }

            query += " ORDER BY fv.fecha_visita ASC";

            DataTable dt = _db.GetDataTable(query, parameters.ToArray());
            if (dt.Rows.Count == 0)
            {
                return dt;
            }

            List<ServicioJson> servicios = CargarServiciosDesdeJson();
            Dictionary<int, string> diccionarioServicios = new Dictionary<int, string>();
            foreach (ServicioJson servicio in servicios)
            {
                if (!diccionarioServicios.ContainsKey(servicio.Id))
                {
                    diccionarioServicios.Add(servicio.Id, servicio.Nombre.Trim());
                }
            }

            if (!dt.Columns.Contains("Servicio"))
            {
                dt.Columns.Add("Servicio", typeof(string));
            }

            foreach (DataRow row in dt.Rows)
            {
                if (row["IdServicio"] != DBNull.Value)
                {
                    int idServicio = Convert.ToInt32(row["IdServicio"]);
                    if (diccionarioServicios.ContainsKey(idServicio))
                    {
                        row["Servicio"] = diccionarioServicios[idServicio];
                        continue;
                    }
                    row["Servicio"] = $"Servicio {idServicio}";
                }
                else
                {
                    row["Servicio"] = "Servicio no especificado";
                }
            }

            if (dt.Columns.Contains("IdServicio"))
            {
                dt.Columns.Remove("IdServicio");
            }
            if (dt.Columns.Contains("FechaOrden"))
            {
                dt.Columns.Remove("FechaOrden");
            }

            return dt;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error en ObtenerHistorialVisitas: " + ex.Message);
            Console.WriteLine("StackTrace: " + ex.StackTrace);
            return new DataTable();
        }
    }

    public bool ValidarTicketExistente(string numeroTicket)
    {
        try
        {
            string query = "SELECT COUNT(*) FROM fm_inmueblevisita WHERE numero_ticket = @ticket AND status = 1";
            object result = _db.ExecuteScalar(query, new MySqlParameter("@ticket", numeroTicket));
            return Convert.ToInt32(result) > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error validando ticket: " + ex.Message);
            return false;
        }
    }

    public VisitaInmuebleCompletoMV ObtenerVisitaPorId(int idVisita)
    {
        VisitaInmuebleCompletoMV model = new VisitaInmuebleCompletoMV();
        string query = "SELECT * FROM fm_inmueblevisita WHERE id_inmueblevisita = @idVisita AND status = 1 LIMIT 1";
        DataTable dt = _db.GetDataTable(query, new MySqlParameter("@idVisita", idVisita));
        if (dt.Rows.Count > 0)
        {
            DataRow row = dt.Rows[0];
            model.id_inmueblevisita = Convert.ToInt32(row["id_inmueblevisita"]);
            model.id_inmueble = Convert.ToInt32(row["id_inmueble"]);
            model.fecha_visita = (row["fecha_visita"] == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(row["fecha_visita"]);
            model.numero_ticket = row["numero_ticket"]?.ToString();
            model.id_servicio = Convert.ToInt32(row["id_servicio"]);
            model.id_estatus_servicio = Convert.ToInt32(row["id_estatus_servicio"]);
            model.estatus_visita = Convert.ToInt32(row["estatus_visita"]);
            model.planta_emergencia = row["planta_emergencia"]?.ToString();
            model.medidor = row["medidor"]?.ToString();
            model.agua_toma = row["agua_toma"]?.ToString();
            model.aire_acondicionado = Convert.ToBoolean(row["aire_acondicionado"]);
            model.anuncio = row["anuncio"]?.ToString();
            model.comentario = row["comentario"]?.ToString();
            model.cajones_estacionamiento = Convert.ToInt32(row["cajones_estacionamiento"]);
            model.id_b_cg_conservacion = Convert.ToInt32(row["id_b_cg_conservacion"]);
            model.tipificacion = row["tipificacion"]?.ToString();
            model.desocupado = row["desocupado"]?.ToString();
            model.invadido = row["invadido"]?.ToString();
            model.fachada_inmueble = row["fachada_inmueble"]?.ToString();
            model.fachada_inmueble_salida = row["fachada_inmueble_salida"]?.ToString();
            model.fachada_fraccionamiento = row["fachada_fraccionamiento"]?.ToString();
            model.alrededor_1 = row["alrededor_1"]?.ToString();
            model.alrededor_2 = row["alrededor_2"]?.ToString();
            model.alrededor_3 = row["alrededor_3"]?.ToString();
            model.sala_comedor = row["sala_comedor"]?.ToString();
            model.cocina = row["cocina"]?.ToString();
            model.bano_1 = row["bano_1"]?.ToString();
            model.bano_2 = row["bano_2"]?.ToString();
            model.bano_3 = row["bano_3"]?.ToString();
            model.medio_bano_1 = row["medio_bano_1"]?.ToString();
            model.medio_bano_2 = row["medio_bano_2"]?.ToString();
            model.recamara_1 = row["recamara_1"]?.ToString();
            model.recamara_2 = row["recamara_2"]?.ToString();
            model.recamara_3 = row["recamara_3"]?.ToString();
            model.recamara_4 = row["recamara_4"]?.ToString();
            model.escaleras = row["escaleras"]?.ToString();
            model.patio_delantero = row["patio_delantero"]?.ToString();
            model.patio_trasero = row["patio_trasero"]?.ToString();
            model.estacionamiento = row["estacionamiento"]?.ToString();
            model.area_lavado = row["area_lavado"]?.ToString();
            model.terraza = row["terraza"]?.ToString();
            model.boiler = row["boiler"]?.ToString();
            model.amenidades = row["amenidades"]?.ToString();
            model.observaciones = row["observaciones"]?.ToString();
            model.conclusiones = row["conclusiones"]?.ToString();
            model.vistado = Convert.ToBoolean(row["vistado"]);
            model.especial = Convert.ToBoolean(row["especial"]);
            model.requiereMantenimiento = Convert.ToBoolean(row["requiereMantenimiento"]);
            model.mantenimiento = row["mantenimiento"]?.ToString();
            model.aire_acondicionado2 = row["aire_acondicionado2"]?.ToString();
        }
        return model;
    }

    public bool ActualizarVisita(VisitaInmuebleCompletoMV model)
    {
        try
        {
            DateTime fechaVisita = model.fecha_visita ?? DateTime.Now;
            if (!string.IsNullOrEmpty(model.Hora) && TimeSpan.TryParse(model.Hora, out var hora))
            {
                fechaVisita = fechaVisita.Date.Add(hora);
            }
            if (model.id_inmueblevisita == 0)
            {
                Console.WriteLine("ERROR: id_inmueblevisita es 0");
                return false;
            }

            string query = @"
                UPDATE fm_inmueblevisita SET
                    fecha_visita = @fecha_visita,
                    numero_ticket = @numero_ticket,
                    id_servicio = @id_servicio,
                    id_estatus_servicio = @id_estatus_servicio,
                    estatus_visita = @estatus_visita,
                    planta_emergencia = @planta_emergencia,
                    medidor = @medidor,
                    agua_toma = @agua_toma,
                    aire_acondicionado = @aire_acondicionado,
                    anuncio = @anuncio,
                    comentario = @comentario,
                    cajones_estacionamiento = @cajones_estacionamiento,
                    id_b_cg_conservacion = @id_b_cg_conservacion,
                    tipificacion = @tipificacion,
                    desocupado = @desocupado,
                    invadido = @invadido,
                    fachada_inmueble = @fachada_inmueble,
                    fachada_inmueble_salida = @fachada_inmueble_salida,
                    fachada_fraccionamiento = @fachada_fraccionamiento,
                    alrededor_1 = @alrededor_1,
                    alrededor_2 = @alrededor_2,
                    alrededor_3 = @alrededor_3,
                    sala_comedor = @sala_comedor,
                    cocina = @cocina,
                    bano_1 = @bano_1,
                    bano_2 = @bano_2,
                    bano_3 = @bano_3,
                    medio_bano_1 = @medio_bano_1,
                    medio_bano_2 = @medio_bano_2,
                    recamara_1 = @recamara_1,
                    recamara_2 = @recamara_2,
                    recamara_3 = @recamara_3,
                    recamara_4 = @recamara_4,
                    escaleras = @escaleras,
                    patio_delantero = @patio_delantero,
                    patio_trasero = @patio_trasero,
                    estacionamiento = @estacionamiento,
                    area_lavado = @area_lavado,
                    terraza = @terraza,
                    medidor_agua = @medidor_agua,
                    medidor_energia_electrica = @medidor_energia_electrica,
                    medidor_gas = @medidor_gas,
                    boiler = @boiler,
                    amenidades = @amenidades,
                    id_tipo_servicio = @id_tipo_servicio,
                    precio_mayorista = @precio_mayorista,
                    unidad_medida = @unidad_medida,
                    precio_unitario = @precio_unitario,
                    precio_unitariol = @precio_unitariol,
                    penalizacion = @penalizacion,
                    cantidad = @cantidad,
                    observaciones = @observaciones,
                    conclusiones = @conclusiones,
                    vistado = @vistado,
                    especial = @especial,
                    requiereMantenimiento = @requiereMantenimiento,
                    mantenimiento = @mantenimiento,
                    aire_acondicionado2 = @aire_acondicionado2,
                    fechaEdicion = NOW()
                WHERE id_inmueblevisita = @id_inmueblevisita";

            Console.WriteLine("=== ACTUALIZANDO VISITA ===");
            Console.WriteLine($"ID Visita: {model.id_inmueblevisita}");
            Console.WriteLine($"id_tipo_servicio: {model.id_tipo_servicio}");
            Console.WriteLine($"precio_mayorista (bool): {model.precio_mayorista} -> (int): {(model.precio_mayorista ? 1 : 0)}");
            Console.WriteLine("unidad_medida: " + model.unidad_medida);
            Console.WriteLine($"cantidad: {model.cantidad}");
            Console.WriteLine($"precio_unitario: {model.precio_unitario}");
            Console.WriteLine($"precio_unitariol: {model.precio_unitariol}");
            Console.WriteLine($"penalizacion: {model.penalizacion}");

            List<MySqlParameter> parameters = new List<MySqlParameter>
            {
                new MySqlParameter("@id_inmueblevisita", model.id_inmueblevisita),
                new MySqlParameter("@fecha_visita", fechaVisita),
                new MySqlParameter("@numero_ticket", model.numero_ticket ?? ""),
                new MySqlParameter("@id_servicio", model.id_servicio),
                new MySqlParameter("@id_estatus_servicio", model.id_estatus_servicio),
                new MySqlParameter("@estatus_visita", model.estatus_visita),
                new MySqlParameter("@planta_emergencia", model.planta_emergencia ?? ""),
                new MySqlParameter("@medidor", model.medidor ?? ""),
                new MySqlParameter("@agua_toma", model.agua_toma ?? ""),
                new MySqlParameter("@aire_acondicionado", model.aire_acondicionado ? 1 : 0),
                new MySqlParameter("@anuncio", model.anuncio ?? ""),
                new MySqlParameter("@comentario", model.comentario ?? ""),
                new MySqlParameter("@cajones_estacionamiento", model.cajones_estacionamiento),
                new MySqlParameter("@id_b_cg_conservacion", model.id_b_cg_conservacion),
                new MySqlParameter("@tipificacion", model.tipificacion ?? ""),
                new MySqlParameter("@desocupado", model.desocupado ?? ""),
                new MySqlParameter("@invadido", model.invadido ?? ""),
                new MySqlParameter("@fachada_inmueble", model.fachada_inmueble ?? ""),
                new MySqlParameter("@fachada_inmueble_salida", model.fachada_inmueble_salida ?? ""),
                new MySqlParameter("@fachada_fraccionamiento", model.fachada_fraccionamiento ?? ""),
                new MySqlParameter("@alrededor_1", model.alrededor_1 ?? ""),
                new MySqlParameter("@alrededor_2", model.alrededor_2 ?? ""),
                new MySqlParameter("@alrededor_3", model.alrededor_3 ?? ""),
                new MySqlParameter("@sala_comedor", model.sala_comedor ?? ""),
                new MySqlParameter("@cocina", model.cocina ?? ""),
                new MySqlParameter("@bano_1", model.bano_1 ?? ""),
                new MySqlParameter("@bano_2", model.bano_2 ?? ""),
                new MySqlParameter("@bano_3", model.bano_3 ?? ""),
                new MySqlParameter("@medio_bano_1", model.medio_bano_1 ?? ""),
                new MySqlParameter("@medio_bano_2", model.medio_bano_2 ?? ""),
                new MySqlParameter("@recamara_1", model.recamara_1 ?? ""),
                new MySqlParameter("@recamara_2", model.recamara_2 ?? ""),
                new MySqlParameter("@recamara_3", model.recamara_3 ?? ""),
                new MySqlParameter("@recamara_4", model.recamara_4 ?? ""),
                new MySqlParameter("@escaleras", model.escaleras ?? ""),
                new MySqlParameter("@patio_delantero", model.patio_delantero ?? ""),
                new MySqlParameter("@patio_trasero", model.patio_trasero ?? ""),
                new MySqlParameter("@estacionamiento", model.estacionamiento ?? ""),
                new MySqlParameter("@area_lavado", model.area_lavado ?? ""),
                new MySqlParameter("@terraza", model.terraza ?? ""),
                new MySqlParameter("@medidor_agua", model.medidor_agua ?? ""),
                new MySqlParameter("@medidor_energia_electrica", model.medidor_energia_electrica ?? ""),
                new MySqlParameter("@medidor_gas", model.medidor_gas ?? ""),
                new MySqlParameter("@boiler", model.boiler ?? ""),
                new MySqlParameter("@amenidades", model.amenidades ?? ""),
                new MySqlParameter("@id_tipo_servicio", model.id_tipo_servicio),
                new MySqlParameter("@precio_mayorista", model.precio_mayorista ? 1 : 0),
                new MySqlParameter("@unidad_medida", model.unidad_medida ?? ""),
                new MySqlParameter("@precio_unitario", model.precio_unitario),
                new MySqlParameter("@precio_unitariol", model.precio_unitariol),
                new MySqlParameter("@penalizacion", model.penalizacion),
                new MySqlParameter("@cantidad", model.cantidad),
                new MySqlParameter("@observaciones", model.observaciones ?? ""),
                new MySqlParameter("@conclusiones", model.conclusiones ?? ""),
                new MySqlParameter("@vistado", model.vistado ? 1 : 0),
                new MySqlParameter("@especial", model.especial ? 1 : 0),
                new MySqlParameter("@requiereMantenimiento", model.requiereMantenimiento ? 1 : 0),
                new MySqlParameter("@mantenimiento", model.mantenimiento ?? ""),
                new MySqlParameter("@aire_acondicionado2", model.aire_acondicionado2 ?? "")
            };

            int result = _db.ExecuteNonQuery(query, parameters.ToArray());
            if (result > 0)
            {
                Console.WriteLine($"✅ Visita {model.id_inmueblevisita} actualizada correctamente");
            }
            else
            {
                Console.WriteLine($"❌ No se actualizó ninguna fila para ID {model.id_inmueblevisita}");
            }
            return result > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error en ActualizarVisita: " + ex.Message);
            if (ex.InnerException != null)
            {
                Console.WriteLine("   Inner: " + ex.InnerException.Message);
            }
            return false;
        }
    }
}