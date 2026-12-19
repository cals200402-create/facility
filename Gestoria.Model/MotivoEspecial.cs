using System.ComponentModel.DataAnnotations;

public class MotivoEspecial
{
	public int idmotivoespecial { get; set; }

	public bool status { get; set; }

	[Display(Name = "Descripcion")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	public string descripcion { get; set; }
}