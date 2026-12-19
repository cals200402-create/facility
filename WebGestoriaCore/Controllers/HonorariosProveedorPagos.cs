using Gestoria.Data.Data;
using Gestoria.Model;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using WebGestoriaCore.Business;
using WebGestoriaCore.Helpers;

namespace WebGestoriaCore.Controllers
{
    public class HonorariosProveedorPagosController : Controller
    {
        private readonly Usuario _user;
        private int opcion = 2;
        private bool colliers = false;
        private string titulo = "Proveedor de servicios";
        public HonorariosProveedorPagosController(IHttpContextAccessor httpContextAccessor)
        {
            _user = httpContextAccessor.HttpContext?.User.getUsrSession() ?? new Usuario();
        }

        // GET: Pagos
        public ActionResult Index()
        {
            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            ViewBag.Title = titulo;
            ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 1, opcion);
            ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 1, opcion);

            return View();
        }

        // GET: Pagos/Details/5
        public ActionResult Details(Int64 id)
        {
            ViewBag.Colliers = colliers;
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrlFechaPago_(id, 0, 0, opcion);
            return View(factDetalleGrl);
        }

        // GET: Pagos/Create
        public ActionResult Create()
        {

            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            ViewBag.Filtro = 1;
            ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);
            ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);

            return View(new FactDetalleGrl { Fecha = DateTime.Now, Periodo = DateTime.Now.Year });
        }

        // POST: Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FactDetalleGrl factDetalleGrl)
        {
            try
            {

                ViewBag.Tramites = bSelectListItem.CgTramites();
                ViewBag.Colliers = colliers;
                ViewBag.Title = "Pagar. " + titulo;
                ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);
                ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);
                ViewBag.Filtro = 2;


                factDetalleGrl.Observaciones = "";
                return RedirectToAction(nameof(Create));
                // return View();
            }
            catch
            {
                return View();
            }
        }

        // GET: Pagos/Edit/5
        public ActionResult Edit(Int64 id)
        {
            ViewBag.Colliers = colliers;
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrlFechaPago_(id, 0, 0, opcion);

            return View(factDetalleGrl);
        }

        // POST: Pagos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Int64 id, FactDetalleGrl factDetalleGrl)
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
        public ActionResult Delete(Int64 id)
        {
            FactPagoGrl factPagoGrl = DataCapturaPagos.GetFactPagoGrl_(id, opcion);
            return View(factPagoGrl);
        }

        // POST: Pagos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Int64 id, FactPagoGrl factPagoGrl)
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
        public ActionResult ConsultaComprobanteIndex(Int64 IdInmueble, string Clasificacion, int Periodo, int Filtro)//Listo Pagadas
        {
            ViewBag.Colliers = colliers;
            if (Filtro == 1)
            {
                return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, _user.idCartera, _user.IdUsuario, 1, opcion));
            }
            else
            {
                return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, _user.idCartera, _user.IdUsuario, 1, opcion));
            }

        }
        [HttpGet]
        public ActionResult ConsultaComprobante(Int64 IdInmueble, string Clasificacion, int Periodo, int Filtro)//Listo No pagadas
        {
            ViewBag.Colliers = colliers;
            if (Filtro == 1)
            {
                return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, _user.idCartera, _user.IdUsuario, 0, opcion));
            }
            else
            {
                return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, _user.idCartera, _user.IdUsuario, 0, opcion));
            }

        }
        [HttpGet]
        public ActionResult ConsultaSelectInmueble(int Periodo, int Pagada)//Listo
        {
            return Json(bSelectListItem.fDGInmueblesByUsuario(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion)); ;
        }

        [HttpGet]
        public ActionResult ConsultaSelectClasificacion(int Periodo, int Pagada)//Listo
        {
            return Json(bSelectListItem.fDGClasificacionByUsuario(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion)); ;
        }

        [HttpPost]
        public ActionResult GuardaPago(Int64 IdFactura, string Observaciones, double Importe, double IVA, DateTime Fecha)
        {

            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(IdFactura, _user.IdUsuario, 0, opcion, _user.idCartera, _user.IdUsuario);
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

            FactPagoGrl factPagoGrl = new FactPagoGrl { IdFactura = IdFactura, Observaciones = Observaciones, Importe = Importe, IVA = IVA, Fecha = Fecha, IdCartera = _user.idCartera };

            //return PartialView("parcialList", DataCapturaPagos.InsertFactPagoGrl(factPagoGrl, opcion));

            DataCapturaPagos.InsertFactPagoGrl(factPagoGrl, opcion);
            return Json(true);
        }

    }
}
