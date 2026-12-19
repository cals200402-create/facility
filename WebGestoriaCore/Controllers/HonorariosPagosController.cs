using System;
using Gestoria.Data.Data;
using Gestoria.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebGestoriaCore.Business;

namespace WebGestoriaCore.Controllers;

[Authorize]
public class HonorariosPagosController : Controller
{
	private int opcion = 1;

	private bool colliers = true;

	private string titulo = "Pagos. Gestoría";

	private int IdUsuario;

	private int idCartera;

	public HonorariosPagosController(IHttpContextAccessor httpContextAccessor)
	{
		IdUsuario = int.Parse(httpContextAccessor.HttpContext?.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "0");
		idCartera = int.Parse(httpContextAccessor.HttpContext?.User.FindFirst("idCartera")?.Value ?? "0");
	}

	public IActionResult Index()
	{
		base.ViewBag.Tramites = bSelectListItem.CgTramites();
		base.ViewBag.Colliers = colliers;
		base.ViewBag.Title = titulo;
		base.ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 1, opcion);
		base.ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 1, opcion);
		return View();
	}

	public IActionResult Details(long id)
	{
		base.ViewBag.Colliers = colliers;
		FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrlFechaPago_(id, 0L, 0, opcion);
		return View(factDetalleGrl);
	}

	public IActionResult Create()
	{
		base.ViewBag.Tramites = bSelectListItem.CgTramites();
		base.ViewBag.Colliers = colliers;
		base.ViewBag.Filtro = 1;
		base.ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);
		base.ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);
		return View(new FactDetalleGrl
		{
			Fecha = DateTime.Now,
			Periodo = DateTime.Now.Year
		});
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Create(FactDetalleGrl factDetalleGrl)
	{
		try
		{
			base.ViewBag.Tramites = bSelectListItem.CgTramites();
			base.ViewBag.Colliers = colliers;
			base.ViewBag.Title = "Pagar. " + titulo;
			base.ViewBag.Inmuebles = bSelectListItem.fDGInmueblesByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);
			base.ViewBag.Clasificacion = bSelectListItem.fDGClasificacionByUsuario(DateTime.Now.Year, idCartera, IdUsuario, 0, opcion);
			base.ViewBag.Filtro = 2;
			factDetalleGrl.Observaciones = "";
			return RedirectToAction("Create");
		}
		catch
		{
			return View();
		}
	}

	public IActionResult Edit(long id)
	{
		base.ViewBag.Colliers = colliers;
		FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrlFechaPago_(id, 0L, 0, opcion);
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
				FactPagoGrl factPagoGrl = DataCapturaPagos.GetFactPagoGrl_(id, opcion);
				factPagoGrl.Fecha = factDetalleGrl.Fecha;
				DataCapturaPagos.UpdateFactPagoGrl(factPagoGrl, opcion);
				return RedirectToAction("Index");
			}
			base.ViewBag.Colliers = colliers;
			return View();
		}
		catch
		{
			return View();
		}
	}

	public IActionResult Delete(long id)
	{
		FactPagoGrl factPagoGrl = DataCapturaPagos.GetFactPagoGrl_(id, opcion);
		return View(factPagoGrl);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult Delete(long id, FactPagoGrl factPagoGrl)
	{
		try
		{
			if (TryValidateModel(factPagoGrl))
			{
				return View();
			}
			factPagoGrl.IdFactura = id;
			DataCapturaPagos.DeleteFactPagoGrl(factPagoGrl, opcion);
			return RedirectToAction("Index");
		}
		catch
		{
			return View();
		}
	}

	[HttpGet]
	public IActionResult ConsultaComprobanteIndex(long IdInmueble, string Clasificacion, int Periodo, int Filtro)
	{
		base.ViewBag.Colliers = colliers;
		if (Filtro == 1)
		{
			return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, idCartera, IdUsuario, 1, opcion));
		}
		return PartialView("parcialListIndex", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, idCartera, IdUsuario, 1, opcion));
	}

	[HttpGet]
	public IActionResult ConsultaComprobante(long IdInmueble, string Clasificacion, int Periodo, int Filtro)
	{
		base.ViewBag.Colliers = colliers;
		if (Filtro == 1)
		{
			return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByInmueble(Periodo, IdInmueble, idCartera, IdUsuario, 0, opcion));
		}
		return PartialView("parcialList", DataCapturaComprobante.GetFactDetalleByClasificacion(Periodo, Clasificacion, idCartera, IdUsuario, 0, opcion));
	}

	[HttpGet]
	public IActionResult ConsultaSelectInmueble(int Periodo, int Pagada)
	{
		return Json(bSelectListItem.fDGInmueblesByUsuario(Periodo, idCartera, IdUsuario, Pagada, opcion));
	}

	[HttpGet]
	public IActionResult ConsultaSelectClasificacion(int Periodo, int Pagada)
	{
		return Json(bSelectListItem.fDGClasificacionByUsuario(Periodo, idCartera, IdUsuario, Pagada, opcion));
	}

	[HttpPost]
	public IActionResult GuardaPago(long IdFactura, string Observaciones, double Importe, double IVA, DateTime Fecha)
	{
		FactDetalleGrl factDetalleGrl = DataCapturaComprobante.GetFactDetalleGrl_(IdFactura, 0L, 0, opcion, idCartera, IdUsuario);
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
		FactPagoGrl factPagoGrl = new FactPagoGrl
		{
			IdFactura = IdFactura,
			Observaciones = Observaciones,
			Importe = Importe,
			IVA = IVA,
			Fecha = Fecha,
			IdCartera = idCartera
		};
		DataCapturaPagos.InsertFactPagoGrl(factPagoGrl, opcion);
		return Json(true);
	}
}
