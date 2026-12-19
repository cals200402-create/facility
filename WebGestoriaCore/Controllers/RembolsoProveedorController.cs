using Gestoria.Data.Data;
using Gestoria.Model;
using Microsoft.AspNetCore.Mvc;
using WebGestoriaCore.Business;
using WebGestoriaCore.Helpers;

namespace WebGestoriaCore.Controllers
{
    public class RembolsoProveedorController : Controller
    {
        private readonly Usuario _user;
        private int opcion = 4;
        private bool colliers = false;
        private string titulo = "Rembolso proveedor";
        public RembolsoProveedorController(IHttpContextAccessor httpContextAccessor)
        {
            _user = httpContextAccessor.HttpContext?.User.getUsrSession() ?? new Usuario();
        }
        // GET: Pagos
        public IActionResult Index()
        {
            ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
            ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
            ViewBag.Colliers = colliers;
            return View();
        }

        // GET: Pagos/Details/5
        public IActionResult Details(int id)
        {
            ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);
            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(id, 0, 0, opcion, _user.idCartera, _user.IdUsuario);
            return View(factDetalleGrl);
        }

        // GET: Pagos/Create
        public IActionResult Create()
        {
            ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            ViewBag.Title = "Crear. " + titulo;
            ViewBag.Periodo = DateTime.Now.Year;
            return View(new FactDetalleGrl { editando = 1 });
        }

        // POST: Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FactDetalleGrl factDetalleGrl)
        {
            try
            {
                ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
                ViewBag.Tramites = bSelectListItem.CgTramites();
                ViewBag.Colliers = colliers;
                ViewBag.Title = "Crear. " + titulo;
                ViewBag.Periodo = factDetalleGrl.Periodo;
                factDetalleGrl.IdCartera = _user.idCartera;
                DataCapturaComprobante.InsertFactDetalleGrl(factDetalleGrl, opcion);
                return View(factDetalleGrl);
            }
            catch
            {
                return View();
            }
        }

