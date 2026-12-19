using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using WebGestoriaCore.Data;

namespace WebGestoriaCore.Controllers
{
    public class InmueblesController : Controller
    {
        private readonly DataInmueble _dataInmueble;

        public InmueblesController(DataInmueble dataInmueble)
        {
            _dataInmueble = dataInmueble;
        }

        // ================= LISTADO (INDEX) =================
        public IActionResult Index(string buscar = "")
        {
            try
            {
                var dt = _dataInmueble.GetInmuebles(buscar);
                var dtSinDuplicados = FiltrarDuplicados(dt);

                ViewBag.FiltroBuscar = buscar;
                ViewBag.TotalRegistros = dtSinDuplicados.Rows.Count;

                if (TempData["NuevoFolio"] != null)
                {
                    ViewBag.NuevoFolio = TempData["NuevoFolio"].ToString();
                }

                return View(dtSinDuplicados);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorDB = "Error al cargar datos: " + ex.Message;
                return View();
            }
        }

        // ==========================
        // FILTRAR DUPLICADOS EN MEMORIA
        // ==========================
        private DataTable FiltrarDuplicados(DataTable dtOriginal)
        {
            DataTable dtFiltrado = dtOriginal.Clone();
            var foliosVistos = new HashSet<string>();

            foreach (DataRow row in dtOriginal.Rows)
            {
                string folio = row["folioinmueble"].ToString();
                if (!string.IsNullOrEmpty(folio) && !foliosVistos.Contains(folio))
                {
                    foliosVistos.Add(folio);
                    dtFiltrado.ImportRow(row);
                }
            }

            return dtFiltrado;
        }

        // ================= CREATE (GET) =================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Carteras = _dataInmueble.GetCarterasActivas();
            return View();
        }

        // ================= CREATE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IFormCollection form)
        {
            try
            {
                string folioInmueble = form["folioinmueble"].ToString().Trim().ToUpper();

                // Verificar duplicados
                var dt = _dataInmueble.GetInmuebles("");
                foreach (DataRow row in dt.Rows)
                {
                    if (row["folioinmueble"].ToString().ToUpper() == folioInmueble)
                    {
                        TempData["ErrorDB"] = $"El folio '{folioInmueble}' ya existe en el sistema. No se puede duplicar.";
                        ViewBag.Carteras = _dataInmueble.GetCarterasActivas();
                        return View();
                    }
                }

                var datos = new Dictionary<string, object>
                {
                    ["folioinmueble"] = folioInmueble,
                    ["foliogenerico"] = form["foliogenerico"].ToString().Trim().ToUpper(),
                    ["idInventario"] = form["idInventario"].ToString(),
                    ["calle"] = form["calle"].ToString().Trim(),
                    ["noext"] = form["noext"].ToString().Trim(),
                    ["noint"] = form["noint"].ToString().Trim(),
                    ["colonia"] = form["colonia"].ToString().Trim(),
                    ["municipio"] = form["municipio"].ToString().Trim(),
                    ["estado"] = form["estado"].ToString(),
                    ["cp"] = form["cp"].ToString(),
                    ["manzana"] = form["manzana"].ToString().Trim(),
                    ["lote"] = form["lote"].ToString().Trim(),
                    ["referencia_calle"] = form["referencia_calle"].ToString().Trim(),
                    ["referencia_calle2"] = form["referencia_calle2"].ToString().Trim(),
                    ["latitud"] = form["latitud"].ToString(),
                    ["longitud"] = form["longitud"].ToString(),
                    ["link_maps"] = form["link_maps"].ToString(),
                    ["estatusposesion"] = GetNombrePosesion(form["id_b_cg_inmuebles_estatus"].ToString()),
                    ["id_b_cg_clasificacion"] = form["id_b_cg_clasificacion"].ToString(),
                    ["id_b_cg_region"] = form["id_b_cg_region"].ToString(),
                    ["id_b_cg_inmuebles_estatus"] = form["id_b_cg_inmuebles_estatus"].ToString(),
                    ["m2_terreno"] = LimpiarNumero(form["m2_terreno"].ToString()),
                    ["m2_construccion"] = LimpiarNumero(form["m2_construccion"].ToString()),
                    ["m2_estacionamiento"] = LimpiarNumero(form["m2_estacionamiento"].ToString()),
                    ["cajones_estacionamiento"] = form["cajones_estacionamiento"].ToString(),
                    ["comentario"] = form["comentario"].ToString(),
                    ["IDCARTERA"] = form["IDCARTERA"].ToString()
                };

                int idInsertado = _dataInmueble.InsertarInmueble(datos);

                if (idInsertado > 0)
                {
                    // ⭐ El método ClonarInmuebleACarteraHermana ya se encarga de clonar a la cartera
                    // hermana y de asignar AMBOS (original y clon) a todos los usuarios activos.
                    _dataInmueble.ClonarInmuebleACarteraHermana(idInsertado);

                    TempData["Success"] = $"Inmueble {folioInmueble} creado con éxito y asignado a todos los usuarios en ambas carteras.";
                    TempData["NuevoFolio"] = folioInmueble;
                }
                else
                {
                    TempData["ErrorDB"] = "No se pudo insertar el registro.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorDB"] = "Error al guardar: " + ex.Message;
                ViewBag.Carteras = _dataInmueble.GetCarterasActivas();
                return View();
            }
        }

