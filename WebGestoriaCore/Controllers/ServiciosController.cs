using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using WebGestoriaCore.Models;

namespace WebGestoriaCore.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly string _jsonPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "wwwroot", "servicios.json");

        private List<ServicioSimple> ObtenerServicios()
        {
            if (!System.IO.File.Exists(_jsonPath)) return new List<ServicioSimple>();
            var json = System.IO.File.ReadAllText(_jsonPath);
            return JsonSerializer.Deserialize<List<ServicioSimple>>(json) ?? new List<ServicioSimple>();
        }

        private void GuardarServicios(List<ServicioSimple> lista)
        {
            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_jsonPath, json);
        }

        public IActionResult Index()
        {
            var lista = ObtenerServicios();
            return View(lista);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(string nombre_servicio)
        {
            if (!string.IsNullOrEmpty(nombre_servicio))
            {
                var lista = ObtenerServicios();
                int nuevoId = lista.Any() ? lista.Max(s => s.Id) + 1 : 1;
                lista.Add(new ServicioSimple { Id = nuevoId, Nombre = nombre_servicio });
                GuardarServicios(lista);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var lista = ObtenerServicios();
            var servicio = lista.FirstOrDefault(s => s.Id == id);
            if (servicio == null) return NotFound();

            ViewBag.NombreServicio = servicio.Nombre;
            ViewBag.IdServicio = servicio.Id;
            return View();
        }

        [HttpPost]
        public IActionResult Edit(int id, string nombre_servicio)
        {
            if (!string.IsNullOrEmpty(nombre_servicio))
            {
                var lista = ObtenerServicios();
                var servicio = lista.FirstOrDefault(s => s.Id == id);
                if (servicio != null)
                {
                    servicio.Nombre = nombre_servicio;
                    GuardarServicios(lista);
                }
            }
            return RedirectToAction("Index");
        }

        // --- NUEVO MÉTODO PARA ELIMINAR ---
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var lista = ObtenerServicios();
            var servicio = lista.FirstOrDefault(s => s.Id == id);

            if (servicio != null)
            {
                lista.Remove(servicio);
                GuardarServicios(lista);
            }

            return RedirectToAction("Index");
        }
    }
}