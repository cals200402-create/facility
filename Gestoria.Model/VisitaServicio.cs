using System.ComponentModel.DataAnnotations;

public class VisitaServicio
{
	public int idvisitaservicio { get; set; }

	public int id_inmueblevisita { get; set; }

	[Required(ErrorMessage = "Selecciona un tipo de servicio.")]
	public int id_tipo_servicio { get; set; }

	public bool precio_mayorista { get; set; }

	public int unidad_medida { get; set; }

	public string? textunidad_medida { get; set; }

	[Range(1, 9999, ErrorMessage = "La cantidad debe ser mayor a 0.")]
	public int cantidad { get; set; }

	public decimal precio_unitario { get; set; }

	public decimal precio_unitariol { get; set; }

	public bool penalizacion { get; set; }

	public decimal precio_penalizacion { get; set; }
}