        // ================= DETAILS (GET) =================
        [HttpGet]
        public IActionResult Details(string id)
        {
            try
            {
                var row = _dataInmueble.ObtenerInmueblePorId(id);
                if (row == null) return NotFound();

                ViewBag.Carteras = _dataInmueble.GetCarterasActivas();
                return View(row);
            }
            catch (Exception ex)
            {
                TempData["ErrorDB"] = "Error al cargar datos: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ================= GUARDAR EDICIÓN (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(IFormCollection form)
        {
            try
            {
                string folioInmueble = form["folioinmueble"].ToString().Trim().ToUpper();

                var datos = new Dictionary<string, object>
                {
                    ["folioinmueble"] = folioInmueble,
                    ["foliogenerico"] = form["foliogenerico"].ToString().Trim().ToUpper(),
                    ["idInventario"] = form["idInventario"].ToString(),
                    ["calle"] = form["calle"].ToString().Trim(),
                    ["noext"] = form["noext"].ToString().Trim(),
                    ["noint"] = form["noint"].ToString().Trim(),
                    ["colonia"] = form["colonia"].ToString().Trim(),
                    ["municipio"] = form["municipio"].ToString().Trim(),
                    ["estado"] = form["estado"].ToString(),
                    ["cp"] = form["cp"].ToString(),
                    ["manzana"] = form["manzana"].ToString().Trim(),
                    ["lote"] = form["lote"].ToString().Trim(),
                    ["referencia_calle"] = form["referencia_calle"].ToString().Trim(),
                    ["referencia_calle2"] = form["referencia_calle2"].ToString().Trim(),
                    ["latitud"] = form["latitud"].ToString(),
                    ["longitud"] = form["longitud"].ToString(),
                    ["link_maps"] = form["link_maps"].ToString(),
                    ["estatusposesion"] = GetNombrePosesion(form["id_b_cg_inmuebles_estatus"].ToString()),
                    ["id_b_cg_clasificacion"] = form["id_b_cg_clasificacion"].ToString(),
                    ["id_b_cg_region"] = form["id_b_cg_region"].ToString(),
                    ["id_b_cg_inmuebles_estatus"] = form["id_b_cg_inmuebles_estatus"].ToString(),
                    ["m2_terreno"] = LimpiarNumero(form["m2_terreno"].ToString()),
                    ["m2_construccion"] = LimpiarNumero(form["m2_construccion"].ToString()),
                    ["m2_estacionamiento"] = LimpiarNumero(form["m2_estacionamiento"].ToString()),
                    ["cajones_estacionamiento"] = form["cajones_estacionamiento"].ToString(),
                    ["comentario"] = form["comentario"].ToString(),
                    ["IDCARTERA"] = form["IDCARTERA"].ToString()
                };

                bool resultado = _dataInmueble.ActualizarInmueble(datos);

                if (resultado)
                    TempData["Success"] = $"Inmueble {folioInmueble} actualizado con éxito.";
                else
                    TempData["ErrorDB"] = "No se pudo actualizar el registro.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorDB"] = "Error al guardar: " + ex.Message;
                return RedirectToAction("Details", new { id = form["folioinmueble"].ToString() });
            }
        }

        // ================= DELETE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            try
            {
                bool resultado = _dataInmueble.EliminarInmueble(id);
                if (resultado)
                    TempData["Success"] = $"Inmueble {id} eliminado con éxito.";
                else
                    TempData["ErrorDB"] = $"No se encontró el inmueble {id}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorDB"] = "Error al eliminar: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // ================= FUNCIONES AUXILIARES =================
        private string GetNombrePosesion(string id)
        {
            switch (id)
            {
                case "1": return "ENTREGA DE LLAVES A VENTAS";
                case "2": return "ENTREGA DE LLAVES A BRÓKER REPARADOR";
                case "3": return "LOMELIN";
                case "4": return "PRIMERA VISITA";
                case "5": return "NO VISITADA";
                case "6": return "ENTREGA DE LLAVES A SEGURIDAD";
                case "7": return "INMUEBLE ENTREGADO";
                case "8": return "INVADIDO";
                default: return "";
            }
        }

        private string LimpiarNumero(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return "0";
            valor = valor.Replace(",", "").Replace(" ", "").Trim();
            if (decimal.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal numero))
                return numero.ToString(CultureInfo.InvariantCulture);
            return "0";
        }
    }
}