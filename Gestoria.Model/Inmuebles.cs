using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

public class Inmuebles
{
	public int id_inmueble { get; set; }

	public int IdPropietario { get; set; }

	public string? Propietario { get; set; }

	[Display(Name = "Coordinador")]
	[MaxLength(8)]
	public string? IdEjecutivo { get; set; }

	public int ClaSerie { get; set; }

	[Display(Name = "Clave del Inmueble")]
	public int Administrativo { get; set; }

	[Required(ErrorMessage = "Campo Requerido.")]
	[Display(Name = "Folio Inmueble")]
	public string folioinmueble { get; set; }

	[Display(Name = "Folio Genérico")]
	public string? foliogenerico { get; set; }

	[Display(Name = "Tipo de Inmueble")]
	public int IdTipoInmueble { get; set; }

	public DateTime FechaIngreso { get; set; }

	[Display(Name = "Calle")]
	[MaxLength(100)]
	public string? calle { get; set; }

	[Display(Name = "Número exterior")]
	[MaxLength(100)]
	public string? noext { get; set; }

	[Display(Name = "Número interior")]
	[MaxLength(60)]
	public string? noint { get; set; }

	[Display(Name = "Manzana")]
	[MaxLength(60)]
	public string? manzana { get; set; }

	[Display(Name = "Lote")]
	[MaxLength(60)]
	public string? lote { get; set; }

	[Display(Name = "Entre Calle")]
	[MaxLength(500)]
	public string? referencia_calle { get; set; }

	[Display(Name = "Y Calle")]
	[MaxLength(245)]
	public string? referencia_calle2 { get; set; }

	[MaxLength(100)]
	[Display(Name = "Colonia")]
	public string? colonia { get; set; }

	[Display(Name = "Código Postal")]
	[MaxLength(5)]
	public string? cp { get; set; }

	[Display(Name = "Alcaldía/Municipio")]
	[MaxLength(50)]
	public string? municipio { get; set; }

	[Display(Name = "Ciudad")]
	[MaxLength(200)]
	public string? ciudad { get; set; }

	[Required(ErrorMessage = "Campo Requerido.")]
	[Display(Name = "Estado")]
	[MaxLength(200)]
	public string? estado { get; set; }

	[Display(Name = "País")]
	[MaxLength(50)]
	public string? pais { get; set; }

	[Display(Name = "Entre calle")]
	[MaxLength(100)]
	public string? EntreCalle { get; set; }

	[Display(Name = "Y calle")]
	[MaxLength(100)]
	public string? YCalle { get; set; }

	[Display(Name = "Calle/ Av, CP, Alcaldía/Municipio, Estado")]
	public string? DomicilioComp => string.Join(" ", new string[5] { calle, noext, noint, cp, municipio }.Where((string x) => !string.IsNullOrWhiteSpace(x)));

	public string? link_maps { get; set; }

	[Display(Name = "Latitud")]
	public string? latitud { get; set; }

	[Display(Name = "Longitud")]
	public string? longitud { get; set; }

	[Display(Name = "Posesión")]
	public int id_b_cg_inmuebles_estatus { get; set; }

	[Display(Name = "Clasificación")]
	public int id_b_cg_clasificacion { get; set; }

	[Display(Name = "Región")]
	public int id_b_cg_region { get; set; }

	[Display(Name = "M2 Terreno")]
	public decimal m2_terreno { get; set; }

	[Display(Name = "M2 Construcción")]
	public decimal m2_construccion { get; set; }

	[Display(Name = "M2 Estacionamiento")]
	public decimal m2_estacionamiento { get; set; }

	[Display(Name = "Cajones Estacionamiento")]
	public int cajones_estacionamiento { get; set; }

	public int Habitacionales { get; set; }

	public int Comerciales { get; set; }

	public int Estacionamientos { get; set; }

	public int Niveles { get; set; }

	public double Honorarios { get; set; }

	public int Antiguedad { get; set; }

	[MaxLength(100)]
	public string? RPP { get; set; }

	[MaxLength(40)]
	public string? TipoReparacion { get; set; }

	[Display(Name = "M2 de Suelo")]
	public double SupTM2 { get; set; }

	[Display(Name = "M2 de Construcción")]
	public double SupCM2 { get; set; }

