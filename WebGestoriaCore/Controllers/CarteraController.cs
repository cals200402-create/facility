using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Gestoria.Data.Data;
using Gestoria.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebGestoriaCore.Helpers;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace WebGestoriaCore.Controllers;

[Authorize]
public class CarteraController : Controller
{
    private readonly IConfiguration _configuration;

    public CarteraController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // ==========================================
    // 1. GET: Muestra la pantalla de selección
    // ==========================================
    [HttpGet]
    public ActionResult Index()
    {
        int idUsuario = int.Parse(base.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "0");

        List<TpCartera> tpCarterasList = DataTpCartera.GetByUser(idUsuario);

        List<SelectListItem> SelectListItemCarteras = new List<SelectListItem>();
        try
        {
            var cartera49 = tpCarterasList?.FirstOrDefault(c => c.idCartera == 49) ?? new TpCartera { idCartera = 49, descripcionCartera = "BBVA ADJUDICADOS", status = 1 };
            var cartera50 = tpCarterasList?.FirstOrDefault(c => c.idCartera == 50) ?? new TpCartera { idCartera = 50, descripcionCartera = "BBVA ADJUDICADOS 2026", status = 1 };

            SelectListItemCarteras.Add(new SelectListItem { Value = "", Text = "..." });
            SelectListItemCarteras.Add(new SelectListItem { Value = cartera49.idCartera.ToString(), Text = cartera49.descripcionCartera });
            SelectListItemCarteras.Add(new SelectListItem { Value = cartera50.idCartera.ToString(), Text = cartera50.descripcionCartera });
        }
        catch (Exception)
        {
            SelectListItemCarteras.Add(new SelectListItem { Value = "49", Text = "BBVA ADJUDICADOS" });
            SelectListItemCarteras.Add(new SelectListItem { Value = "50", Text = "BBVA ADJUDICADOS 2026" });
        }

        base.ViewBag.Carteras = SelectListItemCarteras;

        TpCartera tpCartera = new TpCartera();
        string idCarteraClaim = base.User.FindFirst("idCartera")?.Value;

        if (!string.IsNullOrEmpty(idCarteraClaim) && idCarteraClaim != "0")
        {
            try { tpCartera = DataTpCartera.recuperaTpCartera(int.Parse(idCarteraClaim)); }
            catch { tpCartera = DataTpCartera.recuperaTpCartera(49); }
        }
        else
        {
            tpCartera = DataTpCartera.recuperaTpCartera(49);
        }

        if (tpCartera == null || tpCartera.idCartera == 0)
        {
            tpCartera = new TpCartera { idCartera = 49, descripcionCartera = "GestoriApp", status = 1 };
        }

        base.ViewBag.CarteraSeleccionada = tpCartera;
        return View(tpCartera);
    }

    // ==========================================
    // 2. POST: Guarda la cartera seleccionada
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(int idCartera)
    {
        try
        {
            if (idCartera > 0)
            {
                TpCartera tpCartera = DataTpCartera.recuperaTpCartera(idCartera);
                if (tpCartera != null && tpCartera.idCartera > 0)
                {
                    ClaimsPrincipal user = base.HttpContext.User;
                    if (user.Identity != null && user.Identity.IsAuthenticated)
                    {
                        // 1. Cerrar sesión previa (Limpiar Claims viejos)
                        await base.HttpContext.SignOutAsync("Cookies");

                        // 2. Armar nuevos Claims
                        List<Claim> claims = new List<Claim>
                        {
                            new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? ""),
                            new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? ""),
                            new Claim("FullName", user.FindFirst("FullName")?.Value ?? ""),
                            new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", user.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? ""),
                            new Claim("idCartera", tpCartera.idCartera.ToString()),
                            
                            // Forzamos el nombre si es 50 para evitar problemas de texto en BD
                            new Claim("nombreCartera", tpCartera.idCartera == 50 ? "BBVA ADJUDICADOS 2026" : tpCartera.descripcionCartera),
                            new Claim("letraCartera", tpCartera.letra ?? "")
                        };

                        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Cookies");
                        AuthenticationProperties authProperties = new AuthenticationProperties
                        {
                            IsPersistent = true,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8.0),
                            AllowRefresh = true
                        };

                        // 3. Iniciar sesión con los nuevos Claims
                        await base.HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity), authProperties);

                        base.TempData["Success"] = "Cartera cambiada a: " + tpCartera.descripcionCartera;
                    }
                }
            }

            // Redirigir a Home evitando caché
            return RedirectToAction("Index", "Home", new { t = DateTime.Now.Ticks });
        }
        catch (Exception ex)
        {
            base.TempData["Error"] = "Error al cambiar cartera: " + ex.Message;
            return RedirectToAction("Index");
        }
    }
}