using Microsoft.AspNetCore.Http;

namespace WebGestoriaCore.Service;

public class UsuarioService
{
	private readonly IHttpContextAccessor _httpContextAccessor;

	public UsuarioService(IHttpContextAccessor httpContextAccessor)
	{
		_httpContextAccessor = httpContextAccessor;
	}

	public int GetUserId()
	{
		return int.Parse(_httpContextAccessor.HttpContext?.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "0");
	}

	public string GetUserName()
	{
		return _httpContextAccessor.HttpContext?.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "";
	}

	public string GetFullName()
	{
		return _httpContextAccessor.HttpContext?.User.FindFirst("FullName")?.Value ?? "";
	}
}
