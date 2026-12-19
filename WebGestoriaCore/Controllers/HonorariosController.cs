using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gestoria.Data.Data;
using Gestoria.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebGestoriaCore.Business;
using WebGestoriaCore.Helpers;

namespace WebGestoriaCore.Controllers;

[Authorize]
public class HonorariosController : Controller
{
	private readonly Usuario _user;

	private int opcion = 1;

	private string titulo = "";

	public HonorariosController(IHttpContextAccessor httpContextAccessor)
	{
		_user = httpContextAccessor.HttpContext?.User.getUsrSession() ?? new Usuario();
	}

	public IActionResult Index()
	{
		base.ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
		base.ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
		base.ViewBag.Colliers = true;
		return View();
	}

	public IActionResult Details(int id)
	{
		base.ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
		base.ViewBag.Tramites = bSelectListItem.CgTramites();
		base.ViewBag.Colliers = true;
		FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(id, 0L, 0, opcion, _user.idCartera, _user.IdUsuario);
		return View(factDetalleGrl);
	}

	public IActionResult Create()
	{
		base.ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
		base.ViewBag.Tramites = bSelectListItem.CgTramites();
		base.ViewBag.Colliers = true;
		base.ViewBag.Title = "Crear. " + titulo;
		base.ViewBag.Periodo = DateTime.Now.Year;
		return View(new FactDetalleGrl
		{
			editando = 1
		});
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Create(FactDetalleGrl factDetalleGrl)
	{
		try
		{
			base.ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
			base.ViewBag.Tramites = bSelectListItem.CgTramites();
			base.ViewBag.Colliers = true;
			base.ViewBag.Title = "Crear. " + titulo;
			base.ViewBag.Periodo = factDetalleGrl.Periodo;
			factDetalleGrl.IdCartera = _user.idCartera;
			DataCapturaComprobante.InsertFactDetalleGrl(factDetalleGrl, opcion);
			return View(factDetalleGrl);
		}
		catch
		{
			return View();
		}
	}

	public IActionResult Edit(int id)
	{
		base.ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
		base.ViewBag.Tramites = bSelectListItem.CgTramites();
		base.ViewBag.Colliers = true;
		base.ViewBag.Title = "Editar. " + titulo;
		FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(id, 0L, 0, opcion, _user.idCartera, _user.IdUsuario);
		factDetalleGrl.editando = 2;
		if (factDetalleGrl.PagadaDylsa > 0 || factDetalleGrl.PagadaGentera > 0 || factDetalleGrl.IdCartera != _user.idCartera)
		{
			return RedirectToAction("Index");
		}
		return View(factDetalleGrl);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Edit(long id, FactDetalleGrl factDetalleGrl)
	{
		try
		{
			if (!TryValidateModel(factDetalleGrl))
			{
				factDetalleGrl.IdFactDetalle = id;
				factDetalleGrl.IdCartera = _user.idCartera;
				DataCapturaComprobante.UpdateFactDetalleGrl(factDetalleGrl, opcion);
				return RedirectToAction("Index");
			}
			base.ViewBag.Inmuebles = bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario);
			base.ViewBag.Tramites = bSelectListItem.CgTramites();
			base.ViewBag.Colliers = true;
			base.ViewBag.Title = "Editar. " + titulo;
			return View(factDetalleGrl);
		}
		catch
		{
			return View();
		}
	}

	public IActionResult Delete(int id)
	{
		base.ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
		base.ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
		base.ViewBag.Colliers = true;
		base.ViewBag.Title = "Eliminar. " + titulo;
		FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(id, 0L, 0, opcion, _user.idCartera, _user.IdUsuario);
		if (factDetalleGrl.PagadaDylsa > 0 || factDetalleGrl.PagadaGentera > 0 || factDetalleGrl.IdCartera != _user.idCartera)
		{
			return RedirectToAction("Index");
		}
		return View(factDetalleGrl);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Delete(int id, FactDetalleGrl factDetalleGrl)
	{
		try
		{
			if (!TryValidateModel(factDetalleGrl))
			{
				factDetalleGrl.IdFactDetalle = id;
				DataCapturaComprobante.DeleteFactDetalleGrl(factDetalleGrl, opcion);
				return RedirectToAction("Index");
			}
			base.ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
			base.ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
			base.ViewBag.Colliers = true;
			base.ViewBag.Title = "Eliminar. " + titulo;
			return View(factDetalleGrl);
		}
		catch
		{
			return View();
		}
	}

	public IActionResult Registra()
	{
		base.ViewBag.Tramites = bSelectListItem.CgTramites();
		base.ViewBag.Colliers = true;
		base.ViewBag.Title = "Pagar. " + titulo;
		base.ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, _user.idCartera, _user.IdUsuario, 2, opcion);
		return View();
	}

	[HttpGet]
	public IActionResult ConsultaComprobanteIndex(long IdInmueble, string Clasificacion, int Periodo, int Filtro)
	{
		base.ViewBag.Colliers = true;
		if (Filtro == 1)
		{
			return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, _user.idCartera, _user.IdUsuario, 2, opcion));
		}
		return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, _user.idCartera, _user.IdUsuario, 2, opcion));
	}

	[HttpGet]
	public IActionResult ConsultaComprobante(long IdInmueble, int Periodo)
	{
		base.ViewBag.Colliers = true;
		return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, _user.idCartera, _user.IdUsuario, 2, opcion));
	}

	[HttpGet]
	public async Task<IActionResult> ConsultaSelectInmueble(int Periodo, int Pagada)
	{
		return Json(await bSelectListItem.fDGInmueblesByUsuarioAsync(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion));
	}

	[HttpGet]
	public IActionResult ConsultaSelectClasificacion(int Periodo, int Pagada)
	{
		return Json(bSelectListItem.fDGClasificacionByUsuario(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion));
	}

	[HttpGet]
	public IActionResult ConsultaSelectClasificacionTransferencia(int Periodo, int Pagada)
	{
		return Json(bSelectListItem.fDGClasificacionTransferenciaByUsuario(Periodo, _user.idCartera, _user.IdUsuario, Pagada, opcion));
	}

	[HttpPost]
	public IActionResult GuardaPago(long IdFactura, double Importe, double IVA, double Aumento)
	{
		base.ViewBag.Colliers = true;
		FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(IdFactura, 0L, 0, opcion, _user.idCartera, _user.IdUsuario);
		DataCapturaComprobante.UpdateFactDetalleGrlTransferencia(factDetalleGrl.IdFactDetalle, opcion, 1);
		factDetalleGrl.AdicionalDylsa = factDetalleGrl.AdicionalGentera;
		factDetalleGrl.ClasificacionDylsa = factDetalleGrl.ClasificacionGentera;
		factDetalleGrl.ImporteDylsa = Math.Round(factDetalleGrl.ImporteGentera / (1.0 + Aumento / 100.0), 2);
		factDetalleGrl.IVAImporteDylsa = Math.Round(factDetalleGrl.IVAImporteGentera / (1.0 + Aumento / 100.0), 2);
		factDetalleGrl.AdicionalGentera = "";
		factDetalleGrl.ClasificacionGentera = factDetalleGrl.NoFacturaComprobante;
		factDetalleGrl.ImporteGentera = 0.0;
		factDetalleGrl.IVAImporteGentera = 0.0;
		DataCapturaComprobante.InsertFactDetalleGrl(factDetalleGrl, opcion + 1);
		return Json(true);
	}

	[HttpGet]
	public IActionResult ConsultaPagos(int Periodo, string Clasificacion)
	{
		int IdUsuario = 0;
		int idCartera = 0;
		base.ViewBag.Colliers = true;
		return PartialView("parcialListCheck", DataCapturaComprobante.GetFactDetalleByClasificacionTransferencia(Periodo, Clasificacion, idCartera, IdUsuario, 0, opcion));
	}

	[HttpGet]
	public IActionResult ConsultaPagosIndex(int Periodo, string Clasificacion)
	{
		int IdUsuario = 0;
		int idCartera = 0;
		base.ViewBag.Colliers = true;
		return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByClasificacionTransferencia(Periodo, Clasificacion, idCartera, IdUsuario, 1, opcion));
	}

	[AcceptVerbs(new string[] { "GET", "POST" })]
	public IActionResult ValidaNoFacturaComprobante(string NoFacturaComprobante, long IdInmueble, int Periodo, int editando)
	{
		int IdUsuario = 0;
		int idCartera = 0;
		List<FactDetalleGrl> factDetalleGrls = DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, idCartera, IdUsuario, 2, opcion).FindAll((FactDetalleGrl x) => x.NoFacturaComprobante.Equals(NoFacturaComprobante));
		if (factDetalleGrls == null || factDetalleGrls.Count == 0)
		{
			return Json(true);
		}
		if (factDetalleGrls != null && ((factDetalleGrls.Count == 0 && editando == 1) || (factDetalleGrls.Count == 1 && editando == 2)))
		{
			return Json(true);
		}
		return Json("El número de factura ya está asignada.");
	}

	[HttpGet]
	public ActionResult GetLocalidades()
	{
		return Json(bSelectListItem.InmueblesByUsuario(_user.idCartera, _user.IdUsuario));
	}
}
