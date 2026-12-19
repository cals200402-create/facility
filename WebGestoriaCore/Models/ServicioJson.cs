using System.Text.Json.Serialization;

namespace WebGestoriaCore.Models;

public class ServicioJson
{
	[JsonPropertyName("Id")]
	public int Id { get; set; }

	[JsonPropertyName("Nombre")]
	public string Nombre { get; set; }
}
