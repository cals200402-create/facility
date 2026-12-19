using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace WebGestoriaCore.Controllers
{
    public class VisitasController : Controller
    {
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;
        private readonly ILogger<VisitasController> _logger;

        public VisitasController(IConfiguration configuration, ILogger<VisitasController> logger)
        {
            _configuration = configuration;
            _logger = logger;

            _connectionString = GetConnectionString();
            _logger.LogInformation($"VisitasController usando conexión: {_connectionString}");
        }

        private string GetConnectionString()
        {
            try
            {
                bool useAWS = _configuration.GetValue<bool>("AppSettings:UseAWS");
                _logger.LogInformation($"VisitasController - UseAWS: {useAWS}");

                string connectionString = useAWS
                    ? _configuration.GetConnectionString("AWS")
                    : _configuration.GetConnectionString("Local");

                if (string.IsNullOrEmpty(connectionString))
                {
                    _logger.LogWarning("ConnectionString vacía, usando QA como fallback");
                    connectionString = _configuration.GetConnectionString("QA");
                }

                if (string.IsNullOrEmpty(connectionString))
                {
                    _logger.LogWarning("ConnectionString QA vacía, usando Development como fallback");
                    connectionString = _configuration.GetConnectionString("Development");
                }

                if (string.IsNullOrEmpty(connectionString))
                {
                    _logger.LogWarning("ConnectionString Development vacía, usando CX como fallback");
                    connectionString = _configuration.GetConnectionString("CX");
                }

                return connectionString;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener cadena de conexión: {ex.Message}");
                return _configuration.GetConnectionString("Development");
            }
        }

        // ==========================
        // VISTA PRINCIPAL
        // ==========================
        [HttpGet]
        public IActionResult ReporteInmuebleVisita()
        {
            try
            {
                CargarEstados();
                return View(new DataTable());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en ReporteInmuebleVisita: {ex.Message}");
                ViewBag.Error = "Error al cargar la página: " + ex.Message;
                return View(new DataTable());
            }
        }

        private void CargarEstados()
        {
            DataTable estados = new DataTable();

            try
            {
                using (MySqlConnection cn = new MySqlConnection(_connectionString))
                {
                    string sql = @"
                        SELECT DISTINCT
                            UPPER(TRIM(estado)) AS estado
                        FROM cginmuebles
                        WHERE estado IS NOT NULL
                          AND TRIM(estado) <> ''
                        ORDER BY estado;
                    ";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                    da.Fill(estados);
                }

                ViewBag.Estados = estados;
                _logger.LogInformation($"Estados cargados: {estados.Rows.Count}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en CargarEstados: {ex.Message}");
                ViewBag.Estados = new DataTable();
                ViewBag.ErrorEstados = "Error al cargar estados: " + ex.Message;
            }
        }

        // ==========================
        // OBTENER TODOS LOS INMUEBLES
        // ==========================
        [HttpGet]
        public JsonResult GetTodosInmuebles()
        {
            List<object> lista = new List<object>();

            try
            {
                using (MySqlConnection cn = new MySqlConnection(_connectionString))
                {
                    string sql = @"
                        SELECT
                            id_inmueble,
                            CONCAT(
                                TRIM(
                                    CONCAT_WS(' ',
                                        NULLIF(foliogenerico,''),
                                        NULLIF(municipio,''),
                                        NULLIF(colonia,'')
                                    )
                                ),
                                ' (', estado, ')'
                            ) AS nombre
                        FROM cginmuebles
                        WHERE estado IS NOT NULL
                          AND TRIM(estado) <> ''
                        ORDER BY foliogenerico;
                    ";

                    MySqlCommand cmd = new MySqlCommand(sql, cn);
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new
                            {
                                id = dr["id_inmueble"].ToString(),
                                text = dr["nombre"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetTodosInmuebles: {ex.Message}");
            }

            return Json(lista);
        }

        // ==========================
        // BUSCADOR DE INMUEBLES POR ESTADO
        // ==========================
        [HttpGet]
        public JsonResult GetInmueblesPorEstado(string estado)
        {
            List<object> lista = new List<object>();

            try
            {
                using (MySqlConnection cn = new MySqlConnection(_connectionString))
                {
                    string sql = @"
                        SELECT
                            id_inmueble,
                            CONCAT(
                                TRIM(
                                    CONCAT_WS(' ',
                                        NULLIF(foliogenerico,''),
                                        NULLIF(municipio,''),
                                        NULLIF(colonia,'')
                                    )
                                ),
                                ' (', estado, ')'
                            ) AS nombre
                        FROM cginmuebles
                        WHERE estado = @estado
                        ORDER BY foliogenerico;
                    ";

                    MySqlCommand cmd = new MySqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@estado", estado);

                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new
                            {
                                id = dr["id_inmueble"].ToString(),
                                text = dr["nombre"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetInmueblesPorEstado: {ex.Message}");
            }

            return Json(lista);
        }

        // ==========================
        // REPORTE DE VISITAS CON FILTROS DE FECHA
        // ==========================
        [HttpGet]
        public JsonResult GetReporteVisitas(string estado, string idInmueble, string fechaInicio, string fechaFin)
        {
            List<object> lista = new List<object>();

            try
            {
                using (MySqlConnection con = new MySqlConnection(_connectionString))
                {
                    con.Open();

                    var query = new StringBuilder(@"
                SELECT
                    CASE 
                        WHEN fv.estatus_visita = 1 THEN 'En proceso'
                        WHEN fv.estatus_visita = 2 THEN 'Sin acceso'
                        WHEN fv.estatus_visita = 3 THEN 'Finalizado'
                        ELSE 'Pendiente'
                    END AS Estatus,
                    fv.numero_ticket AS Ticket,
                    IFNULL(cg.folioinmueble, '') AS Folio,
                    IFNULL(cg.estado, '') AS Estado,
                    IFNULL(cg.municipio, '') AS Municipio,
                    IFNULL(cg.colonia, '') AS Colonia,
                    DATE_FORMAT(fv.fecha_visita, '%d/%m/%Y') AS FechaVisita,
                    CASE 
                        WHEN fv.fechaAlta = '1900-01-01' OR fv.fechaAlta IS NULL THEN ''
                        ELSE DATE_FORMAT(fv.fechaAlta, '%d/%m/%Y')
                    END AS FechaAlta,
                    -- ==========================================================
                    -- ESTATUS DEL SERVICIO (id_estatus_servicio)
                    -- ==========================================================
                    CASE 
                        WHEN fv.id_estatus_servicio = 1 THEN 'Atendido'
                        WHEN fv.id_estatus_servicio = 2 THEN 'Cancelado'
                        WHEN fv.id_estatus_servicio = 0 OR fv.id_estatus_servicio IS NULL THEN ''
                        ELSE ''
                    END AS EstatusServicio,
                    -- ==========================================================
                    -- STATUS (activo/inactivo)
                    -- ==========================================================
                    CASE 
                        WHEN fv.status = 1 THEN 'Activo'
                        WHEN fv.status = 0 THEN 'Inactivo'
                        ELSE 'Activo'
                    END AS Status,
                    -- ==========================================================
                    -- NOMBRE DEL SERVICIO PRINCIPAL
                    -- ==========================================================
                    COALESCE(
                        (SELECT ts.nombre_tipo_servicio 
                         FROM fm_visitaservicio vs 
                         LEFT JOIN fm_tipo_servicio ts ON vs.id_tipo_servicio = ts.id_tipo_servicio
                         WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                           AND vs.status_visitaservicio = 1
                         ORDER BY vs.idvisitaservicio LIMIT 1),
                        s.nombre_servicio
                    ) AS Servicio,
                    -- ==========================================================
                    -- ID DE LA VISITA (para enlaces)
                    -- ==========================================================
                    fv.id_inmueblevisita AS IdVisita
                FROM fm_inmueblevisita fv
                INNER JOIN cginmuebles cg ON fv.id_inmueble = cg.id_inmueble
                LEFT JOIN fm_servicio s ON fv.id_servicio = s.id_servicio
                WHERE fv.fecha_visita IS NOT NULL
                  AND fv.fecha_visita != '1900-01-01 00:00:00'
                  AND fv.status = 1
            ");

                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = con;

                    if (!string.IsNullOrEmpty(estado))
                    {
                        query.Append(" AND cg.estado = @estado");
                        cmd.Parameters.AddWithValue("@estado", estado);
                    }

                    if (!string.IsNullOrEmpty(idInmueble))
                    {
                        query.Append(" AND cg.id_inmueble = @idInmueble");
                        cmd.Parameters.AddWithValue("@idInmueble", idInmueble);
                    }

                    if (!string.IsNullOrEmpty(fechaInicio))
                    {
                        query.Append(" AND DATE(fv.fecha_visita) >= @fechaInicio");
                        cmd.Parameters.AddWithValue("@fechaInicio", DateTime.Parse(fechaInicio).ToString("yyyy-MM-dd"));
                    }

                    if (!string.IsNullOrEmpty(fechaFin))
                    {
                        query.Append(" AND DATE(fv.fecha_visita) <= @fechaFin");
                        cmd.Parameters.AddWithValue("@fechaFin", DateTime.Parse(fechaFin).ToString("yyyy-MM-dd"));
                    }

                    query.Append(" ORDER BY fv.fecha_visita DESC");

                    cmd.CommandText = query.ToString();

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string Limpiar(object valor)
                            {
                                if (valor == null) return "";
                                string v = valor.ToString().Trim();
                                if (v == "0" || v == "..." || v == "…..") return "";
                                return v;
                            }

                            lista.Add(new
                            {
                                estatus = Limpiar(dr["Estatus"]),
                                estatusServicio = Limpiar(dr["EstatusServicio"]),
                                ticket = Limpiar(dr["Ticket"]),
                                folio = Limpiar(dr["Folio"]),
                                estado = Limpiar(dr["Estado"]),
                                municipio = Limpiar(dr["Municipio"]),
                                colonia = Limpiar(dr["Colonia"]),
                                fechaVisita = Limpiar(dr["FechaVisita"]),
                                fechaAlta = Limpiar(dr["FechaAlta"]),
                                status = Limpiar(dr["Status"]),
                                servicio = Limpiar(dr["Servicio"]),
                                idVisita = Limpiar(dr["IdVisita"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetReporteVisitas: {ex.Message}");
                _logger.LogError($"StackTrace: {ex.StackTrace}");
            }

            return Json(lista);
        }
        private string ObtenerTicketDesdeJson(string idInmueble)
        {
            try
            {
                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "NuevoRegistro.json"
                );

                if (!System.IO.File.Exists(path))
                    return "";

                string jsonStr = System.IO.File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(jsonStr))
                    return "";

                var json = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonStr);
                if (json == null)
                    return "";

                if (!json.ContainsKey("id_inmueble"))
                    return "";

                if (json["id_inmueble"]?.ToString() != idInmueble)
                    return "";

                if (!json.ContainsKey("numero_ticket"))
                    return "";

                string ticket = json["numero_ticket"]?.ToString().Trim();
                return ticket == "0" ? "" : ticket;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en ObtenerTicketDesdeJson: {ex.Message}");
                return "";
            }
        }

        // ==========================
        // EXPORTAR EXCEL CON FILTROS Y SERVICIOS - CORREGIDO
        // ==========================
        [HttpGet]
        public IActionResult ExportarReporteVisitas(string estado, string idInmueble, string fechaInicio, string fechaFin)
        {
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection con = new MySqlConnection(_connectionString))
                {
                    con.Open();

                    var query = new StringBuilder(@"
                        SELECT 
                            fv.id_inmueble AS IdInmueble,
                            fv.id_inmueblevisita AS IdInmuebleVisita,
                            CASE 
                                WHEN fv.estatus_visita = 1 THEN 'En proceso'
                                WHEN fv.estatus_visita = 2 THEN 'Sin acceso'
                                WHEN fv.estatus_visita = 3 THEN 'Finalizado'
                                ELSE 'Pendiente'
                            END AS EstatusVisita,
                            fv.numero_ticket AS Ticket,
                            -- Estatus del Servicio (id_estatus_servicio) - SIN selección = vacío
                            CASE 
                                WHEN fv.id_estatus_servicio = 1 THEN 'Atendido'
                                WHEN fv.id_estatus_servicio = 2 THEN 'Cancelado'
                                WHEN fv.id_estatus_servicio = 0 OR fv.id_estatus_servicio IS NULL THEN ''
                                ELSE ''
                            END AS EstatusServicio,
                            COALESCE(
                                (SELECT ts.nombre_tipo_servicio 
                                 FROM fm_visitaservicio vs 
                                 LEFT JOIN fm_tipo_servicio ts ON vs.id_tipo_servicio = ts.id_tipo_servicio
                                 WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                                   AND vs.status_visitaservicio = 1
                                 ORDER BY vs.idvisitaservicio LIMIT 1),
                                (SELECT s.nombre_servicio 
                                 FROM fm_servicio s 
                                 WHERE s.id_servicio = fv.id_servicio)
                            ) AS NombreTipoServicio,
                            IFNULL(cg.folioinmueble, '') AS FolioInm,
                            DATE_FORMAT(fv.fecha_visita, '%d/%m/%Y') AS FechaVisita,
                            IFNULL(cg.estado, '') AS Estado,
                            IFNULL(cg.municipio, '') AS Municipio,
                            IFNULL(cg.calle, '') AS Calle,
                            IFNULL(cg.noext, '') AS NoExt,
                            IFNULL(cg.colonia, '') AS Colonia,
                            IFNULL(cg.cp, '') AS CP,
                            IFNULL(cg.latitud, '') AS Latitud,
                            IFNULL(cg.longitud, '') AS Longitud,
                            IFNULL(cg.link_maps, '') AS LinkMaps,
                            IFNULL(cg.estatusposesion, '') AS EstatusPosesion,
                            IFNULL(fv.agua_toma, '') AS AguaToma,
                            IFNULL(fv.medidor, '') AS Medidor,
                            IFNULL(fv.invadido, '') AS Invadido,
                            IFNULL(fv.desocupado, '') AS Desocupado,
                            IFNULL(fv.tipificacion, '') AS Tipificacion,
                            IFNULL(fv.anuncio, '') AS Anuncio,
                            IFNULL(fv.comentario, '') AS Comentario,
                            IFNULL(fv.especial, '') AS Especial,
                            IFNULL(fv.observaciones, '') AS Observaciones,
                            IFNULL(fv.conclusiones, '') AS Conclusiones,
                            CASE 
                                WHEN fv.fechaAlta = '1900-01-01' OR fv.fechaAlta IS NULL THEN ''
                                ELSE DATE_FORMAT(fv.fechaAlta, '%d/%m/%Y')
                            END AS FechaAlta,
                            -- =============================================
                            -- SERVICIO 1 (SOLO ACTIVOS status_visitaservicio = 1)
                            -- =============================================
                            (SELECT ts.nombre_tipo_servicio 
                             FROM fm_visitaservicio vs 
                             LEFT JOIN fm_tipo_servicio ts ON vs.id_tipo_servicio = ts.id_tipo_servicio
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS TipoServicio_1,
                            (SELECT CASE WHEN vs.precio_mayorista = 1 THEN 'Mayorista' ELSE 'Minorista' END 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS PrecioMayorista_1,
                            (SELECT CASE 
                                WHEN vs.unidad_medida = 1 OR vs.unidad_medida = 3 THEN 'Servicio'
                                WHEN vs.unidad_medida = 2 THEN 'm²'
                                WHEN vs.unidad_medida = 4 THEN 'Pieza'
                                WHEN vs.unidad_medida = 5 THEN 'Puerta'
                                WHEN vs.unidad_medida = 6 THEN 'Ventana'
                                WHEN vs.unidad_medida = 22 THEN 'Kilómetro'
                                ELSE vs.unidad_medida
                             END 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS UnidadMedida_1,
                            (SELECT vs.cantidad 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS Cantidad_1,
                            (SELECT vs.precio_unitario 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS PrecioUnitario_1,
                            (SELECT vs.precio_unitariol 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS PrecioUnitarioL_1,
                            (SELECT vs.penalizacion 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS Penalizacion_1,
                            (SELECT vs.precio_penalizacion 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS CostoPenalizacion_1,
                            -- =============================================
                            -- SERVICIO 2 (SOLO ACTIVOS status_visitaservicio = 1)
                            -- =============================================
                            (SELECT ts.nombre_tipo_servicio 
                             FROM fm_visitaservicio vs 
                             LEFT JOIN fm_tipo_servicio ts ON vs.id_tipo_servicio = ts.id_tipo_servicio
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS TipoServicio_2,
                            (SELECT CASE WHEN vs.precio_mayorista = 1 THEN 'Mayorista' ELSE 'Minorista' END 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS PrecioMayorista_2,
                            (SELECT CASE 
                                WHEN vs.unidad_medida = 1 OR vs.unidad_medida = 3 THEN 'Servicio'
                                WHEN vs.unidad_medida = 2 THEN 'm²'
                                WHEN vs.unidad_medida = 4 THEN 'Pieza'
                                WHEN vs.unidad_medida = 5 THEN 'Puerta'
                                WHEN vs.unidad_medida = 6 THEN 'Ventana'
                                WHEN vs.unidad_medida = 22 THEN 'Kilómetro'
                                ELSE vs.unidad_medida
                             END 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS UnidadMedida_2,
                            (SELECT vs.cantidad 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS Cantidad_2,
                            (SELECT vs.precio_unitario 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS PrecioUnitario_2,
                            (SELECT vs.precio_unitariol 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS PrecioUnitarioL_2,
                            (SELECT vs.penalizacion 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS Penalizacion_2,
                            (SELECT vs.precio_penalizacion 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS CostoPenalizacion_2,
                            -- =============================================
                            -- TOTALES
                            -- =============================================
                            (SELECT vs.precio_unitariol 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 0) AS TotalServicio_1,
                            (SELECT vs.precio_unitariol 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1
                             ORDER BY vs.idvisitaservicio LIMIT 1 OFFSET 1) AS TotalServicio_2,
                            (SELECT SUM(vs.precio_unitariol) 
                             FROM fm_visitaservicio vs 
                             WHERE vs.id_inmueblevisita = fv.id_inmueblevisita 
                               AND vs.status_visitaservicio = 1) AS TotalPrecioL
                        FROM fm_inmueblevisita fv
                        INNER JOIN cginmuebles cg ON fv.id_inmueble = cg.id_inmueble
                        WHERE fv.fecha_visita IS NOT NULL
                          AND fv.fecha_visita != '1900-01-01 00:00:00'
                    ");

                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = con;

                    if (!string.IsNullOrEmpty(estado))
                    {
                        query.Append(" AND cg.estado = @estado");
                        cmd.Parameters.AddWithValue("@estado", estado);
                    }

                    if (!string.IsNullOrEmpty(idInmueble))
                    {
                        query.Append(" AND cg.id_inmueble = @idInmueble");
                        cmd.Parameters.AddWithValue("@idInmueble", idInmueble);
                    }

                    if (!string.IsNullOrEmpty(fechaInicio))
                    {
                        query.Append(" AND DATE(fv.fecha_visita) >= @fechaInicio");
                        cmd.Parameters.AddWithValue("@fechaInicio", DateTime.Parse(fechaInicio).ToString("yyyy-MM-dd"));
                    }

                    if (!string.IsNullOrEmpty(fechaFin))
                    {
                        query.Append(" AND DATE(fv.fecha_visita) <= @fechaFin");
                        cmd.Parameters.AddWithValue("@fechaFin", DateTime.Parse(fechaFin).ToString("yyyy-MM-dd"));
                    }

                    query.Append(@"
                        GROUP BY 
                            fv.id_inmueblevisita, 
                            fv.id_inmueble, 
                            fv.numero_ticket, 
                            fv.estatus_visita, 
                            fv.fecha_visita, 
                            fv.fechaAlta, 
                            fv.status,
                            fv.id_estatus_servicio,
                            cg.folioinmueble, 
                            cg.estado, 
                            cg.municipio, 
                            cg.calle, 
                            cg.noext, 
                            cg.colonia, 
                            cg.cp, 
                            cg.latitud, 
                            cg.longitud, 
                            cg.link_maps, 
                            cg.estatusposesion, 
                            fv.agua_toma, 
                            fv.medidor, 
                            fv.invadido, 
                            fv.desocupado, 
                            fv.tipificacion, 
                            fv.anuncio, 
                            fv.comentario, 
                            fv.especial, 
                            fv.observaciones, 
                            fv.conclusiones
                        ORDER BY fv.fecha_visita DESC");

                    cmd.CommandText = query.ToString();
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                // Generar CSV con UTF-8 BOM para que Excel reconozca los acentos
                var csv = new StringBuilder();

                // ============================================================
                // ENCABEZADOS DEL EXCEL (SIN columna Status)
                // ============================================================
                string[] headers = {
                    "IdInmueble", "IdInmuebleVisita", "EstatusVisita", "Ticket", "EstatusServicio",
                    "NombreTipoServicio", "FolioInm", "FechaVisita", "Estado", "Municipio",
                    "Calle", "NoExt", "Colonia", "CP", "Latitud", "Longitud", "LinkMaps",
                    "EstatusPosesion", "AguaToma", "Medidor", "Invadido", "Desocupado", "Tipificacion",
                    "Anuncio", "Comentario", "Especial", "Observaciones", "Conclusiones", "FechaAlta",
                    "TipoServicio_1", "PrecioMayorista_1", "UnidadMedida_1", "Cantidad_1",
                    "PrecioUnitario_1", "PrecioUnitarioL_1", "Penalizacion_1", "CostoPenalizacion_1",
                    "TipoServicio_2", "PrecioMayorista_2", "UnidadMedida_2", "Cantidad_2",
                    "PrecioUnitario_2", "PrecioUnitarioL_2", "Penalizacion_2", "CostoPenalizacion_2",
                    "TotalServicio_1", "TotalServicio_2", "TotalPrecioL"
                };

                csv.AppendLine(string.Join(",", headers));

                foreach (DataRow row in dt.Rows)
                {
                    List<string> campos = new List<string>();

                    foreach (DataColumn col in dt.Columns)
                    {
                        string valor = row[col]?.ToString() ?? "";
                        if (string.IsNullOrEmpty(valor) || valor == "null")
                        {
                            valor = "";
                        }
                        campos.Add("\"" + valor.Replace("\"", "\"\"") + "\"");
                    }

                    csv.AppendLine(string.Join(",", campos));
                }

                byte[] bytes = Encoding.UTF8.GetBytes(csv.ToString());
                byte[] bom = new byte[] { 0xEF, 0xBB, 0xBF };
                byte[] bytesConBOM = new byte[bom.Length + bytes.Length];
                Array.Copy(bom, bytesConBOM, bom.Length);
                Array.Copy(bytes, 0, bytesConBOM, bom.Length, bytes.Length);

                return File(bytesConBOM, "text/csv; charset=utf-8", "Reporte_Visitas_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en ExportarReporteVisitas: {ex.Message}");
                return Content("Error al exportar: " + ex.Message);
            }
        }
    }
}