	[MaxLength(50)]
	public string? Zona { get; set; }

	[Display(Name = "Folio Renta")]
	public int FolioRenta { get; set; }

	[Display(Name = "Folio Moratorio")]
	public int FolioMoratorio { get; set; }

	[Display(Name = "Admón. Tributaria")]
	[MaxLength(60)]
	public string? AdmonTrib { get; set; }

	public string? Observaciones { get; set; }

	[Display(AutoGenerateField = false)]
	public int Status { get; set; }

	[Display(Name = "Referencia para llegar")]
	[MaxLength(50)]
	public string? PuntoCardinal { get; set; }

	public string? Moneda { get; set; }

	[Display(AutoGenerateField = false)]
	public string? Usuario { get; set; }

	[Display(AutoGenerateField = false)]
	public string? Maquina { get; set; }

	[Display(AutoGenerateField = false)]
	public string? IdTipoPropiedad { get; set; }

	[Display(AutoGenerateField = false)]
	public string? DireccionIp { get; set; }

	[Display(Name = "Área común")]
	public string? AreaComun { get; set; }

	[Display(Name = "Valor Avaluo o Valor Catastral del Inmueble")]
	public double ValorAvaluo { get; set; }

	[Display(Name = "Sección")]
	[MaxLength(10)]
	public string? Seccion { get; set; }

	[MaxLength(50)]
	public string? Tomo { get; set; }

	[MaxLength(50)]
	public string? Volumen { get; set; }

	[MaxLength(50)]
	public string? Foja { get; set; }

	[Display(Name = "Serie")]
	[MaxLength(50)]
	public string? NumSerie { get; set; }

	[Display(Name = "Número")]
	[MaxLength(50)]
	public string? Numero { get; set; }

	[MaxLength(50)]
	public string? Libro { get; set; }

	[MaxLength(50)]
	public string? Partida { get; set; }

	[Display(Name = "Folio Electrónico")]
	[MaxLength(50)]
	public string? FolioElectronico { get; set; }

	[Display(Name = "Nombre del Inmueble")]
	[MaxLength(150)]
	public string? NombreInmueble { get; set; }

	[Display(Name = "Razón Social Mantenimiento")]
	public int IdPropMant { get; set; }

	[Display(Name = "Estado donde se hizo el registro catastral")]
	[MaxLength(100)]
	public string? edoRegCatastral { get; set; }

	[Display(Name = "Separación de estado de cuenta de rentas y mantenimiento")]
	public int IdPropietarioMantenimiento { get; set; }

	[Display(Name = "Fecha de Construcción")]
	public DateTime fconstruccion { get; set; }

	[Display(Name = "Fecha de Adquisición")]
	public DateTime fadquisicion { get; set; }

	[Display(Name = "Precio de Compra sin IVA")]
	public double Pcompra { get; set; }

	[Display(Name = "Precio Carta de Instrucción")]
	public double PCartaI { get; set; }

	[Display(Name = "Vigencia presupuesto inicial")]
	[MaxLength(10)]
	public string? VigenciaInicial { get; set; }

	[Display(Name = "Vigencia presupuesto final")]
	[MaxLength(10)]
	public string? VigenciaFinal { get; set; }

	[Display(Name = "Cartera Cliente")]
	public int IdCartera { get; set; }

	[Display(Name = "Cartera Cliente")]
	public string? Cartera { get; set; }

	[Display(Name = "Tipo de Inmueble Gentera")]
	public int IdTipoInmuebleGentera { get; set; }

	[Display(Name = "Centro de Costos")]
	[MaxLength(10)]
	public string? CentroCostoGentera { get; set; }

	[Display(Name = "Valor de Mercado")]
	public string? ValorMercado { get; set; }

	[Display(Name = "Instalaciones Especiales")]
	public string? InstEsp { get; set; }

	public string? TipoInmuebleAux { get; set; }

	public string? CoordinadorAux { get; set; }

	public int IdLocalidadReadOnly { get; set; }

	[Display(Name = "Posesión")]
	public string? estatusposesion { get; set; }

	[Display(Name = "Inventario")]
	public int idInventario { get; set; }

	[Display(Name = "Inventario")]
	public string? Inventario { get; set; }

	[Display(Name = "Comentario")]
	public string? comentario { get; set; }
}
