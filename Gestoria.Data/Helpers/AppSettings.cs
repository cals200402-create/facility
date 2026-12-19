using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace Gestoria.Data.Helpers;

public static class AppSettings
{
	private static IConfigurationRoot _configuration;

	private static readonly object _lock;

	static AppSettings()
	{
		_lock = new object();
		CargarConfiguracion();
	}

	private static void CargarConfiguracion()
	{
		try
		{
			_configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).AddJsonFile("appsettings." + (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development") + ".json", optional: true)
				.Build();
		}
		catch (Exception ex)
		{
			throw new Exception("Error al cargar appsettings.json: " + ex.Message);
		}
	}

	public static string ObtenerValor(string clave)
	{
		if (_configuration == null)
		{
			CargarConfiguracion();
		}
		try
		{
			string valor = _configuration[clave];
			if (string.IsNullOrEmpty(valor))
			{
				string[] partes = clave.Split(':');
				if (partes.Length > 1)
				{
					IConfigurationSection seccion = _configuration.GetSection(partes[0]);
					for (int i = 1; i < partes.Length; i++)
					{
						if (seccion != null)
						{
							if (i == partes.Length - 1)
							{
								valor = seccion[partes[i]];
							}
							else
							{
								seccion = seccion.GetSection(partes[i]);
							}
						}
					}
				}
			}
			return valor ?? string.Empty;
		}
		catch (Exception ex)
		{
			throw new Exception("Error al obtener valor para clave '" + clave + "': " + ex.Message);
		}
	}

	public static string GetConnectionString(string name)
	{
		return ObtenerValor("ConnectionStrings:" + name);
	}

	public static IConfigurationSection GetSection(string key)
	{
		if (_configuration == null)
		{
			CargarConfiguracion();
		}
		return _configuration.GetSection(key);
	}

	public static void Recargar()
	{
		CargarConfiguracion();
	}

	public static bool ExisteClave(string clave)
	{
		if (_configuration == null)
		{
			CargarConfiguracion();
		}
		return _configuration[clave] != null;
	}

	public static Dictionary<string, string> ObtenerSeccion(string seccion)
	{
		Dictionary<string, string> resultado = new Dictionary<string, string>();
		if (_configuration == null)
		{
			CargarConfiguracion();
		}
		foreach (IConfigurationSection child in _configuration.GetSection(seccion).GetChildren())
		{
			resultado[child.Key] = child.Value;
		}
		return resultado;
	}
}
