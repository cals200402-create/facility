using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace WebGestoriaCore.Controllers
{
    // Solo una definición del modelo para evitar errores de ambigüedad
    public class ServicioModel
    {
        public int id { get; set; }
        public string servicio { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }

        // Campos para Precio Minorista
        public string unidad_medida_min { get; set; }
        public decimal pu_prov_min { get; set; }
        public decimal pu_lomelin_min { get; set; }
        public decimal penal_min { get; set; }

        // Campos para Precio Mayorista
        public string unidad_medida_may { get; set; }
        public decimal pu_prov_may { get; set; }
        public decimal pu_lomelin_may { get; set; }
        public decimal penal_may { get; set; }

        public string nota { get; set; }
    }

    public class TipoServiciosController : Controller
    {
        private readonly string _jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Tiposervicio.json");

        private List<string> ListaServicios = new List<string> {
            "Recepción Física del Inmueble", "Limpiezas Básica", "Limpieza Mayor",
            "Limpieza de Áreas Verdes", "Limpieza de Vidrios de Altura", "Limpieza de Tinacos o Cisternas",
            "Fumigación", "Poda, Tala de Árboles", "Apertura para acceso a los inmuebles",
            "Mantenimiento Preventivo", "Mantenimiento Correctivo", "Mantenimiento de Elevadores",
            "Mantenimiento Hidroneumático", "Impermeabilización", "Desazolve", "Retiro de Escombro"
        };

        private List<string> UnidadesMedida = new List<string> {
            "Inmueble", "m2", "Servicio", "Puerta", "Ventana", "Pieza", "Litros", "metro cuadrado", "metro lineal"
        };

        // Método para cargar las listas y evitar el error ArgumentNullException (Parameter 'items')
        private void CargarCombos()
        {
            ViewBag.Servicios = ListaServicios;
            ViewBag.Unidades = UnidadesMedida;
        }

        private List<ServicioModel> LeerDatos()
        {
            if (!System.IO.File.Exists(_jsonPath)) return new List<ServicioModel>();
            try
            {
                string jsonString = System.IO.File.ReadAllText(_jsonPath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<ServicioModel>>(jsonString, options) ?? new List<ServicioModel>();
            }
            catch { return new List<ServicioModel>(); }
        }

        private void GuardarDatos(List<ServicioModel> lista)
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            System.IO.File.WriteAllText(_jsonPath, JsonSerializer.Serialize(lista, opciones));
        }

        // --- ACCIONES ---

        public IActionResult Index() => View(LeerDatos());

        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServicioModel nuevo)
        {
            if (nuevo != null)
            {
                var lista = LeerDatos();
                nuevo.id = lista.Any() ? lista.Max(s => s.id) + 1 : 1;
                lista.Add(nuevo);
                GuardarDatos(lista);
                return RedirectToAction(nameof(Index));
            }
            CargarCombos();
            return View(nuevo);
        }

        public IActionResult Edit(int id)
        {
            var item = LeerDatos().FirstOrDefault(x => x.id == id);
            if (item == null) return NotFound();

            CargarCombos();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ServicioModel editado)
        {
            if (editado == null) return BadRequest();

            var lista = LeerDatos();
            var index = lista.FindIndex(x => x.id == editado.id);

            if (index != -1)
            {
                lista[index] = editado;
                GuardarDatos(lista);
                return RedirectToAction(nameof(Index));
            }

            CargarCombos();
            return View(editado);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var lista = LeerDatos();
            lista.RemoveAll(x => x.id == id);
            GuardarDatos(lista);
            return RedirectToAction(nameof(Index));
        }
    }
}