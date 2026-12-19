using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;
using System.Text.Json;
using WebGestoriaCore.Data;
using WebGestoriaCore.Models;
using WebGestoriaCore.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Globalization;

namespace WebGestoriaCore.Controllers
{
    public class VisitasInmuebleController : Controller
    {
        private readonly Datavisitasinmueble _data;
        private readonly DataVisitainmueblecrear _dataCrear;
        private readonly DatabaseHelper _db;
        private readonly IConfiguration _configuration;
        private readonly ILogger<VisitasInmuebleController> _logger;

        private static readonly string[] CamposFoto = new[]
        {
            "fachada_inmueble", "fachada_inmueble_salida", "fachada_fraccionamiento",
            "alrededor_1", "alrededor_2", "alrededor_3", "sala_comedor", "cocina",
            "bano_1", "bano_2", "bano_3", "medio_bano_1", "medio_bano_2",
            "recamara_1", "recamara_2", "recamara_3", "recamara_4", "escaleras",
            "patio_delantero", "patio_trasero", "estacionamiento", "area_lavado",
            "terraza", "boiler", "amenidades"
        };

        private static readonly string[] ExtensionesValidas = new[]
        {
            ".jpg", ".jpeg", ".jfif", ".png", ".gif", ".bmp", ".webp", ".svg"
        };

        public VisitasInmuebleController(
            Datavisitasinmueble data,
            DataVisitainmueblecrear dataCrear,
            DatabaseHelper db,
            IConfiguration configuration,
            ILogger<VisitasInmuebleController> logger)
        {
            _data = data;
            _dataCrear = dataCrear;
            _db = db;
            _configuration = configuration;
            _logger = logger;
        }

        private int ObtenerIdCartera()
        {
            var claim = User.FindFirst("idCartera");
            if (claim != null && int.TryParse(claim.Value, out int idCartera) && idCartera > 0)
                return idCartera;
            return 50;
        }

        public IActionResult Index()
        {
            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;

            if (idUsuario == 0)
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario" || c.Type == ClaimTypes.NameIdentifier);
                if (claim != null && int.TryParse(claim.Value, out int userId))
                {
                    idUsuario = userId;
                }
            }

            if (idUsuario == 0 && User.Identity != null && !string.IsNullOrEmpty(User.Identity.Name))
            {
                string nombre = User.Identity.Name.ToLower();
                if (nombre.Contains("admin")) idUsuario = 1;
                else if (nombre.Contains("usuario2")) idUsuario = 2;
                else if (nombre.Contains("usuario3")) idUsuario = 3;
                else if (nombre.Contains("usuario4")) idUsuario = 4;
                else if (nombre.Contains("usuario5")) idUsuario = 5;
                else if (nombre.Contains("usuario6")) idUsuario = 6;
                else if (nombre.Contains("usuario7")) idUsuario = 7;
                else if (nombre.Contains("usuario8")) idUsuario = 8;
                else idUsuario = 1;
            }

            if (idUsuario == 0)
            {
                TempData["Error"] = "No se pudo identificar al usuario. Por favor, inicia sesión.";
                return RedirectToAction("Login", "Account");
            }

            int idCartera = ObtenerIdCartera();
            var dt = _data.ObtenerInmueblesPorUsuario(idUsuario, idCartera);
            ViewBag.TotalInmuebles = dt.Rows.Count;
            ViewBag.IdUsuario = idUsuario;
            ViewBag.NombreUsuario = User.Identity?.Name ?? "Desconocido";
            ViewBag.IdCartera = idCartera;

            return View(dt);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id, string ticket = null)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Index");

            int idCartera = ObtenerIdCartera();
            var model = _data.ObtenerInmueblePorFolio(id, idCartera);

            if (model == null || model.id_inmueble == 0)
                return RedirectToAction("Index");

            string queryVisita;
            List<MySqlParameter> parameters = new List<MySqlParameter>();

            if (!string.IsNullOrEmpty(ticket))
            {
                queryVisita = @"SELECT * FROM fm_inmueblevisita WHERE numero_ticket = @ticket LIMIT 1";
                parameters.Add(new MySqlParameter("@ticket", ticket));
            }
            else
            {
                queryVisita = @"SELECT * FROM fm_inmueblevisita WHERE id_inmueble = @id_inmueble ORDER BY fecha_visita DESC LIMIT 1";
                parameters.Add(new MySqlParameter("@id_inmueble", model.id_inmueble));
            }

            var dtVisita = _db.GetDataTable(queryVisita, parameters.ToArray());

            var s3Service = HttpContext.RequestServices.GetService<S3Service>();

