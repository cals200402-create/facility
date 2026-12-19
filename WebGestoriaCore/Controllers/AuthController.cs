using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Gestoria.Data.Data;
using Gestoria.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace WebGestoriaCore.Controllers;

public class AuthController : Controller
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString()
    {
        if (!_configuration.GetValue<bool>("AppSettings:UseAWS"))
        {
            return _configuration.GetConnectionString("Local");
        }
        return _configuration.GetConnectionString("AWS");
    }

    [Route("Login")]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        base.ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginUsr(LoginViewModel model, string? returnUrl = null)
    {
        string connectionString = GetConnectionString();

        // ⭐ SOLO BD. Ya no se consulta el JSON.
        Usuario usuarioFinal = DataUsuario.RecuperaUsuario(model.Username, model.Password, connectionString);

        if (usuarioFinal == null || usuarioFinal.IdUsuario == 0)
        {
            base.ViewBag.Error = "Credenciales incorrectas.";
            return View("Login");
        }

        TpCartera carteraPorDefecto = null;
        try
        {
            carteraPorDefecto = DataTpCartera.recuperaTpCartera(49);
            if (carteraPorDefecto == null || carteraPorDefecto.idCartera == 0)
            {
                List<TpCartera> carterasUsuario = DataTpCartera.GetByUser(usuarioFinal.IdUsuario);
                if (carterasUsuario != null && carterasUsuario.Count > 0)
                {
                    carteraPorDefecto = carterasUsuario.FirstOrDefault();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al obtener cartera: " + ex.Message);
        }

        List<Claim> claims = new List<Claim>
        {
            new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", usuarioFinal.IdUsuario.ToString()),
            new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", usuarioFinal.Username ?? ""),
            new Claim("FullName", (usuarioFinal.Nombre + " " + usuarioFinal.Apellido1).Trim()),
            new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", usuarioFinal.Rol ?? "Usuario")
        };

        if (carteraPorDefecto != null && carteraPorDefecto.idCartera > 0)
        {
            claims.Add(new Claim("idCartera", carteraPorDefecto.idCartera.ToString()));
            claims.Add(new Claim("nombreCartera", carteraPorDefecto.descripcionCartera ?? ""));
            claims.Add(new Claim("letraCartera", carteraPorDefecto.letra ?? ""));
        }
        else
        {
            claims.Add(new Claim("idCartera", "0"));
            claims.Add(new Claim("nombreCartera", "Sin Cartera"));
            claims.Add(new Claim("letraCartera", ""));
        }

        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Cookies");
        AuthenticationProperties authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8.0),
            AllowRefresh = true
        };

        await base.HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity), authProperties);

        if (!string.IsNullOrEmpty(returnUrl) && base.Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Cartera");
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await base.HttpContext.SignOutAsync("Cookies");
        base.HttpContext.Session.Clear();
        return RedirectToAction("Login", "Auth");
    }
}