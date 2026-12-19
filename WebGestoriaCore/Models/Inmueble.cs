using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebGestoriaCore.Models;

[Table("cginmuebles")]
public class Inmueble
{
	[Key]
	public int id_inmueble { get; set; }

	[StringLength(15)]
	public string folioinmueble { get; set; }

	[StringLength(15)]
	public string foliogenerico { get; set; }

	public int? idInventario { get; set; }

	[StringLength(255)]
	public string calle { get; set; }

	[StringLength(70)]
	public string noext { get; set; }

	[StringLength(500)]
	public string noint { get; set; }

	[StringLength(100)]
	public string colonia { get; set; }

	[StringLength(255)]
	public string municipio { get; set; }

	public string estado { get; set; }

	public int? cp { get; set; }

	[StringLength(45)]
	public string manzana { get; set; }

	[StringLength(25)]
	public string lote { get; set; }

	[StringLength(500)]
	public string entre_calle1 { get; set; }

	[StringLength(245)]
	public string entre_calle2 { get; set; }

	[Column(TypeName = "decimal(9,6)")]
	public decimal? latitud { get; set; }

	[Column(TypeName = "decimal(9,6)")]
	public decimal? longitud { get; set; }

	[StringLength(500)]
	public string link_maps { get; set; }

	[StringLength(50)]
	public string estatusposesion { get; set; }

	[StringLength(250)]
	public string comentario { get; set; }

	[Column(TypeName = "decimal(10,2)")]
	public decimal? m2_terreno { get; set; }

	[Column(TypeName = "decimal(10,2)")]
	public decimal? m2_construccion { get; set; }

	[Column(TypeName = "decimal(10,2)")]
	public decimal? m2_estacionamiento { get; set; }

	public int? cajones_estacionamiento { get; set; }

	public int ue { get; set; }

	public int id_b_cg_regimen { get; set; }

	public int id_b_cg_inmuebles_estatus { get; set; }

	public int id_b_cg_clasificacion { get; set; }

	public int id_b_cg_region { get; set; }

	public int IDCARTERA { get; set; }

	public int status { get; set; } = 1;

	public DateTime fechaAlta { get; set; } = DateTime.Now;
}
