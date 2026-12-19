namespace WebGestoriaCore.Models;

public class TipoServicioModel
{
	public int id_tipo_servicio { get; set; }

	public int id_servicio { get; set; }

	public string? codigo_servicio { get; set; }

	public string? nombre_tipo_servicio { get; set; }

	public int unidad_medida_minorista { get; set; }

	public decimal precio_unitario_minorista { get; set; }

	public decimal precio_unitariol_minorista { get; set; }

	public decimal penalizacion_minorista { get; set; }

	public int unidad_medida_mayorista { get; set; }

	public decimal precio_unitario_mayorista { get; set; }

	public decimal precio_unitariol_mayorista { get; set; }

	public decimal penalizacion_mayorista { get; set; }

	public string? nota { get; set; }

	public int status_tiposervicio { get; set; }
}
