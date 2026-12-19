using System;

public class ReporteInmuebleVisita
{
	public int IdInmueble { get; set; }

	public int IdInmuebleVisita { get; set; }

	public int? IdVisitaServicio { get; set; }

	public string estatus_visita { get; set; }

	public string Ticket { get; set; }

	public string NombreTipoServicio { get; set; }

	public string StatusServicio { get; set; }

	public string FolioInm { get; set; }

	public DateTime FechaVisita { get; set; }

	public string Estado { get; set; }

	public string Municipio { get; set; }

	public string Calle { get; set; }

	public string NoExt { get; set; }

	public string Colonia { get; set; }

	public string CP { get; set; }

	public string Latitud { get; set; }

	public string Longitud { get; set; }

	public string LinkMaps { get; set; }

	public string EstatusPosesion { get; set; }

	public string MedidorAgua { get; set; }

	public string MedidorLuz { get; set; }

	public string Invadido { get; set; }

	public string Desocupado { get; set; }

	public string Tipificacion { get; set; }

	public string Anuncio { get; set; }

	public string AnuncioComentario { get; set; }

	public bool Especial { get; set; }

	public string ObservacionEspecial { get; set; }

	public string Conclusiones { get; set; }

	public DateTime FechaAlta { get; set; }

	public string ServiciosConcatenados { get; set; }
}
