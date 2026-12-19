using Gestoria.Data.Data;
using Gestoria.Model;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebGestoriaCore.Business;
using WebGestoriaCore.Helpers;

namespace WebGestoriaCore.Controllers
{
    public class ReembolsoPagosController : Controller
    {
        private int opcion = 3;
        private bool colliers = true;
        private string titulo = "Rembolso";
        private int IdUsuario = 0;
        private int idCartera = 0;
        public ReembolsoPagosController(IHttpContextAccessor httpContextAccessor)
        {
            IdUsuario = int.Parse(httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            idCartera = int.Parse(httpContextAccessor.HttpContext?.User.FindFirst("idCartera")?.Value ?? "0");
        }
        // GET: Pagos
        public IActionResult Index()
        {
            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            ViewBag.Title = titulo;
            ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 1, opcion);
            ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 1, opcion);

            return View();
        }
        // GET: Pagos/Details/5
        public IActionResult Details(Int64 id)
        {
            ViewBag.Colliers = colliers;
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrlFechaPago_(id, 0, 0, opcion);
            return View(factDetalleGrl);
        }
        // GET: Pagos/Create
        public IActionResult Create()
        {
            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            ViewBag.Filtro = 1;
            ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);
            ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);

            return View(new FactDetalleGrl { Fecha = DateTime.Now, Periodo = DateTime.Now.Year });
        }
        // POST: Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FactDetalleGrl factDetalleGrl)
        {
            try
            {
                ViewBag.Tramites = bSelectListItem.CgTramites();
                ViewBag.Colliers = colliers;
                ViewBag.Title = "Pagar. " + titulo;
                ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);
                ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);
                ViewBag.Filtro = 2;
                factDetalleGrl.Observaciones = "";
                return RedirectToAction(nameof(Create));
            }
            catch
            {
                return View();
            }
        }
        // GET: Pagos/Edit/5
        public IActionResult Edit(Int64 id)
        {
            ViewBag.Colliers = colliers;
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrlFechaPago_(id, 0, 0, opcion);
            return View(factDetalleGrl);
        }
        // POST: Pagos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Int64 id, FactDetalleGrl factDetalleGrl)
        {
            try
            {
                if (TryValidateModel(factDetalleGrl))
                {
                    ViewBag.Colliers = colliers;
                    return View();
                }
                FactPagoGrl factPagoGrl = DataCapturaPagos.GetFactPagoGrl_(id, opcion);
                factPagoGrl.Fecha = factDetalleGrl.Fecha;
                DataCapturaPagos.UpdateFactPagoGrl(factPagoGrl, opcion);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        // GET: Pagos/Delete/5
        public IActionResult Delete(Int64 id)
        {
            FactPagoGrl factPagoGrl = DataCapturaPagos.GetFactPagoGrl_(id, opcion);
            return View(factPagoGrl);
        }
        // POST: Pagos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Int64 id, FactPagoGrl factPagoGrl)
        {
            try
            {
                if (TryValidateModel(factPagoGrl))
                {
                    return View();
                }
                factPagoGrl.IdFactura = id;
                DataCapturaPagos.DeleteFactPagoGrl(factPagoGrl, opcion);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        [HttpGet]
        public IActionResult ConsultaComprobanteIndex(Int64 IdInmueble, string Clasificacion, int Periodo, int Filtro)//Listo Pagadas
        {
            ViewBag.Colliers = colliers;
            if (Filtro == 1)
            {
                return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, idCartera, IdUsuario, 1, opcion));
            }
            else
            {
                return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, idCartera, IdUsuario, 1, opcion));
            }

        }
        [HttpGet]
        public IActionResult ConsultaComprobante(Int64 IdInmueble, string Clasificacion, int Periodo, int Filtro)//Listo No pagadas
        {
            ViewBag.Colliers = colliers;
            if (Filtro == 1)
            {
                return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, idCartera, IdUsuario, 0, opcion));
            }
            else
            {
                return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, idCartera, IdUsuario, 0, opcion));
            }
        }
        [HttpGet]
        public IActionResult ConsultaSelectInmueble(int Periodo, int Pagada)//Listo
        {
            return Json(bSelectListItem.fDGInmueblesByUsuario(Periodo, idCartera, IdUsuario, Pagada, opcion)); ;
        }
        [HttpGet]
        public IActionResult ConsultaSelectClasificacion(int Periodo, int Pagada)//Listo
        {
            return Json(bSelectListItem.fDGClasificacionByUsuario(Periodo, idCartera, IdUsuario, Pagada, opcion)); ;
        }
        [HttpPost]
        public IActionResult GuardaPago(Int64 IdFactura, string Observaciones, double Importe, double IVA, DateTime Fecha)
        {
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(IdFactura, IdUsuario, 0, opcion, idCartera, IdUsuario);
            if (opcion == 1 || opcion == 3)
            {
                IVA = factDetalleGrl.IVAImporteGentera;
                Importe = factDetalleGrl.ImporteGentera;
            }
            else
            {
                IVA = factDetalleGrl.IVAImporteDylsa;
                Importe = factDetalleGrl.ImporteDylsa;
            }
            FactPagoGrl factPagoGrl = new FactPagoGrl { IdFactura = IdFactura, Observaciones = Observaciones, Importe = Importe, IVA = IVA, Fecha = Fecha, IdCartera = idCartera };
            DataCapturaPagos.InsertFactPagoGrl(factPagoGrl, opcion);
            return Json(true);
        }
    }
}
