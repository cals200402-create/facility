using Gestoria.Model;

public class TipoServicio : Servicio
{
	public int value => id_tipo_servicio;

	public string label => codigo_servicio + " | " + nombre_tipo_servicio;

	public int id_tipo_servicio { get; set; }

	public string? codigo_servicio { get; set; }

	public string? nombre_tipo_servicio { get; set; }

	public int unidad_medida_minorista { get; set; }

	public string? unidad_medida_minorista_text { get; set; }

	public decimal precio_unitario_minorista { get; set; }

	public decimal precio_unitariol_minorista { get; set; }

	public decimal penalizacion_minorista { get; set; }

	public int unidad_medida_mayorista { get; set; }

	public string? unidad_medida_mayorista_text { get; set; }

	public decimal precio_unitario_mayorista { get; set; }

	public decimal precio_unitariol_mayorista { get; set; }

	public decimal penalizacion_mayorista { get; set; }

	public string? nota { get; set; }
}
