using System.IO;
using Microsoft.Extensions.Configuration;

namespace WebGestoriaCore.Helpers;

public class Configuracion
{
	private static IConfigurationRoot CargarConfiguracion()
	{
		IConfigurationBuilder builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
		return builder.Build();
	}

	public static string ObtenerValor(string clave)
	{
		IConfigurationRoot config = CargarConfiguracion();
		return config[clave];
	}
}
