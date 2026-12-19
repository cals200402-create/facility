using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace WebGestoriaCore.Controllers
{
    public class PermisosController : Controller
    {
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PermisosController> _logger;

        public PermisosController(IConfiguration configuration, ILogger<PermisosController> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _connectionString = GetConnectionString();
            _logger.LogInformation($"PermisosController usando conexión: {_connectionString}");
        }

        private string GetConnectionString()
        {
            try
            {
                bool useAWS = _configuration.GetValue<bool>("AppSettings:UseAWS");
                string connectionString = useAWS
                    ? _configuration.GetConnectionString("AWS")
                    : _configuration.GetConnectionString("Local");

                if (string.IsNullOrEmpty(connectionString))
                    connectionString = _configuration.GetConnectionString("QA");

                if (string.IsNullOrEmpty(connectionString))
                    connectionString = _configuration.GetConnectionString("Development");

                if (string.IsNullOrEmpty(connectionString))
                    connectionString = _configuration.GetConnectionString("CX");

                return connectionString;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener cadena de conexión: {ex.Message}");
                return _configuration.GetConnectionString("Development");
            }
        }

        // ==========================
        // LISTADO PRINCIPAL
        // ==========================
        public IActionResult Index(string buscar)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            u.IdUsuario, 
                            u.Nombre, 
                            u.Apellido1, 
                            u.Apellido2, 
                            u.Username,
                            u.Email,
                            u.Rol,
                            u.Status,
                            (SELECT COUNT(*) FROM cgusuario_menu WHERE IdUsuario = u.IdUsuario) AS CantidadMenus,
                            (SELECT COUNT(*) FROM dtinmuebleusuario WHERE IdUsuario = u.IdUsuario) AS CantidadInmuebles,
                            (SELECT COUNT(*) FROM dtusuariocartera WHERE IdUsuario = u.IdUsuario) AS CantidadCarteras,
                            (SELECT GROUP_CONCAT(CONCAT(IFNULL(I.folioinmueble, 'SIN FOLIO'), ' - ', IFNULL(I.nombre, 'SIN NOMBRE')) SEPARATOR ' | ') 
                             FROM dtinmuebleusuario IU 
                             INNER JOIN cginmuebles I ON IU.IdInmueble = I.id_inmueble 
                             WHERE IU.IdUsuario = u.IdUsuario) AS ListaInmuebles
                        FROM cgusuarios u
                    ";

                    if (!string.IsNullOrEmpty(buscar))
                    {
                        query += @" WHERE u.Nombre LIKE @b 
                                   OR u.Apellido1 LIKE @b 
                                   OR u.Apellido2 LIKE @b 
                                   OR u.Username LIKE @b 
                                   OR u.Email LIKE @b";
                    }

                    query += @" ORDER BY u.Nombre ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(buscar))
                            cmd.Parameters.AddWithValue("@b", "%" + buscar + "%");

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }

                if (dt.Rows.Count == 0)
                    TempData["Info"] = "No hay usuarios registrados en el sistema.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Index: {ex.Message}");
                TempData["Error"] = "Error al cargar usuarios: " + ex.Message;

                dt.Columns.Add("IdUsuario", typeof(int));
                dt.Columns.Add("Nombre", typeof(string));
                dt.Columns.Add("Apellido1", typeof(string));
                dt.Columns.Add("Apellido2", typeof(string));
                dt.Columns.Add("Username", typeof(string));
                dt.Columns.Add("Email", typeof(string));
                dt.Columns.Add("Rol", typeof(string));
                dt.Columns.Add("Status", typeof(int));
                dt.Columns.Add("CantidadMenus", typeof(int));
                dt.Columns.Add("CantidadInmuebles", typeof(int));
                dt.Columns.Add("CantidadCarteras", typeof(int));
                dt.Columns.Add("ListaInmuebles", typeof(string));
            }

            ViewBag.BusquedaActual = buscar;
            return View(dt);
        }

        // ==========================
        // DETAILS
        // ==========================
        public IActionResult Details(int id)
        {
            try
            {
                DataTable usuarioDt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT u.IdUsuario, u.Username, u.Nombre, u.Apellido1, u.Apellido2,
                               u.Email, u.Rol, u.Status, u.Nivel
                        FROM cgusuarios u 
                        WHERE u.IdUsuario = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                            da.Fill(usuarioDt);
                    }
                }

                if (usuarioDt.Rows.Count == 0)
                {
                    TempData["Error"] = "Usuario no encontrado.";
                    return RedirectToAction("Index");
                }

                // Menús
                DataTable menuPermisos = new DataTable();
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(_connectionString))
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand("SPS_UsuarioMenuPermiso", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@p_IdUsuario", id);
                            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                                da.Fill(menuPermisos);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Error al cargar menús: {ex.Message}");
                    menuPermisos = new DataTable();
                    menuPermisos.Columns.Add("IdMenu", typeof(int));
                    menuPermisos.Columns.Add("Nombre", typeof(string));
                    menuPermisos.Columns.Add("checkMenu", typeof(int));
                }

                // ============================================================
                // CARTERAS: solo 49 y 50, con flag Asignada (0/1)
                // ============================================================
                DataTable carteras = new DataTable();
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(_connectionString))
                    {
                        conn.Open();
                        string query = @"
                            SELECT 
                                C.IDCARTERA,
                                C.DESCRIPCIONCARTERA,
                                CASE WHEN UC.IdUsuario IS NULL THEN 0 ELSE 1 END AS Asignada
                            FROM tpcartera C
                            LEFT JOIN dtusuariocartera UC 
                                ON C.IDCARTERA = UC.IdCartera AND UC.IdUsuario = @IdUsuario
                            WHERE C.IDCARTERA IN (49, 50)
                            ORDER BY C.IDCARTERA";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@IdUsuario", id);
                            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                                da.Fill(carteras);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Error al cargar carteras: {ex.Message}");
                    carteras = new DataTable();
                    carteras.Columns.Add("IDCARTERA", typeof(int));
                    carteras.Columns.Add("DESCRIPCIONCARTERA", typeof(string));
                    carteras.Columns.Add("Asignada", typeof(int));
                }

                // Carteras ASIGNADAS (para filtrar inmuebles)
                List<int> carterasIds = new List<int>();
                foreach (DataRow row in carteras.Rows)
                {
                    if (row.Table.Columns.Contains("Asignada") && row["Asignada"].ToString() == "1")
                    {
                        int idCartera = Convert.ToInt32(row["IDCARTERA"]);
                        if (!carterasIds.Contains(idCartera))
                            carterasIds.Add(idCartera);
                    }
                }
                string carterasStr = carterasIds.Count > 0 ? string.Join(",", carterasIds) : "";

                // Inmuebles asignados
                DataTable inmuebles = new DataTable();
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(_connectionString))
                    {
                        conn.Open();
                        string query = @"
                            SELECT I.id_inmueble,
                                   IFNULL(I.folioinmueble, 'SIN FOLIO') AS folioinmueble,
                                   IFNULL(I.nombre, 'SIN NOMBRE') AS nombre,
                                   I.IDCARTERA,
                                   IFNULL(C.DESCRIPCIONCARTERA, 'SIN CARTERA') AS NombreCartera
                            FROM dtinmuebleusuario IU
                            INNER JOIN cginmuebles I ON IU.IdInmueble = I.id_inmueble
                            LEFT JOIN tpcartera C ON I.IDCARTERA = C.IDCARTERA
                            WHERE IU.IdUsuario = @IdUsuario AND I.`status` = 1";

                        if (carterasIds.Count > 0)
                            query += $" AND (I.IDCARTERA IN ({carterasStr}) OR I.IDCARTERA IS NULL)";

                        query += " ORDER BY I.folioinmueble";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@IdUsuario", id);
                            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                                da.Fill(inmuebles);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error al cargar inmuebles: {ex.Message}");
                    inmuebles = new DataTable();
                    inmuebles.Columns.Add("id_inmueble", typeof(long));
                    inmuebles.Columns.Add("folioinmueble", typeof(string));
                    inmuebles.Columns.Add("nombre", typeof(string));
                    inmuebles.Columns.Add("IDCARTERA", typeof(int));
                    inmuebles.Columns.Add("NombreCartera", typeof(string));
                }

                // Inmuebles disponibles
                DataTable inmueblesDisponibles = new DataTable();
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(_connectionString))
                    {
                        conn.Open();
                        string query = @"
                            SELECT I.id_inmueble,
                                   IFNULL(I.folioinmueble, 'SIN FOLIO') AS folioinmueble,
                                   IFNULL(I.nombre, 'SIN NOMBRE') AS nombre,
                                   I.IDCARTERA,
                                   IFNULL(C.DESCRIPCIONCARTERA, 'SIN CARTERA') AS NombreCartera
                            FROM cginmuebles I
                            LEFT JOIN tpcartera C ON I.IDCARTERA = C.IDCARTERA
                            WHERE I.`status` = 1
                              AND I.id_inmueble NOT IN (SELECT IdInmueble FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario)";

                        if (carterasIds.Count > 0)
                            query += $" AND (I.IDCARTERA IN ({carterasStr}) OR I.IDCARTERA IS NULL)";

                        query += " ORDER BY I.folioinmueble";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@IdUsuario", id);
                            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                                da.Fill(inmueblesDisponibles);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Error al cargar inmuebles disponibles: {ex.Message}");
                    inmueblesDisponibles = new DataTable();
                    inmueblesDisponibles.Columns.Add("id_inmueble", typeof(long));
                    inmueblesDisponibles.Columns.Add("folioinmueble", typeof(string));
                    inmueblesDisponibles.Columns.Add("nombre", typeof(string));
                    inmueblesDisponibles.Columns.Add("IDCARTERA", typeof(int));
                    inmueblesDisponibles.Columns.Add("NombreCartera", typeof(string));
                }

                ViewBag.MenuPermisos = menuPermisos;
                ViewBag.Carteras = carteras;
                ViewBag.Inmuebles = inmuebles;
                ViewBag.InmueblesDisponibles = inmueblesDisponibles;
                ViewBag.IdUsuario = id;
                ViewBag.HasData = true;
                ViewBag.TotalInmuebles = inmuebles.Rows.Count;

                return View(usuarioDt.Rows[0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Details: {ex.Message}");
                TempData["Error"] = "Error al cargar detalles: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ==========================
        // AGREGAR TODOS LOS INMUEBLES (masivo)
        // ⭐ CORREGIDO: Insertamos directo por el ID de la cartera para no fallar con folios repetidos
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AgregarTodosInmuebles(int IdUsuario, int idCarteraFiltro)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    // Si nos mandan el ID de la cartera, solo insertamos los de esa cartera.
                    string insertQuery = @"
                        INSERT INTO dtinmuebleusuario (IdUsuario, IdInmueble)
                        SELECT @IdUsuario, I.id_inmueble
                        FROM cginmuebles I
                        WHERE I.`status` = 1
                          AND I.IDCARTERA = @idCarteraFiltro
                          AND I.id_inmueble NOT IN (SELECT IdInmueble FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario)";

                    using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        insertCmd.Parameters.AddWithValue("@idCarteraFiltro", idCarteraFiltro);

                        int insertados = insertCmd.ExecuteNonQuery();

                        string nombreCartera = idCarteraFiltro == 50 ? "BBVA ADJUDICADOS 2026" : "BBVA ADJUDICADOS";
                        TempData["Success"] = $"Se agregaron {insertados} inmuebles de la cartera {nombreCartera} al usuario.";
                    }
                }

                return RedirectToAction("Details", new { id = IdUsuario });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en AgregarTodosInmuebles: {ex.Message}");
                TempData["Error"] = "Error al agregar todos los inmuebles: " + ex.Message;
                return RedirectToAction("Details", new { id = IdUsuario });
            }
        }

        // ==========================
        // QUITAR TODOS LOS INMUEBLES
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuitarTodosInmuebles(int IdUsuario)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (MySqlCommand deleteCmd = new MySqlCommand("DELETE FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario", conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        int eliminados = deleteCmd.ExecuteNonQuery();
                        TempData["Success"] = $"Se eliminaron {eliminados} inmuebles del usuario.";
                    }
                }

                return RedirectToAction("Details", new { id = IdUsuario });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en QuitarTodosInmuebles: {ex.Message}");
                TempData["Error"] = "Error al quitar todos los inmuebles: " + ex.Message;
                return RedirectToAction("Details", new { id = IdUsuario });
            }
        }

        // ==========================
        // AGREGAR UN INMUEBLE
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AgregarInmueble(int IdUsuario, int IdInmueble)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    List<int> carterasUsuario = new List<int>();
                    using (MySqlCommand cmdCarteras = new MySqlCommand("SELECT IdCartera FROM dtusuariocartera WHERE IdUsuario = @IdUsuario", conn))
                    {
                        cmdCarteras.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        using (MySqlDataReader reader = cmdCarteras.ExecuteReader())
                            while (reader.Read()) carterasUsuario.Add(Convert.ToInt32(reader["IdCartera"]));
                    }

                    if (carterasUsuario.Count > 0)
                    {
                        using (MySqlCommand cmdCartera = new MySqlCommand("SELECT IDCARTERA FROM cginmuebles WHERE id_inmueble = @IdInmueble AND status = 1", conn))
                        {
                            cmdCartera.Parameters.AddWithValue("@IdInmueble", IdInmueble);
                            object result = cmdCartera.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                int idCartera = Convert.ToInt32(result);
                                if (!carterasUsuario.Contains(idCartera))
                                {
                                    TempData["Error"] = "El inmueble no pertenece a una cartera asignada al usuario.";
                                    return RedirectToAction("Details", new { id = IdUsuario });
                                }
                            }
                        }
                    }

                    using (MySqlCommand checkCmd = new MySqlCommand("SELECT COUNT(*) FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario AND IdInmueble = @IdInmueble", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        checkCmd.Parameters.AddWithValue("@IdInmueble", IdInmueble);
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            TempData["Error"] = "El inmueble ya está asignado a este usuario.";
                            return RedirectToAction("Details", new { id = IdUsuario });
                        }
                    }

                    using (MySqlCommand insertCmd = new MySqlCommand("INSERT INTO dtinmuebleusuario (IdUsuario, IdInmueble) VALUES (@IdUsuario, @IdInmueble)", conn))
                    {
                        insertCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        insertCmd.Parameters.AddWithValue("@IdInmueble", IdInmueble);
                        insertCmd.ExecuteNonQuery();
                    }
                }

                TempData["Success"] = "Inmueble asignado correctamente al usuario.";
                return RedirectToAction("Details", new { id = IdUsuario });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en AgregarInmueble: {ex.Message}");
                TempData["Error"] = "Error al asignar inmueble: " + ex.Message;
                return RedirectToAction("Details", new { id = IdUsuario });
            }
        }

        // ==========================
        // QUITAR UN INMUEBLE
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuitarInmueble(int IdUsuario, int IdInmueble)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (MySqlCommand deleteCmd = new MySqlCommand("DELETE FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario AND IdInmueble = @IdInmueble", conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        deleteCmd.Parameters.AddWithValue("@IdInmueble", IdInmueble);
                        deleteCmd.ExecuteNonQuery();
                    }
                }

                TempData["Success"] = "Inmueble removido correctamente del usuario.";
                return RedirectToAction("Details", new { id = IdUsuario });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en QuitarInmueble: {ex.Message}");
                TempData["Error"] = "Error al remover inmueble: " + ex.Message;
                return RedirectToAction("Details", new { id = IdUsuario });
            }
        }

        // ==========================
        // ASIGNAR MÚLTIPLES INMUEBLES (AJAX)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult AsignarInmuebles(int IdUsuario, int[] inmueblesIds)
        {
            try
            {
                if (inmueblesIds == null || inmueblesIds.Length == 0)
                {
                    var raw = Request.Form["inmueblesIds[]"];
                    if (raw.Count > 0)
                    {
                        inmueblesIds = raw
                            .Where(x => int.TryParse(x, out _))
                            .Select(int.Parse)
                            .ToArray();
                    }
                }

                if (inmueblesIds == null || inmueblesIds.Length == 0)
                    return Json(new { success = false, message = "No se seleccionaron inmuebles." });

                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    List<int> carterasUsuario = new List<int>();
                    using (MySqlCommand cmdCarteras = new MySqlCommand("SELECT IdCartera FROM dtusuariocartera WHERE IdUsuario = @IdUsuario", conn))
                    {
                        cmdCarteras.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                        using (MySqlDataReader reader = cmdCarteras.ExecuteReader())
                            while (reader.Read()) carterasUsuario.Add(Convert.ToInt32(reader["IdCartera"]));
                    }

                    int totalAsignados = 0;
                    foreach (int idInmueble in inmueblesIds)
                    {
                        if (carterasUsuario.Count > 0)
                        {
                            using (MySqlCommand cmdCartera = new MySqlCommand("SELECT IDCARTERA FROM cginmuebles WHERE id_inmueble = @IdInmueble AND status = 1", conn))
                            {
                                cmdCartera.Parameters.AddWithValue("@IdInmueble", idInmueble);
                                object result = cmdCartera.ExecuteScalar();
                                if (result != null && result != DBNull.Value)
                                {
                                    int idCartera = Convert.ToInt32(result);
                                    if (!carterasUsuario.Contains(idCartera)) continue;
                                }
                            }
                        }

                        using (MySqlCommand checkCmd = new MySqlCommand("SELECT COUNT(*) FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario AND IdInmueble = @IdInmueble", conn))
                        {
                            checkCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                            checkCmd.Parameters.AddWithValue("@IdInmueble", idInmueble);
                            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0) continue;
                        }

                        using (MySqlCommand insertCmd = new MySqlCommand("INSERT INTO dtinmuebleusuario (IdUsuario, IdInmueble) VALUES (@IdUsuario, @IdInmueble)", conn))
                        {
                            insertCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                            insertCmd.Parameters.AddWithValue("@IdInmueble", idInmueble);
                            insertCmd.ExecuteNonQuery();
                            totalAsignados++;
                        }
                    }

                    if (totalAsignados == 0)
                        return Json(new { success = false, message = "Todos los inmuebles seleccionados ya estaban asignados o no pertenecen a tus carteras." });

                    return Json(new { success = true, message = $"{totalAsignados} inmuebles asignados correctamente." });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en AsignarInmuebles: {ex.Message}");
                return Json(new { success = false, message = "Error al asignar inmuebles: " + ex.Message });
            }
        }

        // ==========================
        // GUARDAR PERMISOS DE MENÚ
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GuardarPermisosMenu(int IdUsuario, string[] menus)
        {
            try
            {
                if (IdUsuario <= 0)
                {
                    TempData["Error"] = "IdUsuario inválido.";
                    return RedirectToAction("Index");
                }

                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            using (MySqlCommand deleteCmd = new MySqlCommand("DELETE FROM cgusuario_menu WHERE IdUsuario = @IdUsuario", conn, tx))
                            {
                                deleteCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                                deleteCmd.ExecuteNonQuery();
                            }

                            if (menus != null && menus.Length > 0)
                            {
                                foreach (string menuId in menus)
                                {
                                    if (int.TryParse(menuId, out int idMenu))
                                    {
                                        using (MySqlCommand insertCmd = new MySqlCommand("INSERT INTO cgusuario_menu (IdUsuario, IdMenu) VALUES (@IdUsuario, @IdMenu)", conn, tx))
                                        {
                                            insertCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                                            insertCmd.Parameters.AddWithValue("@IdMenu", idMenu);
                                            insertCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                TempData["Success"] = "Permisos de menú actualizados correctamente.";
                return RedirectToAction("Details", new { id = IdUsuario });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GuardarPermisosMenu: {ex.Message}");
                TempData["Error"] = "Error al guardar permisos de menú: " + ex.Message;
                return RedirectToAction("Details", new { id = IdUsuario });
            }
        }

        // ==========================
        // GUARDAR PERMISOS DE CARTERA
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GuardarCarteras(int IdUsuario, string[] carteras)
        {
            try
            {
                if (IdUsuario <= 0)
                {
                    TempData["Error"] = "IdUsuario inválido. No se guardaron las carteras.";
                    return RedirectToAction("Index");
                }

                int totalInsertadas = 0;
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            using (MySqlCommand deleteCmd = new MySqlCommand("DELETE FROM dtusuariocartera WHERE IdUsuario = @IdUsuario", conn, tx))
                            {
                                deleteCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                                deleteCmd.ExecuteNonQuery();
                            }

                            if (carteras != null && carteras.Length > 0)
                            {
                                foreach (string carteraId in carteras)
                                {
                                    if (int.TryParse(carteraId, out int idCartera) && idCartera > 0)
                                    {
                                        using (MySqlCommand insertCmd = new MySqlCommand("INSERT INTO dtusuariocartera (IdUsuario, IdCartera) VALUES (@IdUsuario, @IdCartera)", conn, tx))
                                        {
                                            insertCmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                                            insertCmd.Parameters.AddWithValue("@IdCartera", idCartera);
                                            insertCmd.ExecuteNonQuery();
                                            totalInsertadas++;
                                        }
                                    }
                                }
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                TempData["Success"] = $"Carteras asignadas correctamente ({totalInsertadas}).";
                return RedirectToAction("Details", new { id = IdUsuario });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GuardarCarteras: {ex.Message}");
                TempData["Error"] = "Error al guardar carteras: " + ex.Message;
                return RedirectToAction("Details", new { id = IdUsuario });
            }
        }

        // ==========================
        // ELIMINAR USUARIO Y SUS PERMISOS
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarUsuario(int IdUsuario)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (var table in new[] { "cgusuario_menu", "dtusuariocartera", "dtinmuebleusuario", "cgusuarios" })
                            {
                                string query = table == "cgusuarios"
                                    ? "DELETE FROM cgusuarios WHERE IdUsuario = @IdUsuario"
                                    : $"DELETE FROM {table} WHERE IdUsuario = @IdUsuario";

                                using (MySqlCommand cmd = new MySqlCommand(query, conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                TempData["Success"] = "Usuario y todos sus permisos eliminados correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en EliminarUsuario: {ex.Message}");
                TempData["Error"] = "Error al eliminar usuario: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ==========================
        // AJAX: INMUEBLES POR CARTERA
        // ==========================
        [HttpGet]
        public JsonResult GetInmueblesByCartera(int idCartera, int idUsuario)
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT I.id_inmueble, I.folioinmueble, I.nombre, I.IDCARTERA
                        FROM cginmuebles I
                        WHERE I.`status` = 1
                          AND I.IDCARTERA = @IdCartera
                          AND I.id_inmueble NOT IN (SELECT IdInmueble FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario)
                        ORDER BY I.folioinmueble";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdCartera", idCartera);
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }

                var result = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    result.Add(new
                    {
                        id = row["id_inmueble"].ToString(),
                        text = row["folioinmueble"].ToString() + " - " + row["nombre"].ToString()
                    });
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetInmueblesByCartera: {ex.Message}");
                return Json(new List<object>());
            }
        }

        // ==========================
        // AJAX: INMUEBLES DEL USUARIO
        // ==========================
        [HttpGet]
        public JsonResult GetInmueblesByUsuario(int idUsuario)
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT I.id_inmueble, I.folioinmueble, I.nombre, I.IDCARTERA
                        FROM dtinmuebleusuario IU
                        INNER JOIN cginmuebles I ON IU.IdInmueble = I.id_inmueble
                        WHERE IU.IdUsuario = @IdUsuario AND I.`status` = 1
                        ORDER BY I.folioinmueble";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }

                var result = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    result.Add(new
                    {
                        id = row["id_inmueble"].ToString(),
                        text = row["folioinmueble"].ToString() + " - " + row["nombre"].ToString(),
                        folio = row["folioinmueble"].ToString(),
                        nombre = row["nombre"].ToString()
                    });
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetInmueblesByUsuario: {ex.Message}");
                return Json(new List<object>());
            }
        }

        // ==========================
        // AJAX: INMUEBLES DISPONIBLES
        // ==========================
        [HttpGet]
        public JsonResult GetInmueblesDisponibles(int idCartera, int idUsuario)
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    List<int> carterasUsuario = new List<int>();
                    using (MySqlCommand cmdCart = new MySqlCommand("SELECT IdCartera FROM dtusuariocartera WHERE IdUsuario = @IdUsuario", conn))
                    {
                        cmdCart.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        using (MySqlDataReader reader = cmdCart.ExecuteReader())
                            while (reader.Read()) carterasUsuario.Add(Convert.ToInt32(reader["IdCartera"]));
                    }

                    string query = @"
                        SELECT I.id_inmueble, I.folioinmueble, I.nombre, I.IDCARTERA
                        FROM cginmuebles I
                        WHERE I.`status` = 1
                          AND I.id_inmueble NOT IN (SELECT IdInmueble FROM dtinmuebleusuario WHERE IdUsuario = @IdUsuario)";

                    if (idCartera > 0)
                        query += " AND I.IDCARTERA = @IdCartera";
                    else if (carterasUsuario.Count > 0)
                        query += $" AND (I.IDCARTERA IN ({string.Join(",", carterasUsuario)}) OR I.IDCARTERA IS NULL)";

                    query += " ORDER BY I.folioinmueble";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        if (idCartera > 0)
                            cmd.Parameters.AddWithValue("@IdCartera", idCartera);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }

                var result = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    result.Add(new
                    {
                        id = row["id_inmueble"].ToString(),
                        text = row["folioinmueble"].ToString() + " - " + row["nombre"].ToString()
                    });
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetInmueblesDisponibles: {ex.Message}");
                return Json(new List<object>());
            }
        }

        // ==========================
        // AJAX: CARTERAS DISPONIBLES
        // ==========================
        [HttpGet]
        public JsonResult GetCarterasDisponibles(int idUsuario)
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    // ⭐ Solo 49 y 50, y que el usuario NO tenga asignadas
                    string query = @"
                        SELECT IDCARTERA as Id, DESCRIPCIONCARTERA as NombreCartera
                        FROM tpcartera
                        WHERE IDCARTERA IN (49, 50)
                          AND IDCARTERA NOT IN (SELECT IdCartera FROM dtusuariocartera WHERE IdUsuario = @IdUsuario)
                        ORDER BY IDCARTERA";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }

                var result = new List<object>();
                foreach (DataRow row in dt.Rows)
                {
                    result.Add(new
                    {
                        id = row["Id"].ToString(),
                        text = row["NombreCartera"].ToString()
                    });
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetCarterasDisponibles: {ex.Message}");
                return Json(new List<object>());
            }
        }

        public IActionResult Test()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    return Content($"✅ Conexión exitosa! Servidor: {conn.ServerVersion}");
                }
            }
            catch (Exception ex)
            {
                return Content($"❌ Error de conexión: {ex.Message}");
            }
        }
    }
}