        // GET: Pagos/Edit/5
        public IActionResult Edit(int id)
        {
            ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(id, 0, 0, opcion, _user.idCartera, _user.IdUsuario);
            factDetalleGrl.editando = 2;
            if (factDetalleGrl.PagadaDylsa > 0 || factDetalleGrl.IdCartera != _user.idCartera)
            {
                return RedirectToAction(nameof(Index));
            }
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
                    ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
                    ViewBag.Tramites = bSelectListItem.CgTramites();
                    ViewBag.Colliers = colliers;
                    ViewBag.Title = "Editar. " + titulo;
                    return View(factDetalleGrl);
                }
                factDetalleGrl.IdFactDetalle = id;
                factDetalleGrl.IdCartera = _user.idCartera;
                DataCapturaComprobante.UpdateFactDetalleGrl(factDetalleGrl, opcion);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Pagos/Delete/5
        public IActionResult Delete(int id)
        {
            ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);
            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            ViewBag.Title = "Editar. " + titulo;
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(id, 0, 0, opcion, _user.idCartera, _user.IdUsuario);
            if (factDetalleGrl.PagadaDylsa > 0 || factDetalleGrl.IdCartera != _user.idCartera)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(factDetalleGrl);
        }

        // POST: Pagos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, FactDetalleGrl factDetalleGrl)
        {
            try
            {
                if (TryValidateModel(factDetalleGrl))
                {
                    ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);
                    ViewBag.Tramites = bSelectListItem.CgTramites();
                    ViewBag.Colliers = colliers;
                    ViewBag.Title = "Editar. " + titulo;
                    return View(factDetalleGrl);
                }
                factDetalleGrl.IdFactDetalle = id;
                FactDetalleGrl factDetalleGrlOld = DataCapturaComprobante.GetFactDetalleGrl_(id, 0, 0, opcion, _user.idCartera, _user.IdUsuario);
                ////Se cambia a no pagada
                if (factDetalleGrlOld.PagadaDylsa == 0)
                {
                    List<FactDetalleGrl> factDetalleGrlAuxs = DataCapturaComprobante.GetFactDetalleByInmueble(factDetalleGrlOld.Periodo, factDetalleGrlOld.IdInmueble, _user.idCartera, _user.IdUsuario, 2, opcion - 1).FindAll(x => x.NoFacturaComprobante.Equals(factDetalleGrlOld.NoFacturaComprobante));//ClasificacionGentera
                    if (factDetalleGrlAuxs != null && factDetalleGrlAuxs.Count == 1)
                    {
                        DataCapturaComprobante.UpdateFactDetalleGrlTransferencia(factDetalleGrlAuxs[0].IdFactDetalle, opcion - 1, 0);
                    }
                    DataCapturaComprobante.DeleteFactDetalleGrl(factDetalleGrl, opcion);
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public IActionResult Registra()
        {

            ViewBag.Tramites = bSelectListItem.CgTramites();
            ViewBag.Colliers = colliers;
            ViewBag.Title = "Pagar. " + titulo;
            ViewBag.Clasificacion = bSelectListItem.fDGClasificacionTransferenciaByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 0, opcion);
            return View();
        }

        // POST: Pagos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registra(int id, FactDetalleGrl factDetalleGrl)
        {
            try
            {
                ViewBag.Tramites = bSelectListItem.CgTramites();
                ViewBag.Colliers = colliers;
                ViewBag.Title = "Pagar. " + titulo;
                ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(factDetalleGrl.Periodo, _user.idCartera, _user.IdUsuario, 0, opcion);
                factDetalleGrl.Observaciones = "";
                return View(factDetalleGrl);
            }
            catch
            {
                return View();
            }
        }

        [HttpGet]
        public IActionResult ConsultaComprobanteIndex(Int64 IdInmueble, string Clasificacion, int Periodo, int Filtro)//Listo
        {
            ViewBag.Colliers = colliers;
            if (Filtro == 1)
            {
                return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, _user.idCartera, _user.IdUsuario, 2, opcion));
            }
            else
            {
                return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, _user.idCartera, _user.IdUsuario, 2, opcion));
            }
        }

        [HttpGet]
        public IActionResult ConsultaComprobante(Int64 IdInmueble, int Periodo)//Listo 
        {
            ViewBag.Colliers = colliers;
            return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, _user.idCartera, _user.IdUsuario, 2, opcion));
        }

        [HttpGet]
        public IActionResult ConsultaSelectInmueble(int Periodo, int Pagada)//Listo
        {
            return Json(bSelectListItem.fDGInmueblesByUsuario(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion)); ;
        }

        [HttpGet]
        public IActionResult ConsultaSelectClasificacion(int Periodo, int Pagada)//Listo
        {
            return Json(bSelectListItem.fDGClasificacionByUsuario(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion)); ;
        }

        [HttpGet]
        public IActionResult ConsultaSelectClasificacionTransferencia(int Periodo, int Pagada)//Listo
        {
            return Json(bSelectListItem.fDGClasificacionTransferenciaByUsuario(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion)); ;
        }

        [HttpPost]
        public IActionResult GuardaPago(Int64 IdFactura, double Importe, double IVA, double Aumento)
        {
            FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(IdFactura, 0, 0, opcion, _user.idCartera, _user.IdUsuario);
            DataCapturaComprobante.UpdateFactDetalleGrlTransferencia(factDetalleGrl.IdFactDetalle, opcion, 1);
            factDetalleGrl.AdicionalDylsa = factDetalleGrl.AdicionalGentera;
            factDetalleGrl.ClasificacionDylsa = factDetalleGrl.ClasificacionGentera;
            factDetalleGrl.ImporteDylsa = factDetalleGrl.ImporteGentera / (1 + (Aumento / 100));
            factDetalleGrl.IVAImporteDylsa = factDetalleGrl.IVAImporteGentera / (1 + (Aumento / 100));
            factDetalleGrl.AdicionalGentera = "";
            factDetalleGrl.ClasificacionGentera = "";
            factDetalleGrl.ImporteGentera = 0;
            factDetalleGrl.IVAImporteGentera = 0;
            DataCapturaComprobante.InsertFactDetalleGrl(factDetalleGrl, opcion + 1);
            return Json(true);
        }

        [HttpGet]
        public IActionResult ConsultaPagos(int Periodo, string Clasificacion)
        {
            ViewBag.Colliers = colliers;
            return PartialView("parcialListCheck", DataCapturaComprobante.GetFactDetalleByClasificacionTransferencia(Periodo, Clasificacion, _user.idCartera, _user.IdUsuario, 0, opcion));
        }

        [HttpGet]
        public IActionResult ConsultaPagosIndex(int Periodo, string Clasificacion)
        {
            ViewBag.Colliers = colliers;
            return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByClasificacionTransferencia(Periodo, Clasificacion, _user.idCartera, _user.IdUsuario, 1, opcion));
        }

        [HttpGet]
        public IActionResult GetLocalidades()
        {
            return Json(bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario));
        }

    }
}
