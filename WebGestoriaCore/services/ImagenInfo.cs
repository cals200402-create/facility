using System;

namespace WebGestoriaCore.Services;

public class ImagenInfo
{
	public string Nombre { get; set; }

	public string Url { get; set; }

	public string Key { get; set; }

	public long Tamanio { get; set; }

	public DateTime UltimaModificacion { get; set; }

	public DateTime? FechaImagen { get; set; }

	public string TipoImagen { get; set; }

	public string FechaFormateada => FechaImagen?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Fecha desconocida";
}
