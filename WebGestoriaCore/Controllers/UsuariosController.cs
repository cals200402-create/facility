using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using Microsoft.AspNetCore.Http;

namespace WebGestoriaCore.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(IConfiguration configuration, ILogger<UsuariosController> logger)
        {
            _configuration = configuration;
            _logger = logger;

            _connectionString = GetConnectionString();

            _logger.LogInformation($"UsuariosController usando conexión: {_connectionString}");
        }

        private string GetConnectionString()
        {
            try
            {
                bool useAWS = _configuration.GetValue<bool>("AppSettings:UseAWS");

                _logger.LogInformation($"UsuariosController - UseAWS: {useAWS}");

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

                _logger.LogInformation($"UsuariosController - ConnectionString final: {connectionString}");

                return connectionString;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener cadena de conexión: {ex.Message}");
                return _configuration.GetConnectionString("Development");
            }
        }

        // --- MÉTODOS DE PRUEBA ---

        public IActionResult TestConnection()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    return Content($"✅ Conexión exitosa a MySQL! Servidor: {conn.ServerVersion}");
                }
            }
            catch (Exception ex)
            {
                return Content($"❌ Error de conexión: {ex.Message}");
            }
        }

        public IActionResult DebugConnections()
        {
            var info = new
            {
                UseAWS = _configuration.GetValue<bool>("AppSettings:UseAWS"),
                AWS = _configuration.GetConnectionString("AWS"),
                Local = _configuration.GetConnectionString("Local"),
                QA = _configuration.GetConnectionString("QA"),
                Development = _configuration.GetConnectionString("Development"),
                CX = _configuration.GetConnectionString("CX"),
                ConnectionStringActual = _connectionString
            };

            return Json(info);
        }

        // --- ACCIONES DEL CONTROLADOR ---

        public IActionResult Index(string buscar)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    string query = "SELECT IdUsuario, Username, Nombre, Apellido1, Apellido2, Rol, Email, Status FROM cgusuarios ";

                    if (!string.IsNullOrEmpty(buscar))
                    {
                        query += " WHERE Nombre LIKE @b OR Username LIKE @b OR Email LIKE @b OR Apellido1 LIKE @b";
                    }

                    query += " ORDER BY Nombre ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(buscar))
                        {
                            cmd.Parameters.AddWithValue("@b", "%" + buscar + "%");
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                if (dt.Rows.Count == 0 && string.IsNullOrEmpty(buscar))
                {
                    TempData["Info"] = "No hay usuarios registrados. ¡Crea tu primer usuario!";
                }
                else if (dt.Rows.Count == 0 && !string.IsNullOrEmpty(buscar))
                {
                    TempData["Info"] = "No se encontraron usuarios con ese criterio de búsqueda.";
                }
            }
            catch (MySqlException ex)
            {
                _logger.LogError($"Error de MySQL en Index: {ex.Message}");
                TempData["Error"] = $"Error de MySQL: {ex.Message}";

                dt.Columns.Add("IdUsuario", typeof(int));
                dt.Columns.Add("Username", typeof(string));
                dt.Columns.Add("Nombre", typeof(string));
                dt.Columns.Add("Apellido1", typeof(string));
                dt.Columns.Add("Apellido2", typeof(string));
                dt.Columns.Add("Rol", typeof(string));
                dt.Columns.Add("Email", typeof(string));
                dt.Columns.Add("Status", typeof(int));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error general en Index: {ex.Message}");
                TempData["Error"] = $"Error general: {ex.Message}";

                dt.Columns.Add("IdUsuario", typeof(int));
                dt.Columns.Add("Username", typeof(string));
                dt.Columns.Add("Nombre", typeof(string));
                dt.Columns.Add("Apellido1", typeof(string));
                dt.Columns.Add("Apellido2", typeof(string));
                dt.Columns.Add("Rol", typeof(string));
                dt.Columns.Add("Email", typeof(string));
                dt.Columns.Add("Status", typeof(int));
            }

            ViewBag.BusquedaActual = buscar;
            return View(dt);
        }

        // ==========================================
        // CREATE - GET
        // ==========================================
        public IActionResult Create()
        {
            return View();
        }

        // ==========================================
        // CREATE - POST
        // Usa el SP usuariosInsert que cifra con AES_ENCRYPT(Password,'Lomelin')
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IFormCollection form)
        {
            try
            {
                // Validaciones básicas
                if (string.IsNullOrEmpty(form["Username"]) || string.IsNullOrEmpty(form["Password"]))
                {
                    ViewBag.Error = "El nombre de usuario y la contraseña son obligatorios.";
                    return View();
                }

                // Verificar que el usuario no exista
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM cgusuarios WHERE Username = @U";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@U", form["Username"].ToString().Trim());
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            ViewBag.Error = $"El usuario '{form["Username"]}' ya existe en el sistema.";
                            return View();
                        }
                    }
                }

                // Parseo seguro (evita FormatException si llega texto o vacío)
                int nivel = 1;
                int.TryParse(form["Nivel"].ToString(), out nivel);

                int cancelarCFDI = 0;
                int.TryParse(form["CancelarCFDI"].ToString(), out cancelarCFDI);

                long nuevoId = 0;
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand("usuariosInsert", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Username", form["Username"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@Nombre", form["Nombre"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@Apellido1", form["Apellido1"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@Apellido2", form["Apellido2"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@Password", form["Password"].ToString());   // el SP la cifra con AES
                        cmd.Parameters.AddWithValue("@Nivel", nivel.ToString());                // el SP lo recibe como VARCHAR
                        cmd.Parameters.AddWithValue("@Puesto", form["Puesto"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@Telefono", form["Telefono"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@Email", form["Email"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@CancelarCFDI", cancelarCFDI);
                        cmd.Parameters.AddWithValue("@Rol", string.IsNullOrEmpty(form["Rol"]) ? "Usuario interno" : form["Rol"].ToString());

                        nuevoId = Convert.ToInt64(cmd.ExecuteScalar());
                    }
                }

                TempData["Success"] = $"Usuario '{form["Username"]}' creado correctamente.";
                return RedirectToAction("Index");
            }
            catch (MySqlException ex)
            {
                _logger.LogError($"Error de MySQL en Create: {ex.Message}");
                ViewBag.Error = $"Error de base de datos: {ex.Message}";
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en Create");
                ViewBag.Error = $"Error al crear: {ex.Message}";
                return View();
            }
        }

        public IActionResult Details(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM cgusuarios WHERE IdUsuario=@Id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd)) { da.Fill(dt); }
                    }
                }

                if (dt.Rows.Count == 0) return NotFound();
                DataRow row = dt.Rows[0];

                // Ya no se muestra la contraseña
                ViewBag.PasswordTexto = "********";

                return View(row);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Details: {ex.Message}");
                TempData["Error"] = "Error al cargar detalles: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        public IActionResult Edit(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM cgusuarios WHERE IdUsuario=@Id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd)) { da.Fill(dt); }
                    }
                }

                if (dt.Rows.Count == 0) return NotFound();

                // No exponemos la contraseña
                ViewBag.PasswordTexto = "";

                return View(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Edit GET: {ex.Message}");
                TempData["Error"] = "Error al cargar edición: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ==========================================
        // EDIT - POST
        // Cifra la contraseña con AES_ENCRYPT si se escribe una nueva.
        // Si el campo Password va vacío, conserva la anterior.
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, IFormCollection form)
        {
            try
            {
                // Parseo seguro
                int nivel = 1;
                int.TryParse(form["Nivel"].ToString(), out nivel);

                int status = 1;
                int.TryParse(form["Status"].ToString(), out status);

                int cancelarCFDI = 0;
                int.TryParse(form["CancelarCFDI"].ToString(), out cancelarCFDI);

                string passwordIngresada = form["Password"].ToString();

                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE cgusuarios SET
                                        Username     = @U,
                                        Nombre       = @N,
                                        Apellido1    = @A1,
                                        Apellido2    = @A2,
                                        Password     = IF(@P = '', Password, AES_ENCRYPT(@P, 'Lomelin')),
                                        Nivel        = @Nv,
                                        Status       = @S,
                                        Puesto       = @Ps,
                                        Telefono     = @T,
                                        Email        = @E,
                                        CancelarCFDI = @C,
                                        Rol          = @R
                                     WHERE IdUsuario = @Id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@U", form["Username"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@N", form["Nombre"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@A1", form["Apellido1"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@A2", form["Apellido2"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@P", passwordIngresada);
                        cmd.Parameters.AddWithValue("@Nv", nivel);
                        cmd.Parameters.AddWithValue("@S", status);
                        cmd.Parameters.AddWithValue("@Ps", form["Puesto"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@T", form["Telefono"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@E", form["Email"].ToString().Trim());
                        cmd.Parameters.AddWithValue("@C", cancelarCFDI);
                        cmd.Parameters.AddWithValue("@R", string.IsNullOrEmpty(form["Rol"]) ? "Usuario interno" : form["Rol"].ToString());

                        cmd.ExecuteNonQuery();
                    }
                }

                TempData["Success"] = "Usuario actualizado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en Edit POST");
                ViewBag.Error = "Error al actualizar: " + ex.Message;
                return View();
            }
        }

        public IActionResult Delete(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT IdUsuario, Username, Nombre, Apellido1, Apellido2 FROM cgusuarios WHERE IdUsuario=@Id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd)) { da.Fill(dt); }
                    }
                }
                if (dt.Rows.Count == 0) return NotFound();
                return View(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Delete GET: {ex.Message}");
                TempData["Error"] = "Error al cargar eliminación: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM cgusuarios WHERE IdUsuario=@Id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                TempData["Success"] = "Usuario eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en DeleteConfirmed: {ex.Message}");
                TempData["Error"] = "Error al eliminar: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}