            List<object> imagenesS3List = new List<object>();
            var urlsS3PorNombre = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (s3Service != null && model.id_inmueble > 0)
            {
                try
                {
                    var imagenes = await s3Service.ListarImagenesPorCarpeta(model.id_inmueble.ToString());
                    imagenesS3List = imagenes?.ToList<object>() ?? new List<object>();

                    if (imagenes != null)
                    {
                        foreach (var img in imagenes)
                        {
                            var nombre = (string)(img.GetType().GetProperty("Nombre")?.GetValue(img) ?? "");
                            var url = (string)(img.GetType().GetProperty("Url")?.GetValue(img) ?? "");
                            if (!string.IsNullOrWhiteSpace(nombre) && !string.IsNullOrWhiteSpace(url))
                            {
                                urlsS3PorNombre[nombre.Trim()] = url;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"[DEBUG-IMG] Error listando S3: {ex.Message}");
                }
            }

            if (dtVisita.Rows.Count > 0)
            {
                var row = dtVisita.Rows[0];

                model.id_inmueblevisita = row["id_inmueblevisita"] != DBNull.Value ? Convert.ToInt32(row["id_inmueblevisita"]) : 0;
                model.fecha_visita = row["fecha_visita"] != DBNull.Value ? Convert.ToDateTime(row["fecha_visita"]) : (DateTime?)null;
                model.numero_ticket = row["numero_ticket"]?.ToString() ?? "";
                model.id_servicio = row["id_servicio"] != DBNull.Value ? Convert.ToInt32(row["id_servicio"]) : 0;
                model.id_estatus_servicio = row["id_estatus_servicio"] != DBNull.Value ? Convert.ToInt32(row["id_estatus_servicio"]) : 0;
                model.estatus_visita = row["estatus_visita"] != DBNull.Value ? Convert.ToInt32(row["estatus_visita"]) : 1;
                model.vistado = row["vistado"] != DBNull.Value && Convert.ToBoolean(row["vistado"]);

                string queryServicios = @"
                    SELECT vs.*, ts.nombre_tipo_servicio, ts.unidad_medida_minorista, ts.unidad_medida_mayorista
                    FROM fm_visitaservicio vs
                    LEFT JOIN fm_tipo_servicio ts ON vs.id_tipo_servicio = ts.id_tipo_servicio
                    WHERE vs.id_inmueblevisita = @id_inmueblevisita AND vs.status_visitaservicio = 1
                    ORDER BY vs.idvisitaservicio";

                var dtServicios = _db.GetDataTable(queryServicios, new MySqlParameter("@id_inmueblevisita", model.id_inmueblevisita));

                var listaServicios = new List<Dictionary<string, object>>();
                decimal totalPU = 0;
                decimal totalPUL = 0;

                if (dtServicios.Rows.Count > 0)
                {
                    foreach (DataRow servicioRow in dtServicios.Rows)
                    {
                        decimal cantidad = servicioRow["cantidad"] != DBNull.Value ? Convert.ToDecimal(servicioRow["cantidad"]) : 0;
                        decimal precioUnitario = servicioRow["precio_unitario"] != DBNull.Value ? Convert.ToDecimal(servicioRow["precio_unitario"]) : 0;
                        decimal precioUnitariol = servicioRow["precio_unitariol"] != DBNull.Value ? Convert.ToDecimal(servicioRow["precio_unitariol"]) : 0;

                        string unidadMedidaCodigo = servicioRow["unidad_medida"]?.ToString() ?? "";
                        string unidadMedidaTexto = ConvertirUnidadMedida(unidadMedidaCodigo);

                        var servicio = new Dictionary<string, object>
                        {
                            ["idvisitaservicio"] = servicioRow["idvisitaservicio"],
                            ["id_tipo_servicio"] = servicioRow["id_tipo_servicio"],
                            ["nombre_tipo_servicio"] = servicioRow["nombre_tipo_servicio"]?.ToString() ?? "Desconocido",
                            ["precio_mayorista"] = servicioRow["precio_mayorista"] != DBNull.Value && Convert.ToBoolean(servicioRow["precio_mayorista"]),
                            ["unidad_medida"] = unidadMedidaTexto,
                            ["unidad_medida_codigo"] = unidadMedidaCodigo,
                            ["cantidad"] = cantidad,
                            ["precio_unitario"] = precioUnitario,
                            ["precio_unitariol"] = precioUnitariol,
                            ["penalizacion"] = servicioRow["penalizacion"] != DBNull.Value ? Convert.ToDecimal(servicioRow["penalizacion"]) : 0,
                            ["precio_penalizacion"] = servicioRow["precio_penalizacion"] != DBNull.Value ? Convert.ToDecimal(servicioRow["precio_penalizacion"]) : 0
                        };

                        decimal subtotalPU = precioUnitario * cantidad;
                        decimal subtotalPUL = precioUnitariol;

                        servicio["subtotal"] = subtotalPU;
                        servicio["subtotal_lomelin"] = subtotalPUL;

                        totalPU += subtotalPU;
                        totalPUL += subtotalPUL;

                        listaServicios.Add(servicio);
                    }
                }

                ViewBag.Servicios = listaServicios;
                ViewBag.TotalPU = totalPU;
                ViewBag.TotalPUL = totalPUL;

                string nombreServicio = "Desconocido";
                if (model.id_servicio > 0)
                {
                    string queryServicio = "SELECT nombre_servicio FROM fm_servicio WHERE id_servicio = @id_servicio";
                    var dtServicio = _db.GetDataTable(queryServicio, new MySqlParameter("@id_servicio", model.id_servicio));
                    if (dtServicio.Rows.Count > 0)
                    {
                        nombreServicio = dtServicio.Rows[0]["nombre_servicio"].ToString();
                    }
                }
                ViewBag.NombreServicio = nombreServicio;

                ViewBag.ImagenesS3 = imagenesS3List;
                ViewBag.BucketUrl = _configuration["AWS:S3:BucketUrl"] ?? "";

                model.planta_emergencia = row["planta_emergencia"]?.ToString();
                model.medidor = row["medidor"]?.ToString();
                model.agua_toma = row["agua_toma"]?.ToString();
                model.aire_acondicionado = row["aire_acondicionado"] != DBNull.Value && Convert.ToBoolean(row["aire_acondicionado"]);
                model.anuncio = row["anuncio"]?.ToString();
                model.comentario = row["comentario"]?.ToString();
                model.cajones_estacionamiento = row["cajones_estacionamiento"] != DBNull.Value ? Convert.ToInt32(row["cajones_estacionamiento"]) : 0;
                model.id_b_cg_conservacion = row["id_b_cg_conservacion"] != DBNull.Value ? Convert.ToInt32(row["id_b_cg_conservacion"]) : 1;
                model.tipificacion = row["tipificacion"]?.ToString();
                model.desocupado = row["desocupado"]?.ToString();
                model.invadido = row["invadido"]?.ToString();

                model.fachada_inmueble = row["fachada_inmueble"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["fachada_inmueble"]?.ToString()) ? row["fachada_inmueble"].ToString() : null;
                model.fachada_inmueble_salida = row["fachada_inmueble_salida"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["fachada_inmueble_salida"]?.ToString()) ? row["fachada_inmueble_salida"].ToString() : null;
                model.fachada_fraccionamiento = row["fachada_fraccionamiento"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["fachada_fraccionamiento"]?.ToString()) ? row["fachada_fraccionamiento"].ToString() : null;
                model.alrededor_1 = row["alrededor_1"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["alrededor_1"]?.ToString()) ? row["alrededor_1"].ToString() : null;
                model.alrededor_2 = row["alrededor_2"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["alrededor_2"]?.ToString()) ? row["alrededor_2"].ToString() : null;
                model.alrededor_3 = row["alrededor_3"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["alrededor_3"]?.ToString()) ? row["alrededor_3"].ToString() : null;
                model.sala_comedor = row["sala_comedor"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["sala_comedor"]?.ToString()) ? row["sala_comedor"].ToString() : null;
                model.cocina = row["cocina"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["cocina"]?.ToString()) ? row["cocina"].ToString() : null;
                model.bano_1 = row["bano_1"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["bano_1"]?.ToString()) ? row["bano_1"].ToString() : null;
                model.bano_2 = row["bano_2"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["bano_2"]?.ToString()) ? row["bano_2"].ToString() : null;
                model.bano_3 = row["bano_3"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["bano_3"]?.ToString()) ? row["bano_3"].ToString() : null;
                model.medio_bano_1 = row["medio_bano_1"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["medio_bano_1"]?.ToString()) ? row["medio_bano_1"].ToString() : null;
                model.medio_bano_2 = row["medio_bano_2"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["medio_bano_2"]?.ToString()) ? row["medio_bano_2"].ToString() : null;
                model.recamara_1 = row["recamara_1"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["recamara_1"]?.ToString()) ? row["recamara_1"].ToString() : null;
                model.recamara_2 = row["recamara_2"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["recamara_2"]?.ToString()) ? row["recamara_2"].ToString() : null;
                model.recamara_3 = row["recamara_3"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["recamara_3"]?.ToString()) ? row["recamara_3"].ToString() : null;
                model.recamara_4 = row["recamara_4"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["recamara_4"]?.ToString()) ? row["recamara_4"].ToString() : null;
                model.escaleras = row["escaleras"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["escaleras"]?.ToString()) ? row["escaleras"].ToString() : null;
                model.patio_delantero = row["patio_delantero"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["patio_delantero"]?.ToString()) ? row["patio_delantero"].ToString() : null;
                model.patio_trasero = row["patio_trasero"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["patio_trasero"]?.ToString()) ? row["patio_trasero"].ToString() : null;
                model.estacionamiento = row["estacionamiento"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["estacionamiento"]?.ToString()) ? row["estacionamiento"].ToString() : null;
                model.area_lavado = row["area_lavado"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["area_lavado"]?.ToString()) ? row["area_lavado"].ToString() : null;
                model.terraza = row["terraza"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["terraza"]?.ToString()) ? row["terraza"].ToString() : null;
                model.boiler = row["boiler"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["boiler"]?.ToString()) ? row["boiler"].ToString() : null;
                model.amenidades = row["amenidades"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["amenidades"]?.ToString()) ? row["amenidades"].ToString() : null;
                model.observaciones = row["observaciones"]?.ToString();
                model.conclusiones = row["conclusiones"]?.ToString();
            }
            else
            {
                ViewBag.NombreServicio = "";
                ViewBag.Servicios = new List<Dictionary<string, object>>();
                ViewBag.TotalPU = 0;
                ViewBag.TotalPUL = 0;
                model.vistado = false;
                ViewBag.ImagenesS3 = new List<object>();
                ViewBag.BucketUrl = "";
            }

            var urlsFotos = new Dictionary<string, string>();
            if (s3Service != null && model.id_inmueble > 0)
            {
                foreach (var campo in CamposFoto)
                {
                    var valor = model.GetType().GetProperty(campo)?.GetValue(model)?.ToString();

                    bool esValido = false;
                    if (!string.IsNullOrWhiteSpace(valor))
                    {
                        var valorLower = valor.ToLower().Trim();
                        esValido = ExtensionesValidas.Any(ext => valorLower.EndsWith(ext));
                        if (valor.Length < 10) esValido = false;
                        if (valorLower == "null" || valorLower == "undefined" || valorLower == "false" || valorLower == "true")
                        {
                            esValido = false;
                        }
                    }

                    if (esValido)
                    {
                        string? urlFinal = null;

                        try
                        {
                            urlFinal = s3Service.ObtenerUrlFirmadaPorId(model.id_inmueble.ToString(), valor);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"[DEBUG-IMG] Error en ObtenerUrlFirmadaPorId para {campo}='{valor}': {ex.Message}");
                        }

                        if (string.IsNullOrWhiteSpace(urlFinal) && !string.IsNullOrWhiteSpace(valor))
                        {
                            if (urlsS3PorNombre.TryGetValue(valor.Trim(), out var urlDesdeLista))
                            {
                                urlFinal = urlDesdeLista;
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(urlFinal))
                        {
                            urlsFotos[campo] = urlFinal;
                        }
                    }
                }
            }
            ViewBag.UrlsFotos = urlsFotos;

            if (ViewBag.Servicios == null) ViewBag.Servicios = new List<Dictionary<string, object>>();
            if (ViewBag.ImagenesS3 == null) ViewBag.ImagenesS3 = new List<object>();
            if (ViewBag.UrlsFotos == null) ViewBag.UrlsFotos = new Dictionary<string, string>();
            if (ViewBag.TotalPU == null) ViewBag.TotalPU = 0;
            if (ViewBag.TotalPUL == null) ViewBag.TotalPUL = 0;

            ViewBag.FolioInmueble = id;
            ViewBag.IdInmueble = model.id_inmueble;
            ViewBag.TicketSeleccionado = ticket;
            ViewBag.IdCartera = idCartera;

            return View(model);
        }

        private string ConvertirUnidadMedida(string codigo)
        {
            if (string.IsNullOrEmpty(codigo)) return "";

            switch (codigo.Trim())
            {
                case "1":
                case "3":
                    return "Servicio";
                case "2":
                    return "m²";
                case "4":
                    return "Pieza";
                case "5":
                    return "Puerta";
                case "6":
                    return "Ventana";
                case "22":
                    return "Kilómetro";
                default:
                    return codigo;
            }
        }

        [HttpGet]
        public IActionResult Crear(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Index");

            int idCartera = ObtenerIdCartera();
            var model = _data.ObtenerInmueblePorFolio(id, idCartera);

            if (model == null || model.id_inmueble == 0)
                return RedirectToAction("Index");

            ViewBag.FolioInmueble = id;
            ViewBag.IdInmueble = model.id_inmueble;
            ViewBag.IdCartera = idCartera;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(string id, VisitaInmuebleCompletoMV model,
            IFormFile? foto_fachada_inmueble,
            IFormFile? foto_fachada_inmueble_salida,
            IFormFile? foto_fachada_fraccionamiento,
            IFormFile? foto_alrededor_1,
            IFormFile? foto_alrededor_2,
            IFormFile? foto_alrededor_3,
            IFormFile? foto_sala_comedor,
            IFormFile? foto_cocina,
            IFormFile? foto_bano_1,
            IFormFile? foto_bano_2,
            IFormFile? foto_bano_3,
            IFormFile? foto_medio_bano_1,
            IFormFile? foto_medio_bano_2,
            IFormFile? foto_recamara_1,
            IFormFile? foto_recamara_2,
            IFormFile? foto_recamara_3,
            IFormFile? foto_recamara_4,
            IFormFile? foto_escaleras,
            IFormFile? foto_patio_delantero,
            IFormFile? foto_patio_trasero,
            IFormFile? foto_estacionamiento,
            IFormFile? foto_area_lavado,
            IFormFile? foto_terraza,
            IFormFile? foto_boiler,
            IFormFile? foto_amenidades)
        {
            try
            {
                int idCartera = ObtenerIdCartera();
                model.folio_inmueble = id;

                // ⭐ RESPETAR LA FECHA Y HORA DEL FORMULARIO
                string fechaFormulario = Request.Form["fecha_visita"].ToString();
                string horaFormulario = Request.Form["Hora"].ToString();

                if (!string.IsNullOrEmpty(fechaFormulario) && DateTime.TryParse(fechaFormulario, out DateTime fechaParseada))
                {
                    model.fecha_visita = fechaParseada;

                    if (!string.IsNullOrEmpty(horaFormulario) && TimeSpan.TryParse(horaFormulario, out TimeSpan horaParseada))
                    {
                        model.fecha_visita = fechaParseada.Date.Add(horaParseada);
                    }
                }
                else
                {
                    model.fecha_visita = DateTime.Now;
                }

                // ⭐ RESPETAR EL ESTATUS DEL FORMULARIO
                string estatusFormulario = Request.Form["estatus_visita"].ToString();
                if (!string.IsNullOrEmpty(estatusFormulario) && int.TryParse(estatusFormulario, out int estatusParseado))
                {
                    model.estatus_visita = estatusParseado;
                }
                else
                {
                    model.estatus_visita = 1;
                }

                if (model.id_inmueble == 0 && !string.IsNullOrEmpty(id))
                {
                    var inmueble = _data.ObtenerInmueblePorFolio(id, idCartera);
                    if (inmueble != null)
                    {
                        model.id_inmueble = inmueble.id_inmueble;
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "No se encontró el inmueble.";
                        ViewBag.FolioInmueble = id;
                        return View(model);
                    }
                }

                var s3Service = HttpContext.RequestServices.GetService<S3Service>();

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                async Task<string?> GuardarImagen(IFormFile? file, string tipo)
                {
                    if (file != null && file.Length > 0)
                    {
                        var fileName = $"{tipo}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(file.FileName)}";
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        if (s3Service != null && model.id_inmueble > 0)
                        {
                            try
                            {
                                var key = $"{model.id_inmueble}/{fileName}";
                                using var s3Stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                                await s3Service.SubirArchivoAsync(s3Stream, key, file.ContentType);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError($"[DEBUG-IMG] ❌ ERROR subiendo '{fileName}' a S3: {ex.Message}");
                            }
                        }

                        return fileName;
                    }
                    return null;
                }

                model.fachada_inmueble = await GuardarImagen(foto_fachada_inmueble, "fachada_inmueble") ?? model.fachada_inmueble;
                model.fachada_inmueble_salida = await GuardarImagen(foto_fachada_inmueble_salida, "fachada_inmueble_salida") ?? model.fachada_inmueble_salida;
                model.fachada_fraccionamiento = await GuardarImagen(foto_fachada_fraccionamiento, "fachada_fraccionamiento") ?? model.fachada_fraccionamiento;
                model.alrededor_1 = await GuardarImagen(foto_alrededor_1, "alrededor_1") ?? model.alrededor_1;
                model.alrededor_2 = await GuardarImagen(foto_alrededor_2, "alrededor_2") ?? model.alrededor_2;
                model.alrededor_3 = await GuardarImagen(foto_alrededor_3, "alrededor_3") ?? model.alrededor_3;
                model.sala_comedor = await GuardarImagen(foto_sala_comedor, "sala_comedor") ?? model.sala_comedor;
                model.cocina = await GuardarImagen(foto_cocina, "cocina") ?? model.cocina;
                model.bano_1 = await GuardarImagen(foto_bano_1, "bano_1") ?? model.bano_1;
                model.bano_2 = await GuardarImagen(foto_bano_2, "bano_2") ?? model.bano_2;
                model.bano_3 = await GuardarImagen(foto_bano_3, "bano_3") ?? model.bano_3;
                model.medio_bano_1 = await GuardarImagen(foto_medio_bano_1, "medio_bano_1") ?? model.medio_bano_1;
                model.medio_bano_2 = await GuardarImagen(foto_medio_bano_2, "medio_bano_2") ?? model.medio_bano_2;
                model.recamara_1 = await GuardarImagen(foto_recamara_1, "recamara_1") ?? model.recamara_1;
                model.recamara_2 = await GuardarImagen(foto_recamara_2, "recamara_2") ?? model.recamara_2;
                model.recamara_3 = await GuardarImagen(foto_recamara_3, "recamara_3") ?? model.recamara_3;
                model.recamara_4 = await GuardarImagen(foto_recamara_4, "recamara_4") ?? model.recamara_4;
                model.escaleras = await GuardarImagen(foto_escaleras, "escaleras") ?? model.escaleras;
                model.patio_delantero = await GuardarImagen(foto_patio_delantero, "patio_delantero") ?? model.patio_delantero;
                model.patio_trasero = await GuardarImagen(foto_patio_trasero, "patio_trasero") ?? model.patio_trasero;
                model.estacionamiento = await GuardarImagen(foto_estacionamiento, "estacionamiento") ?? model.estacionamiento;
                model.area_lavado = await GuardarImagen(foto_area_lavado, "area_lavado") ?? model.area_lavado;
                model.terraza = await GuardarImagen(foto_terraza, "terraza") ?? model.terraza;
                model.boiler = await GuardarImagen(foto_boiler, "boiler") ?? model.boiler;
                model.amenidades = await GuardarImagen(foto_amenidades, "amenidades") ?? model.amenidades;

                // ⭐ RECOLECTAR TODOS LOS SERVICIOS DEL FORMULARIO
                var id_tipo_servicio_list = Request.Form["id_tipo_servicio"].ToList();
                var precio_mayorista_list = Request.Form["precio_mayorista"].ToList();
                var unidad_medida_list = Request.Form["unidad_medida"].ToList();
                var cantidad_list = Request.Form["cantidad"].ToList();
                var precio_unitario_list = Request.Form["precio_unitario"].ToList();
                var precio_unitariol_list = Request.Form["precio_unitariol"].ToList();
                var penalizacion_list = Request.Form["penalizacion"].ToList();

                var serviciosNuevos = new List<Dictionary<string, object>>();

                for (int i = 0; i < id_tipo_servicio_list.Count; i++)
                {
                    if (!string.IsNullOrEmpty(id_tipo_servicio_list[i]) && id_tipo_servicio_list[i] != "0")
                    {
                        bool esMayorista = i < precio_mayorista_list.Count && precio_mayorista_list[i] == "true";

                        var s = new Dictionary<string, object>
                        {
                            ["id_tipo_servicio"] = ExtractInt(id_tipo_servicio_list[i]),
                            ["precio_mayorista"] = esMayorista ? 1 : 0,
                            ["unidad_medida"] = i < unidad_medida_list.Count ? ExtractInt(unidad_medida_list[i]) : 0,
                            ["cantidad"] = i < cantidad_list.Count ? ParseDec(cantidad_list[i]) : 1,
                            ["precio_unitario"] = i < precio_unitario_list.Count ? ParseDec(precio_unitario_list[i]) : 0,
                            ["precio_unitariol"] = i < precio_unitariol_list.Count ? ParseDec(precio_unitariol_list[i]) : 0,
                            ["penalizacion"] = i < penalizacion_list.Count ? ParseDec(penalizacion_list[i]) : 0
                        };

                        serviciosNuevos.Add(s);
                    }
                }

                _logger.LogInformation($"[CREATE] Ticket {model.numero_ticket}: {serviciosNuevos.Count} servicios a insertar.");

                // ⭐ INSERTAR CABECERA (usando el primer servicio como "representativo")
                int tipoServicio = 0, precioMayorista = 0, unidadMedida = 0;
                decimal cantidad = 1, precioUnitario = 0, precioUnitariol = 0, penalizacion = 0;

                if (serviciosNuevos.Count > 0)
                {
                    var primero = serviciosNuevos[0];
                    tipoServicio = Convert.ToInt32(primero["id_tipo_servicio"]);
                    precioMayorista = Convert.ToInt32(primero["precio_mayorista"]);
                    unidadMedida = Convert.ToInt32(primero["unidad_medida"]);
                    cantidad = Convert.ToDecimal(primero["cantidad"]);
                    precioUnitario = Convert.ToDecimal(primero["precio_unitario"]);
                    precioUnitariol = Convert.ToDecimal(primero["precio_unitariol"]);
                    penalizacion = Convert.ToDecimal(primero["penalizacion"]);
                }

                int nuevoId = 0;
                try
                {
                    nuevoId = _dataCrear.GuardarVisita(model, tipoServicio, precioMayorista, unidadMedida, precioUnitario, precioUnitariol, penalizacion, cantidad);
                }
                catch (Exception exData)
                {
                    TempData["ErrorMessage"] = "Error en Base de Datos al guardar Visita: " + exData.Message;
                    ViewBag.FolioInmueble = id;
                    return View(model);
                }

                if (nuevoId > 0)
                {
                    // ⭐ INSERTAR TODOS LOS SERVICIOS EN fm_visitaservicio
                    try
                    {
                        string connStr = _configuration.GetValue<bool>("AppSettings:UseAWS")
                            ? _configuration.GetConnectionString("AWS")
                            : _configuration.GetConnectionString("Local");

                        using (MySqlConnection cn = new MySqlConnection(connStr))
                        {
                            cn.Open();

                            string queryServicio = @"
                                INSERT INTO fm_visitaservicio
                                (id_inmueblevisita, id_tipo_servicio, precio_mayorista, unidad_medida, cantidad, 
                                 precio_unitario, precio_unitariol, penalizacion, precio_penalizacion, status_visitaservicio)
                                VALUES (@id_inmueblevisita, @id_tipo_servicio, @precio_mayorista, @unidad_medida, @cantidad, 
                                        @precio_unitario, @precio_unitariol, @penalizacion, 0, 1)";

                            foreach (var s in serviciosNuevos)
                            {
                                using (MySqlCommand cmdIns = new MySqlCommand(queryServicio, cn))
                                {
                                    cmdIns.Parameters.AddWithValue("@id_inmueblevisita", nuevoId);
                                    cmdIns.Parameters.AddWithValue("@id_tipo_servicio", Convert.ToInt32(s["id_tipo_servicio"]));
                                    cmdIns.Parameters.AddWithValue("@precio_mayorista", Convert.ToInt32(s["precio_mayorista"]));
                                    cmdIns.Parameters.AddWithValue("@unidad_medida", Convert.ToInt32(s["unidad_medida"]));
                                    cmdIns.Parameters.AddWithValue("@cantidad", Convert.ToDecimal(s["cantidad"]));
                                    cmdIns.Parameters.AddWithValue("@precio_unitario", Convert.ToDecimal(s["precio_unitario"]));
                                    cmdIns.Parameters.AddWithValue("@precio_unitariol", Convert.ToDecimal(s["precio_unitariol"]));
                                    cmdIns.Parameters.AddWithValue("@penalizacion", Convert.ToDecimal(s["penalizacion"]));
                                    cmdIns.ExecuteNonQuery();
                                }
                            }

                            _logger.LogInformation($"[CREATE] Ticket {model.numero_ticket}: se insertaron {serviciosNuevos.Count} servicios.");
                        }
                    }
                    catch (Exception exServicio)
                    {
                        _logger.LogError($"[CREATE] Error insertando servicios: {exServicio.Message}");
                        TempData["WarningMessage"] = $"La visita se guardó, pero algunos servicios no: {exServicio.Message}";
                    }

                    TempData["SuccessMessage"] = $"Visita guardada exitosamente con {serviciosNuevos.Count} servicio(s).";
                    TempData["NuevoTicket"] = model.numero_ticket;
                    return RedirectToAction("Historial", new { id = id });
                }
                else
                {
                    TempData["ErrorMessage"] = "El Stored Procedure no devolvió un ID válido. Revisa la Base de Datos.";
                    ViewBag.FolioInmueble = id;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error crítico: " + ex.Message + " | " + ex.InnerException?.Message;
                ViewBag.FolioInmueble = id;
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Historial(string id, string searchTicket = "", string searchFecha = "")
        {
            if (string.IsNullOrEmpty(id) || id == "0")
                return RedirectToAction("Index");

            try
            {
                int idCartera = ObtenerIdCartera();
                ViewBag.FolioInmueble = id;
                ViewBag.SearchTicket = searchTicket ?? "";
                ViewBag.SearchFecha = searchFecha ?? "";
                ViewBag.IdCartera = idCartera;

                string nombreInmueble = id;
                string queryInmueble = @"
                    SELECT folioinmueble, foliogenerico, calle, noext, colonia, municipio, estado
                    FROM cginmuebles
                    WHERE (folioinmueble = @folio OR foliogenerico = @folio)
                      AND IDCARTERA = @idCartera
                    LIMIT 1";

                var dtInmueble = _db.GetDataTable(queryInmueble,
                    new MySqlParameter("@folio", id),
                    new MySqlParameter("@idCartera", idCartera));

                if (dtInmueble.Rows.Count > 0)
                {
                    var row = dtInmueble.Rows[0];
                    string folio = row["folioinmueble"]?.ToString() ?? id;
                    string foliogenerico = row["foliogenerico"]?.ToString() ?? "";
                    string calle = row["calle"]?.ToString() ?? "";
                    string noext = row["noext"]?.ToString() ?? "";
                    string colonia = row["colonia"]?.ToString() ?? "";
                    string municipio = row["municipio"]?.ToString() ?? "";
                    string estado = row["estado"]?.ToString() ?? "";

                    nombreInmueble = $"{folio} - {calle} {noext}, {colonia}, {municipio}, {estado}";
                    ViewBag.Foliogenerico = foliogenerico;
                }

                string queryVisitas = @"
                    SELECT 
                        fv.id_inmueblevisita,
                        cg.folioinmueble AS Folio,
                        cg.foliogenerico AS 'Folio Generico',
                        fv.numero_ticket AS Ticket,
                        DATE_FORMAT(fv.fecha_visita, '%d/%m/%Y') AS Fecha,
                        DATE_FORMAT(fv.fecha_visita, '%H:%i') AS Hora,
                        CASE 
                            WHEN fv.estatus_visita = 1 THEN 'En proceso'
                            WHEN fv.estatus_visita = 2 THEN 'Sin acceso'
                            WHEN fv.estatus_visita = 3 THEN 'Finalizado'
                            ELSE 'Pendiente'
                        END AS Estatus,
                        CASE 
                            WHEN fv.id_estatus_servicio = 1 THEN 'Atendido'
                            WHEN fv.id_estatus_servicio = 2 THEN 'Cancelado'
                            WHEN fv.id_estatus_servicio = 0 OR fv.id_estatus_servicio IS NULL THEN 'Sin selección'
                            ELSE 'Sin selección'
                        END AS 'Estatus_Servicio',
                        s.nombre_servicio AS Servicio,
                        fv.observaciones AS Observaciones,
                        fv.conclusiones AS Conclusiones
                    FROM fm_inmueblevisita fv
                    INNER JOIN cginmuebles cg ON fv.id_inmueble = cg.id_inmueble
                    LEFT JOIN fm_servicio s ON fv.id_servicio = s.id_servicio
                    WHERE (cg.folioinmueble = @folio OR cg.foliogenerico = @folio)
                      AND cg.IDCARTERA = @idCartera";

                var parameters = new List<MySqlParameter>();
                parameters.Add(new MySqlParameter("@folio", id));
                parameters.Add(new MySqlParameter("@idCartera", idCartera));

                if (!string.IsNullOrEmpty(searchTicket))
                {
                    queryVisitas += " AND fv.numero_ticket LIKE CONCAT('%', @searchTicket, '%')";
                    parameters.Add(new MySqlParameter("@searchTicket", searchTicket));
                }

                if (!string.IsNullOrEmpty(searchFecha))
                {
                    try
                    {
                        DateTime fecha = DateTime.ParseExact(searchFecha, "dd/MM/yyyy", null);
                        string fechaFormato = fecha.ToString("yyyy-MM-dd");
                        queryVisitas += " AND DATE(fv.fecha_visita) = @searchFecha";
                        parameters.Add(new MySqlParameter("@searchFecha", fechaFormato));
                    }
                    catch
                    {
                        queryVisitas += " AND DATE(fv.fecha_visita) = @searchFecha";
                        parameters.Add(new MySqlParameter("@searchFecha", searchFecha));
                    }
                }

                queryVisitas += " ORDER BY fv.fecha_visita DESC";

                var dt = _db.GetDataTable(queryVisitas, parameters.ToArray());

                ViewBag.TotalRegistros = dt.Rows.Count;
                ViewBag.NombreInmueble = nombreInmueble;
                ViewBag.FolioInmueble = id;

                return View(dt);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Historial: {ex.Message}");
                ViewBag.Error = $"Error al cargar el historial: {ex.Message}";
                ViewBag.FolioInmueble = id;
                return View(new DataTable());
            }
        }

        [HttpGet]
        public IActionResult GetServicios()
        {
            try
            {
                var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "servicios.json");

                if (System.IO.File.Exists(jsonPath))
                {
                    var json = System.IO.File.ReadAllText(jsonPath);
                    var servicios = JsonSerializer.Deserialize<List<ServicioJson>>(json);
                    return Json(servicios);
                }

                return Json(new List<ServicioJson>());
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error al cargar servicios: {ex.Message}");
                return Json(new List<ServicioJson>());
            }
        }

        [HttpGet]
        public IActionResult GetTiposServicio()
        {
            try
            {
                string query = @"
                    SELECT 
                        id_tipo_servicio as id,
                        nombre_tipo_servicio as servicio,
                        codigo_servicio as codigo,
                        nombre_tipo_servicio as nombre,
                        precio_unitario_minorista as pu_prov_min,
                        precio_unitariol_minorista as pu_lomelin_min,
                        penalizacion_minorista as penal_min,
                        precio_unitario_mayorista as pu_prov_may,
                        precio_unitariol_mayorista as pu_lomelin_may,
                        penalizacion_mayorista as penal_may,
                        unidad_medida_minorista as unidad_medida_min,
                        unidad_medida_mayorista as unidad_medida_may
                    FROM fm_tipo_servicio 
                    WHERE status_tiposervicio = 1 
                    ORDER BY nombre_tipo_servicio";

                var dt = _db.GetDataTable(query);

                var tipos = new List<TipoServicioJson>();
                foreach (DataRow row in dt.Rows)
                {
                    string unidadMinTexto = ConvertirUnidadMedida(row["unidad_medida_min"]?.ToString() ?? "");
                    string unidadMayTexto = ConvertirUnidadMedida(row["unidad_medida_may"]?.ToString() ?? "");
                    int idTipo = Convert.ToInt32(row["id"]);

                    tipos.Add(new TipoServicioJson
                    {
                        id = idTipo,
                        servicio = row["servicio"].ToString() ?? "",
                        codigo = row["codigo"].ToString() ?? "",
                        nombre = row["nombre"].ToString() ?? "",
                        pu_prov_min = row["pu_prov_min"] != DBNull.Value ? Convert.ToDecimal(row["pu_prov_min"]) : (decimal?)null,
                        pu_lomelin_min = row["pu_lomelin_min"] != DBNull.Value ? Convert.ToDecimal(row["pu_lomelin_min"]) : (decimal?)null,
                        penal_min = row["penal_min"] != DBNull.Value ? Convert.ToDecimal(row["penal_min"]) : (decimal?)null,
                        pu_prov_may = row["pu_prov_may"] != DBNull.Value ? Convert.ToDecimal(row["pu_prov_may"]) : (decimal?)null,
                        pu_lomelin_may = row["pu_lomelin_may"] != DBNull.Value ? Convert.ToDecimal(row["pu_lomelin_may"]) : (decimal?)null,
                        penal_may = row["penal_may"] != DBNull.Value ? Convert.ToDecimal(row["penal_may"]) : (decimal?)null,
                        unidad_medida_min = unidadMinTexto,
                        unidad_medida_may = unidadMayTexto,
                        es_extraordinario = (idTipo == 259)
                    });
                }

                return Json(tipos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener tipos de servicio: {ex.Message}");
                return Json(new List<TipoServicioJson>());
            }
        }

        [HttpPost]
        public IActionResult ValidarNumeroTicket([FromBody] TicketRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.numero_ticket))
                    return Json(new { existe = false });

                bool existe = _data.ValidarTicketExistente(request.numero_ticket);
                return Json(new { existe = existe });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error validando ticket: {ex.Message}");
                return Json(new { existe = false, error = true });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(VisitaInmuebleCompletoMV model,
            IFormFile? foto_fachada_inmueble,
            IFormFile? foto_fachada_inmueble_salida,
            IFormFile? foto_fachada_fraccionamiento,
            IFormFile? foto_alrededor_1,
            IFormFile? foto_alrededor_2,
            IFormFile? foto_alrededor_3,
            IFormFile? foto_sala_comedor,
            IFormFile? foto_cocina,
            IFormFile? foto_bano_1,
            IFormFile? foto_bano_2,
            IFormFile? foto_bano_3,
            IFormFile? foto_medio_bano_1,
            IFormFile? foto_medio_bano_2,
            IFormFile? foto_recamara_1,
            IFormFile? foto_recamara_2,
            IFormFile? foto_recamara_3,
            IFormFile? foto_recamara_4,
            IFormFile? foto_escaleras,
            IFormFile? foto_patio_delantero,
            IFormFile? foto_patio_trasero,
            IFormFile? foto_estacionamiento,
            IFormFile? foto_area_lavado,
            IFormFile? foto_terraza,
            IFormFile? foto_boiler,
            IFormFile? foto_amenidades)
        {
            try
            {
                int idCartera = ObtenerIdCartera();
                string horaFormulario = Request.Form["Hora"].ToString();
                if (!string.IsNullOrEmpty(horaFormulario))
                {
                    model.Hora = horaFormulario;
                }

                if (model.id_inmueble == 0 && !string.IsNullOrEmpty(model.folio_inmueble))
                {
                    var inmuebleActual = _data.ObtenerInmueblePorFolio(model.folio_inmueble, idCartera);
                    if (inmuebleActual != null)
                    {
                        model.id_inmueble = inmuebleActual.id_inmueble;
                    }
                }

                if (model.id_inmueblevisita == 0)
                {
                    TempData["ErrorMessage"] = "No se puede actualizar: ID de visita no válido";
                    return RedirectToAction("Details", new { id = model.folio_inmueble, ticket = model.numero_ticket });
                }

                // ⭐ PROTECCIÓN 1: RECUPERAR FECHA ORIGINAL DE LA BD SI NO VIENE
                if (!model.fecha_visita.HasValue || model.fecha_visita == DateTime.MinValue)
                {
                    string queryFecha = "SELECT fecha_visita FROM fm_inmueblevisita WHERE id_inmueblevisita = @id LIMIT 1";
                    var dtFecha = _db.GetDataTable(queryFecha, new MySqlParameter("@id", model.id_inmueblevisita));
                    if (dtFecha.Rows.Count > 0 && dtFecha.Rows[0]["fecha_visita"] != DBNull.Value)
                    {
                        model.fecha_visita = Convert.ToDateTime(dtFecha.Rows[0]["fecha_visita"]);
                    }
                }

                // ⭐ PROTECCIÓN 2: RECUPERAR ESTATUS ORIGINAL SI NO VIENE
                if (model.estatus_visita == 0)
                {
                    string queryEstatus = "SELECT estatus_visita FROM fm_inmueblevisita WHERE id_inmueblevisita = @id LIMIT 1";
                    var dtEstatus = _db.GetDataTable(queryEstatus, new MySqlParameter("@id", model.id_inmueblevisita));
                    if (dtEstatus.Rows.Count > 0 && dtEstatus.Rows[0]["estatus_visita"] != DBNull.Value)
                    {
                        model.estatus_visita = Convert.ToInt32(dtEstatus.Rows[0]["estatus_visita"]);
                    }
                    else
                    {
                        model.estatus_visita = 1;
                    }
                }

                var s3Service = HttpContext.RequestServices.GetService<S3Service>();

                async Task<string?> SubirImagenDirectoS3(IFormFile? file, string tipo, string valorActual)
                {
                    if (file == null || file.Length == 0)
                    {
                        return string.IsNullOrEmpty(valorActual) ? "" : valorActual;
                    }

                    var fileName = $"{tipo}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(file.FileName)}";

                    if (s3Service != null && model.id_inmueble > 0)
                    {
                        try
                        {
                            var key = $"{model.id_inmueble}/{fileName}";
                            using var stream = file.OpenReadStream();
                            await s3Service.SubirArchivoAsync(stream, key, file.ContentType);
                            return fileName;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"[DEBUG-IMG] ❌ Error subiendo {fileName} a S3 (Save): {ex.Message}");
                            return valorActual;
                        }
                    }
                    else
                    {
                        return valorActual;
                    }
                }

                model.fachada_inmueble = await SubirImagenDirectoS3(foto_fachada_inmueble, "fachada_inmueble", model.fachada_inmueble);
                model.fachada_inmueble_salida = await SubirImagenDirectoS3(foto_fachada_inmueble_salida, "fachada_inmueble_salida", model.fachada_inmueble_salida);
                model.fachada_fraccionamiento = await SubirImagenDirectoS3(foto_fachada_fraccionamiento, "fachada_fraccionamiento", model.fachada_fraccionamiento);
                model.alrededor_1 = await SubirImagenDirectoS3(foto_alrededor_1, "alrededor_1", model.alrededor_1);
                model.alrededor_2 = await SubirImagenDirectoS3(foto_alrededor_2, "alrededor_2", model.alrededor_2);
                model.alrededor_3 = await SubirImagenDirectoS3(foto_alrededor_3, "alrededor_3", model.alrededor_3);
                model.sala_comedor = await SubirImagenDirectoS3(foto_sala_comedor, "sala_comedor", model.sala_comedor);
                model.cocina = await SubirImagenDirectoS3(foto_cocina, "cocina", model.cocina);
                model.bano_1 = await SubirImagenDirectoS3(foto_bano_1, "bano_1", model.bano_1);
                model.bano_2 = await SubirImagenDirectoS3(foto_bano_2, "bano_2", model.bano_2);
                model.bano_3 = await SubirImagenDirectoS3(foto_bano_3, "bano_3", model.bano_3);
                model.medio_bano_1 = await SubirImagenDirectoS3(foto_medio_bano_1, "medio_bano_1", model.medio_bano_1);
                model.medio_bano_2 = await SubirImagenDirectoS3(foto_medio_bano_2, "medio_bano_2", model.medio_bano_2);
                model.recamara_1 = await SubirImagenDirectoS3(foto_recamara_1, "recamara_1", model.recamara_1);
                model.recamara_2 = await SubirImagenDirectoS3(foto_recamara_2, "recamara_2", model.recamara_2);
                model.recamara_3 = await SubirImagenDirectoS3(foto_recamara_3, "recamara_3", model.recamara_3);
                model.recamara_4 = await SubirImagenDirectoS3(foto_recamara_4, "recamara_4", model.recamara_4);
                model.escaleras = await SubirImagenDirectoS3(foto_escaleras, "escaleras", model.escaleras);
                model.patio_delantero = await SubirImagenDirectoS3(foto_patio_delantero, "patio_delantero", model.patio_delantero);
                model.patio_trasero = await SubirImagenDirectoS3(foto_patio_trasero, "patio_trasero", model.patio_trasero);
                model.estacionamiento = await SubirImagenDirectoS3(foto_estacionamiento, "estacionamiento", model.estacionamiento);
                model.area_lavado = await SubirImagenDirectoS3(foto_area_lavado, "area_lavado", model.area_lavado);
                model.terraza = await SubirImagenDirectoS3(foto_terraza, "terraza", model.terraza);
                model.boiler = await SubirImagenDirectoS3(foto_boiler, "boiler", model.boiler);
                model.amenidades = await SubirImagenDirectoS3(foto_amenidades, "amenidades", model.amenidades);

                var servicios = new List<Dictionary<string, object>>();

                var id_tipo_servicio = Request.Form["id_tipo_servicio"].ToList();
                var precio_mayorista = Request.Form["precio_mayorista"].ToList();
                var unidad_medida = Request.Form["unidad_medida"].ToList();
                var cantidad = Request.Form["cantidad"].ToList();
                var precio_unitario = Request.Form["precio_unitario"].ToList();
                var precio_unitariol = Request.Form["precio_unitariol"].ToList();
                var penalizacion = Request.Form["penalizacion"].ToList();

                for (int i = 0; i < id_tipo_servicio.Count; i++)
                {
                    if (!string.IsNullOrEmpty(id_tipo_servicio[i]) && id_tipo_servicio[i] != "0")
                    {
                        bool esMayorista = i < precio_mayorista.Count && precio_mayorista[i] == "true";

                        var servicio = new Dictionary<string, object>
                        {
                            ["id_tipo_servicio"] = id_tipo_servicio[i],
                            ["precio_mayorista"] = esMayorista,
                            ["unidad_medida"] = i < unidad_medida.Count ? unidad_medida[i] : "",
                            ["cantidad"] = ParseDec(cantidad, i, 1),
                            ["precio_unitario"] = ParseDec(precio_unitario, i, 0),
                            ["precio_unitariol"] = ParseDec(precio_unitariol, i, 0),
                            ["penalizacion"] = ParseDec(penalizacion, i, 0),
                            ["precio_penalizacion"] = 0
                        };

                        servicios.Add(servicio);
                    }
                }

                // ⭐ Si no vinieron por inputs normales, intentar leer el JSON
                if (Request.Form.ContainsKey("serviciosJSON") && !string.IsNullOrEmpty(Request.Form["serviciosJSON"]))
                {
                    try
                    {
                        var json = Request.Form["serviciosJSON"].ToString();
                        var serviciosJson = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json);
                        if (serviciosJson != null && serviciosJson.Count > 0)
                        {
                            servicios.Clear();
                            foreach (var s in serviciosJson)
                            {
                                var servicioDict = new Dictionary<string, object>
                                {
                                    ["id_tipo_servicio"] = s["id_tipo_servicio"].GetString(),
                                    ["precio_mayorista"] = s["precio_mayorista"].GetBoolean(),
                                    ["unidad_medida"] = s["unidad_medida"].GetString() ?? "",
                                    ["cantidad"] = s["cantidad"].GetDecimal(),
                                    ["precio_unitario"] = s["precio_unitario"].GetDecimal(),
                                    ["precio_unitariol"] = s["precio_unitariol"].GetDecimal(),
                                    ["penalizacion"] = s["penalizacion"].GetDecimal(),
                                    ["precio_penalizacion"] = 0
                                };
                                servicios.Add(servicioDict);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Error procesando serviciosJSON: {ex.Message}");
                    }
                }

                bool resultado = ActualizarVisita(model, servicios);

                if (resultado)
                {
                    TempData["SuccessMessage"] = "Visita actualizada exitosamente";
                    return RedirectToAction("Details", new { id = model.folio_inmueble, ticket = model.numero_ticket });
                }
                else
                {
                    TempData["ErrorMessage"] = "Error al actualizar la visita";
                    return RedirectToAction("Details", new { id = model.folio_inmueble, ticket = model.numero_ticket });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error en Save: {ex.Message}");
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction("Details", new { id = model.folio_inmueble, ticket = model.numero_ticket });
            }
        }

        public bool ActualizarVisita(VisitaInmuebleCompletoMV model, List<Dictionary<string, object>> servicios)
        {
            try
            {
                DateTime fechaVisita = model.fecha_visita ?? DateTime.Now;

                if (!string.IsNullOrEmpty(model.Hora))
                {
                    if (TimeSpan.TryParse(model.Hora, out TimeSpan hora))
                    {
                        fechaVisita = fechaVisita.Date.Add(hora);
                    }
                }
                else
                {
                    if (model.fecha_visita.HasValue)
                    {
                        fechaVisita = model.fecha_visita.Value;
                    }
                }

                int tipoServicio = 0, precioMayorista = 0, unidadMedida = 0;
                decimal cantidad = 1, precioUnitario = 0, precioUnitariol = 0, penalizacion = 0;

                if (servicios != null && servicios.Count > 0)
                {
                    var s = servicios[0];
                    tipoServicio = Convert.ToInt32(s["id_tipo_servicio"]);
                    precioMayorista = Convert.ToBoolean(s["precio_mayorista"]) ? 1 : 0;
                    unidadMedida = ExtractInt(s["unidad_medida"]?.ToString() ?? "");
                    cantidad = Convert.ToDecimal(s["cantidad"]);
                    precioUnitario = Convert.ToDecimal(s["precio_unitario"]);
                    precioUnitariol = Convert.ToDecimal(s["precio_unitariol"]);
                    penalizacion = Convert.ToDecimal(s["penalizacion"]);
                }

                string connStr = _configuration.GetValue<bool>("AppSettings:UseAWS")
                    ? _configuration.GetConnectionString("AWS")
                    : _configuration.GetConnectionString("Local");

                using (MySqlConnection cn = new MySqlConnection(connStr))
                {
                    cn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SPU_InmuebleVisita", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@p_id_inmueblevisita", model.id_inmueblevisita);
                        cmd.Parameters.AddWithValue("@p_estatus_visita", model.estatus_visita);
                        cmd.Parameters.AddWithValue("@p_fecha_visita", fechaVisita);
                        cmd.Parameters.AddWithValue("@p_mapa_seguridad", 0);
                        cmd.Parameters.AddWithValue("@p_inclusion", 0);
                        cmd.Parameters.AddWithValue("@p_no_anuncios", 0);
                        cmd.Parameters.AddWithValue("@p_marquesina", 0);
                        cmd.Parameters.AddWithValue("@p_letras_rotuladas", 0);
                        cmd.Parameters.AddWithValue("@p_bandera", 0);
                        cmd.Parameters.AddWithValue("@p_paleta", 0);
                        cmd.Parameters.AddWithValue("@p_unipolar", 0);
                        cmd.Parameters.AddWithValue("@p_totem", 0);
                        cmd.Parameters.AddWithValue("@p_contrato_renta", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_sucursal_precio", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_totales", 0.00m);
                        cmd.Parameters.AddWithValue("@p_no_comparables", 0);
                        cmd.Parameters.AddWithValue("@p_valor_mercado", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_rango_inf", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_rango_sup", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_rango_inf2", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_rango_sup2", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_rango_inf3", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_rango_sup3", 0.00m);
                        cmd.Parameters.AddWithValue("@p_id_b_cg_valor_mercado", 0);
                        cmd.Parameters.AddWithValue("@p_id_b_cg_conservacion", model.id_b_cg_conservacion);
                        cmd.Parameters.AddWithValue("@p_aire_acondicionado", model.aire_acondicionado ? 1 : 0);
                        cmd.Parameters.AddWithValue("@p_planta_emergencia", RecortarTexto(model.planta_emergencia, 25));
                        cmd.Parameters.AddWithValue("@p_impermeabilizacion", "");
                        cmd.Parameters.AddWithValue("@p_medidor", RecortarTexto(model.medidor, 25));
                        cmd.Parameters.AddWithValue("@p_medidor_direccion", "");
                        cmd.Parameters.AddWithValue("@p_agua_toma", RecortarTexto(model.agua_toma, 25));
                        cmd.Parameters.AddWithValue("@p_agua_toma_direccion", "");
                        cmd.Parameters.AddWithValue("@p_practicajas", 0);
                        cmd.Parameters.AddWithValue("@p_practicajas_servicio", 0);
                        cmd.Parameters.AddWithValue("@p_ventanillas", 0);
                        cmd.Parameters.AddWithValue("@p_ventanillas_servicio", 0);
                        cmd.Parameters.AddWithValue("@p_cajeros_automaticos", 0);
                        cmd.Parameters.AddWithValue("@p_cajeros_automaticos_servicio", 0);
                        cmd.Parameters.AddWithValue("@p_cajones_estacionamiento", model.cajones_estacionamiento);
                        cmd.Parameters.AddWithValue("@p_cajones_estacionamiento_servicio", 0);
                        cmd.Parameters.AddWithValue("@p_cajones_estacionamiento_ejecutivo", 0);
                        cmd.Parameters.AddWithValue("@p_cajones_estacionamiento_ejecutivo_servicio", 0);
                        cmd.Parameters.AddWithValue("@p_operador_estacionamiento", "");
                        cmd.Parameters.AddWithValue("@p_libre", 0);
                        cmd.Parameters.AddWithValue("@p_cortesias", 0);
                        cmd.Parameters.AddWithValue("@p_concesionaria", 0);
                        cmd.Parameters.AddWithValue("@p_valet_parking", 0);
                        cmd.Parameters.AddWithValue("@p_personal_exterior", 0);

                        cmd.Parameters.AddWithValue("@p_fachada_inmueble", model.fachada_inmueble ?? "");
                        cmd.Parameters.AddWithValue("@p_fachada_inmueble_salida", model.fachada_inmueble_salida ?? "");
                        cmd.Parameters.AddWithValue("@p_fachada_fraccionamiento", model.fachada_fraccionamiento ?? "");
                        cmd.Parameters.AddWithValue("@p_alrededor_1", model.alrededor_1 ?? "");
                        cmd.Parameters.AddWithValue("@p_alrededor_2", model.alrededor_2 ?? "");
                        cmd.Parameters.AddWithValue("@p_alrededor_3", model.alrededor_3 ?? "");
                        cmd.Parameters.AddWithValue("@p_sala_comedor", model.sala_comedor ?? "");
                        cmd.Parameters.AddWithValue("@p_cocina", model.cocina ?? "");
                        cmd.Parameters.AddWithValue("@p_bano_1", model.bano_1 ?? "");
                        cmd.Parameters.AddWithValue("@p_bano_2", model.bano_2 ?? "");
                        cmd.Parameters.AddWithValue("@p_bano_3", model.bano_3 ?? "");
                        cmd.Parameters.AddWithValue("@p_medio_bano_1", model.medio_bano_1 ?? "");
                        cmd.Parameters.AddWithValue("@p_medio_bano_2", model.medio_bano_2 ?? "");
                        cmd.Parameters.AddWithValue("@p_recamara_1", model.recamara_1 ?? "");
                        cmd.Parameters.AddWithValue("@p_recamara_2", model.recamara_2 ?? "");
                        cmd.Parameters.AddWithValue("@p_recamara_3", model.recamara_3 ?? "");
                        cmd.Parameters.AddWithValue("@p_recamara_4", model.recamara_4 ?? "");
                        cmd.Parameters.AddWithValue("@p_escaleras", model.escaleras ?? "");
                        cmd.Parameters.AddWithValue("@p_patio_delantero", model.patio_delantero ?? "");
                        cmd.Parameters.AddWithValue("@p_patio_trasero", model.patio_trasero ?? "");
                        cmd.Parameters.AddWithValue("@p_estacionamiento", model.estacionamiento ?? "");
                        cmd.Parameters.AddWithValue("@p_area_lavado", model.area_lavado ?? "");
                        cmd.Parameters.AddWithValue("@p_terraza", model.terraza ?? "");
                        cmd.Parameters.AddWithValue("@p_medidor_agua", model.medidor_agua ?? "");
                        cmd.Parameters.AddWithValue("@p_medidor_energia_electrica", model.medidor_energia_electrica ?? "");
                        cmd.Parameters.AddWithValue("@p_medidor_gas", model.medidor_gas ?? "");
                        cmd.Parameters.AddWithValue("@p_boiler", model.boiler ?? "");
                        cmd.Parameters.AddWithValue("@p_amenidades", model.amenidades ?? "");

                        cmd.Parameters.AddWithValue("@p_observaciones", RecortarTexto(model.observaciones, 820));
                        cmd.Parameters.AddWithValue("@p_conclusiones", RecortarTexto(model.conclusiones, 820));
                        cmd.Parameters.AddWithValue("@p_vinculo_mapa", "");
                        cmd.Parameters.AddWithValue("@p_m2_terreno", 0.00m);
                        cmd.Parameters.AddWithValue("@p_area_rentable", 0.00m);
                        cmd.Parameters.AddWithValue("@p_m2_construccion", 0.00m);
                        cmd.Parameters.AddWithValue("@p_superficie_estacionamiento", 0.00m);
                        cmd.Parameters.AddWithValue("@p_valor_comercial", 0.00m);
                        cmd.Parameters.AddWithValue("@p_id_b_variacion_inmueble", 1);
                        cmd.Parameters.AddWithValue("@p_revisado", 0);
                        cmd.Parameters.AddWithValue("@p_vistado", model.vistado ? 1 : 0);
                        cmd.Parameters.AddWithValue("@p_especial", model.especial ? 1 : 0);
                        cmd.Parameters.AddWithValue("@p_especial_otro", "");
                        cmd.Parameters.AddWithValue("@p_requiereMantenimiento", 0);
                        cmd.Parameters.AddWithValue("@p_mantenimiento", RecortarTexto(model.mantenimiento, 400));
                        cmd.Parameters.AddWithValue("@p_aire_acondicionado2", RecortarTexto(model.aire_acondicionado2, 25));
                        cmd.Parameters.AddWithValue("@p_NSE_1", "");
                        cmd.Parameters.AddWithValue("@p_NSE_2", "");
                        cmd.Parameters.AddWithValue("@p_vandalizado", "");
                        cmd.Parameters.AddWithValue("@p_invadido", RecortarTexto(model.invadido, 25));
                        cmd.Parameters.AddWithValue("@p_desocupado", RecortarTexto(model.desocupado, 25));
                        cmd.Parameters.AddWithValue("@p_estacionamiento2", "");
                        cmd.Parameters.AddWithValue("@p_tipificacion", RecortarTexto(model.tipificacion, 25));
                        cmd.Parameters.AddWithValue("@p_asentamiento", "");
                        cmd.Parameters.AddWithValue("@p_tendencia", "");
                        cmd.Parameters.AddWithValue("@p_segmento", "");
                        cmd.Parameters.AddWithValue("@p_areas_convivencia", "No");
                        cmd.Parameters.AddWithValue("@p_areas_convivencia_desc", "");
                        cmd.Parameters.AddWithValue("@p_anuncio", RecortarTexto(model.anuncio, 250));
                        cmd.Parameters.AddWithValue("@p_comentario", RecortarTexto(model.comentario, 250));
                        cmd.Parameters.AddWithValue("@p_requiereObservacion", 0);
                        cmd.Parameters.AddWithValue("@p_numero_ticket", model.numero_ticket ?? "");
                        cmd.Parameters.AddWithValue("@p_id_servicio", model.id_servicio);
                        cmd.Parameters.AddWithValue("@p_id_estatus_servicio", model.id_estatus_servicio);

                        cmd.Parameters.AddWithValue("@p_id_tipo_servicio", tipoServicio);
                        cmd.Parameters.AddWithValue("@p_precio_mayorista", precioMayorista);
                        cmd.Parameters.AddWithValue("@p_unidad_medida", unidadMedida);
                        cmd.Parameters.AddWithValue("@p_precio_unitario", precioUnitario);
                        cmd.Parameters.AddWithValue("@p_precio_unitariol", precioUnitariol);
                        cmd.Parameters.AddWithValue("@p_penalizacion", penalizacion);
                        cmd.Parameters.AddWithValue("@p_cantidad", cantidad);

                        cmd.ExecuteNonQuery();
                    }
                }

                // ⭐ PROTECCIÓN 3: SOLO borrar/insertar servicios si vienen en el POST
                if (servicios != null && servicios.Count > 0)
                {
                    using (MySqlConnection cn = new MySqlConnection(connStr))
                    {
                        cn.Open();
                        using (MySqlCommand cmdDelete = new MySqlCommand("DELETE FROM fm_visitaservicio WHERE id_inmueblevisita = @id", cn))
                        {
                            cmdDelete.Parameters.AddWithValue("@id", model.id_inmueblevisita);
                            cmdDelete.ExecuteNonQuery();
                        }

                        string queryServicio = @"
                            INSERT INTO fm_visitaservicio
                            (id_inmueblevisita, id_tipo_servicio, precio_mayorista, unidad_medida, cantidad, precio_unitario, precio_unitariol, penalizacion, precio_penalizacion, status_visitaservicio)
                            VALUES (@id_inmueblevisita, @id_tipo_servicio, @precio_mayorista, @unidad_medida, @cantidad, @precio_unitario, @precio_unitariol, @penalizacion, 0, 1)";

                        foreach (var s in servicios)
                        {
                            using (MySqlCommand cmdIns = new MySqlCommand(queryServicio, cn))
                            {
                                cmdIns.Parameters.AddWithValue("@id_inmueblevisita", model.id_inmueblevisita);
                                cmdIns.Parameters.AddWithValue("@id_tipo_servicio", Convert.ToInt32(s["id_tipo_servicio"]));
                                cmdIns.Parameters.AddWithValue("@precio_mayorista", Convert.ToBoolean(s["precio_mayorista"]) ? 1 : 0);
                                cmdIns.Parameters.AddWithValue("@unidad_medida", s["unidad_medida"]?.ToString() ?? "");
                                cmdIns.Parameters.AddWithValue("@cantidad", Convert.ToDecimal(s["cantidad"]));
                                cmdIns.Parameters.AddWithValue("@precio_unitario", Convert.ToDecimal(s["precio_unitario"]));
                                cmdIns.Parameters.AddWithValue("@precio_unitariol", Convert.ToDecimal(s["precio_unitariol"]));
                                cmdIns.Parameters.AddWithValue("@penalizacion", Convert.ToDecimal(s["penalizacion"]));
                                cmdIns.ExecuteNonQuery();
                            }
                        }
                    }
                }
                else
                {
                    _logger.LogWarning($"Ticket {model.numero_ticket}: no se enviaron servicios en el POST, se conservan los existentes.");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en ActualizarVisita: {ex.Message}");
                return false;
            }
        }

        [HttpGet]
        public IActionResult DetailsById(int id)
        {
            try
            {
                string query = @"
                    SELECT cg.folioinmueble, fv.numero_ticket
                    FROM fm_inmueblevisita fv
                    INNER JOIN cginmuebles cg ON fv.id_inmueble = cg.id_inmueble
                    WHERE fv.id_inmueblevisita = @id";

                var dt = _db.GetDataTable(query, new MySqlParameter("@id", id));

                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"No se encontró la visita con ID: {id}";
                    return RedirectToAction("Index");
                }

                var row = dt.Rows[0];
                var folio = row["folioinmueble"]?.ToString() ?? "";
                var ticket = row["numero_ticket"]?.ToString() ?? "";

                return RedirectToAction("Details", new { id = folio, ticket = ticket });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en DetailsById: {ex.Message}");
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                string query = @"
                    SELECT cg.folioinmueble, fv.numero_ticket
                    FROM fm_inmueblevisita fv
                    INNER JOIN cginmuebles cg ON fv.id_inmueble = cg.id_inmueble
                    WHERE fv.id_inmueblevisita = @id";

                var dt = _db.GetDataTable(query, new MySqlParameter("@id", id));

                if (dt.Rows.Count == 0)
                {
                    TempData["ErrorMessage"] = $"No se encontró la visita con ID: {id}";
                    return RedirectToAction("Index");
                }

                var row = dt.Rows[0];
                var folio = row["folioinmueble"]?.ToString() ?? "";
                var ticket = row["numero_ticket"]?.ToString() ?? "";

                return RedirectToAction("Details", new { id = folio, ticket = ticket });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Edit: {ex.Message}");
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetImagenesS3(string folio, string ticket = null)
        {
            try
            {
                if (string.IsNullOrEmpty(folio))
                    return Json(new { success = false, error = "Folio no proporcionado", imagenes = new List<object>() });

                int idCartera = ObtenerIdCartera();
                var inmueble = _data.ObtenerInmueblePorFolio(folio, idCartera);
                if (inmueble == null || inmueble.id_inmueble == 0)
                    return Json(new { success = false, error = "Inmueble no encontrado", imagenes = new List<object>() });

                string queryVisita;
                var parameters = new List<MySqlParameter>();
                if (!string.IsNullOrEmpty(ticket))
                {
                    queryVisita = "SELECT * FROM fm_inmueblevisita WHERE numero_ticket = @ticket LIMIT 1";
                    parameters.Add(new MySqlParameter("@ticket", ticket));
                }
                else
                {
                    queryVisita = "SELECT * FROM fm_inmueblevisita WHERE id_inmueble = @id_inmueble ORDER BY fecha_visita DESC LIMIT 1";
                    parameters.Add(new MySqlParameter("@id_inmueble", inmueble.id_inmueble));
                }
                var dtVisita = _db.GetDataTable(queryVisita, parameters.ToArray());

                var nombresPermitidos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (dtVisita.Rows.Count > 0)
                {
                    var row = dtVisita.Rows[0];
                    foreach (var campo in CamposFoto)
                    {
                        var valor = dtVisita.Columns.Contains(campo) ? row[campo]?.ToString() : null;
                        if (!string.IsNullOrWhiteSpace(valor))
                            nombresPermitidos.Add(valor.Trim());
                    }
                }

                var s3Service = HttpContext.RequestServices.GetService<S3Service>();
                if (s3Service == null)
                    return Json(new { success = false, error = "Servicio S3 no disponible", imagenes = new List<object>() });

                var todasLasImagenes = await s3Service.ListarImagenesPorCarpeta(inmueble.id_inmueble.ToString());

                var imagenesFiltradas = todasLasImagenes
                    .Where(img => nombresPermitidos.Contains(img.Nombre))
                    .ToList();

                var resultado = imagenesFiltradas.Select(img => new
                {
                    key = img.Key,
                    url = img.Url,
                    nombre = img.Nombre,
                    fecha = img.FechaImagen ?? img.UltimaModificacion,
                    tamanio = img.Tamanio,
                    tipo = img.TipoImagen
                }).ToList();

                return Json(new { success = true, imagenes = resultado });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetImagenesS3: {ex.Message}");
                return Json(new { success = false, error = ex.Message, imagenes = new List<object>() });
            }
        }

        public class ServicioJson
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
        }

        public class TipoServicioJson
        {
            public int id { get; set; }
            public string servicio { get; set; }
            public string codigo { get; set; }
            public string nombre { get; set; }
            public decimal? pu_prov_min { get; set; }
            public decimal? pu_lomelin_min { get; set; }
            public decimal? penal_min { get; set; }
            public decimal? pu_prov_may { get; set; }
            public decimal? pu_lomelin_may { get; set; }
            public decimal? penal_may { get; set; }
            public string? unidad_medida_min { get; set; }
            public string? unidad_medida_may { get; set; }
            public bool es_extraordinario { get; set; }
        }

        public class TicketRequest
        {
            public string numero_ticket { get; set; }
        }

        private static decimal ParseDec(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return 0;
            val = val.Replace("$", "").Replace(",", "").Trim();
            return decimal.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0;
        }

        private static decimal ParseDec(List<string> lista, int i, decimal def = 0)
        {
            if (lista == null || i >= lista.Count) return def;
            return ParseDec(lista[i]);
        }

        private static int ExtractInt(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return 0;
            var match = System.Text.RegularExpressions.Regex.Match(val, @"\d+");
            return match.Success ? Convert.ToInt32(match.Value) : 0;
        }

        private string RecortarTexto(string input, int maxLength)
        {
            if (string.IsNullOrEmpty(input)) return "";
            return input.Length <= maxLength ? input : input.Substring(0, maxLength);
        }
    }
}