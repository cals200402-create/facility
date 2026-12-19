using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Gestoria.Model;

public class InmuebleVisitas : IValidatableObject
{
	public int id_inmueblevisita { get; set; }

	public int id_inmueble { get; set; }

	[Display(Name = "Estatus de la visita")]
	[Required(ErrorMessage = "Seleccione una opción")]
	public int estatus_visita { get; set; }

	public string? estatus_visita_txt { get; set; }

	[Display(Name = "Fecha de la visita")]
	[Required(ErrorMessage = "Ingrese una fecha válida")]
	[DisplayFormat(DataFormatString = "{0:d}")]
	public DateTime fecha_visita { get; set; }

	[Display(Name = "Hora")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Validaciones("08:00", "21:00")]
	public TimeSpan Hora { get; set; }

	[Display(Name = "Numero de ticket")]
	[Required(ErrorMessage = "Campo Requerido.")]
	public string? numero_ticket { get; set; }

	[Display(Name = "Servicio")]
	[Required(ErrorMessage = "Campo Requerido.")]
	public int id_servicio { get; set; }

	[Display(Name = "Tipo de Servicio")]
	[Required(ErrorMessage = "Campo Requerido.")]
	public int id_tipo_servicio { get; set; }

	public string? nombre_servicio { get; set; }

	public string? nombre_tipo_servicio { get; set; }

	[Display(Name = "Precio Mayorista")]
	public bool precio_mayorista { get; set; }

	[Display(Name = "Cantidad")]
	public int cantidad { get; set; }

	[Display(Name = "Unidad")]
	public int unidad_medida { get; set; }

	public string? textunidad_medida { get; set; }

	[Display(Name = "P. U.")]
	public decimal precio_unitario { get; set; }

	[Display(Name = "P. U. Lomelín")]
	public decimal precio_unitariol { get; set; }

	[Display(Name = "Penalización")]
	public decimal penalizacion { get; set; }

	[Display(Name = "Estatus del Servicio")]
	public int id_estatus_servicio { get; set; }

	[Display(Name = "Estatus del Servicio")]
	public string? estatus_servicio { get; set; }

	[Display(Name = "Presupuesto especial")]
	public bool presupuesto_especial { get; set; }

	[Display(Name = "Lona")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int lona { get; set; }

	public string? anuncio { get; set; }

	[Display(Name = "Comentario")]
	public string? comentario { get; set; }

	[Display(Name = "Mampara de seguridad")]
	[Required(ErrorMessage = "Campo Requerido.")]
	public bool mapa_seguridad { get; set; }

	[Display(Name = "Inclusión")]
	[Required(ErrorMessage = "Campo Requerido.")]
	public bool inclusion { get; set; }

	[Display(Name = "Total de anuncios")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int no_anuncios { get; set; }

	[Display(Name = "Marquesina")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int marquesina { get; set; }

	[Display(Name = "Letras rotuladas / adosadas")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int letras_rotuladas { get; set; }

	[Display(Name = "Bandera")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int bandera { get; set; }

	[Display(Name = "Paleta")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int paleta { get; set; }

	[Display(Name = "Unipolar")]
	[Required(ErrorMessage = "Campo Requerido.")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int unipolar { get; set; }

	[Display(Name = "Tótem")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int totem { get; set; }

	[Display(Name = "Renta de contrato")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
	public decimal contrato_renta { get; set; }

	[Display(Name = "Precio por M.2")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
	public decimal m2_sucursal_precio { get; set; }

	[Display(Name = "M.2 totales")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DisplayFormat(DataFormatString = "{0:N}", ApplyFormatInEditMode = true)]
	public decimal m2_totales { get; set; }

	[Display(Name = "No. de comparables")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int no_comparables { get; set; }

	[Display(Name = "Valores de mercado")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
	public decimal valor_mercado { get; set; }

	[Display(Name = "Precio por M.2 capitalización rango inferior")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
	public decimal m2_rango_inf { get; set; }

	[Display(Name = "Precio por M.2 capitalización rango superior")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
	public decimal m2_rango_sup { get; set; }

	[Display(Name = "Valores del mercado")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int id_b_cg_valor_mercado { get; set; }

	[Display(Name = "Estado de conservación del inmueble")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int id_b_cg_conservacion { get; set; }

	[Display(Name = "Requiere Mantenimiento")]
	public bool requiereMantenimiento { get; set; }

	[Display(Name = "Observaciones Mantenimiento")]
	public string? mantenimiento { get; set; }

	[Display(Name = "Aire acondicionado")]
	public bool aire_acondicionado { get; set; }

	[Display(Name = "Aire acondicionado")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[MaxLength(25, ErrorMessage = "Agregue un valor valido")]
	public string? aire_acondicionado2 { get; set; }

	[Display(Name = "Planta de emergencia")]
	public string? planta_emergencia { get; set; }

	[Display(Name = "Impermeabilización")]
	public string? impermeabilizacion { get; set; }

	[Display(Name = "Medidor de energía eléctrica")]
	public string? medidor { get; set; }

	[Display(Name = "Dirección medidor de energía eléctrica ")]
	public string? medidor_direccion { get; set; }

	[Display(Name = "Toma de agua")]
	public string? agua_toma { get; set; }

	[Display(Name = "Dirección toma de agua ")]
	[MaxLength(150, ErrorMessage = "Agregue un valor valido")]
	public string? agua_toma_direccion { get; set; }

	[Display(Name = "Practicajas totales")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int practicajas { get; set; }

	[Display(Name = "En servicio")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int practicajas_servicio { get; set; }

	[Display(Name = "Ventanillas totales")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int ventanillas { get; set; }

	[Display(Name = "En servicio")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int ventanillas_servicio { get; set; }

	[Display(Name = "Cajeros automáticos totales")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int cajeros_automaticos { get; set; }

	[Display(Name = "En servicio")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int cajeros_automaticos_servicio { get; set; }

	[Display(Name = "Cajones de estacionamiento")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int cajones_estacionamiento { get; set; }

	[Display(Name = "Cajones de estacionamiento en servicio")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int cajones_estacionamiento_servicio { get; set; }

	[Display(Name = "Cajones ejecutivos")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int cajones_estacionamiento_ejecutivo { get; set; }

	[Display(Name = "Ocupados por ejecutivos")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[Range(0, int.MaxValue, ErrorMessage = "Agregue un valor valido")]
	public int cajones_estacionamiento_ejecutivo_servicio { get; set; }

	[Display(Name = "Operado por")]
	[MaxLength(255, ErrorMessage = "Agregue un valor valido")]
	public string? operador_estacionamiento { get; set; }

	[Display(Name = "Libre")]
	public bool libre { get; set; }

	[Display(Name = "Cortesías")]
	public bool cortesias { get; set; }

	[Display(Name = "Concesionaria")]
	public bool concesionaria { get; set; }

	[Display(Name = "Valet parking")]
	public bool valet_parking { get; set; }

	[Display(Name = "Personal exterior")]
	public bool personal_exterior { get; set; }

	[Display(Name = "Demanda de estacionamiento")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[MaxLength(25, ErrorMessage = "Agregue un valor valido")]
	public string? demanda_estacionamiento { get; set; }

	[Display(Name = "Fachada inmueble llegada")]
	public string? fachada_inmueble { get; set; }

	[Display(Name = "Fachada inmueble salida")]
	public string? fachada_inmueble_salida { get; set; }

	[Display(Name = "Fachada del fraccionamiento")]
	public string? fachada_fraccionamiento { get; set; }

	[Display(Name = "Alrededor 1")]
	public string? alrededor_1 { get; set; }

	[Display(Name = "Alrededor 2")]
	public string? alrededor_2 { get; set; }

	[Display(Name = "Alrededor 3")]
	public string? alrededor_3 { get; set; }

	[Display(Name = "Sala Comedor")]
	public string? sala_comedor { get; set; }

	[Display(Name = "Cocina")]
	public string? cocina { get; set; }

	[Display(Name = "Baño 1")]
	public string? bano_1 { get; set; }

	[Display(Name = "Baño 2")]
	public string? bano_2 { get; set; }

	[Display(Name = "Baño 3")]
	public string? bano_3 { get; set; }

	[Display(Name = "Medio baño 1")]
	public string? medio_bano_1 { get; set; }

	[Display(Name = "Medio baño 2")]
	public string? medio_bano_2 { get; set; }

	[Display(Name = "Recámara 1")]
	public string? recamara_1 { get; set; }

	[Display(Name = "Recámara 2")]
	public string? recamara_2 { get; set; }

	[Display(Name = "Recámara 3")]
	public string? recamara_3 { get; set; }

	[Display(Name = "Recámara 4")]
	public string? recamara_4 { get; set; }

	[Display(Name = "Escaleras")]
	public string? escaleras { get; set; }

	[Display(Name = "Patio delantero")]
	public string? patio_delantero { get; set; }

	[Display(Name = "Patio trasero")]
	public string? patio_trasero { get; set; }

	[Display(Name = "Estacionamiento")]
	public string? estacionamiento { get; set; }

	[Display(Name = "Área de lavado")]
	public string? area_lavado { get; set; }

	[Display(Name = "Terraza")]
	public string? terraza { get; set; }

	[Display(Name = "Medidor de agua")]
	public string? medidor_agua { get; set; }

	[Display(Name = "Medidor de energía eléctrica")]
	public string? medidor_energia_electrica { get; set; }

	[Display(Name = "Medidor de gas")]
	public string? medidor_gas { get; set; }

	[Display(Name = "Boiler")]
	public string? boiler { get; set; }

	[Display(Name = "Amenidades")]
	public string? amenidades { get; set; }

	[Display(Name = "Observaciones")]
	public bool requiereObservacion { get; set; }

	[Display(Name = "Observaciones")]
	[MaxLength(800, ErrorMessage = "Agregue un valor valido")]
	public string? observaciones { get; set; }

	[Display(Name = "Conclusiones")]
	[MaxLength(800, ErrorMessage = "Agregue un valor valido")]
	public string? conclusiones { get; set; }

	[Display(Name = "Revisado")]
	public bool revisado { get; set; }

	[Display(Name = "Visitado")]
	public bool vistado { get; set; }

	[Display(Name = "Especial Observaciones")]
	public bool especial { get; set; }

	[Display(Name = "Otro")]
	[MaxLength(100, ErrorMessage = "Agregue un valor valido")]
	public string? especial_otro { get; set; }

	[Display(Name = "NSE")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DefaultValue("")]
	[MaxLength(3, ErrorMessage = "Agregue un valor valido")]
	public string? NSE_1 { get; set; }

	[Display(Name = "NSE+")]
	[Required(ErrorMessage = "Agregue un valor valido")]
	[DefaultValue("")]
	[MaxLength(3, ErrorMessage = "Agregue un valor valido")]
	public string? NSE_2 { get; set; }

	[Display(Name = "Vandalizado")]
	[MaxLength(25, ErrorMessage = "Agregue un valor valido")]
	public string? vandalizado { get; set; }

	[Display(Name = "Invadido")]
	[MaxLength(25, ErrorMessage = "Agregue un valor valido")]
	public string? invadido { get; set; }

	[Display(Name = "Desocupado")]
	public string? desocupado { get; set; }

	[Display(Name = "Tipificación")]
	public string? tipificacion { get; set; }

	[Display(Name = "Asentamiento")]
	[MaxLength(25, ErrorMessage = "Agregue un valor valido")]
	public string? asentamiento { get; set; }

	[Display(Name = "Tendencia")]
	[MaxLength(25, ErrorMessage = "Agregue un valor valido")]
	public string? tendencia { get; set; }

	[Display(Name = "Segmento")]
	[MaxLength(25, ErrorMessage = "Agregue un valor valido")]
	public string? segmento { get; set; }

	[Display(Name = "Áreas de convivencia")]
	[MaxLength(5, ErrorMessage = "Agregue un valor valido")]
	public string? areas_convivencia { get; set; }

	[Display(Name = "Áreas descripción")]
	[MaxLength(800, ErrorMessage = "Agregue un valor valido")]
	public string? areas_convivencia_desc { get; set; }

	public Inmuebles Inmueble { get; set; }

	public List<InmuebleComparativo> lstInmuebleComparativo { get; set; }

	public List<MotivoEspecial> lstMotivoEspecial { get; set; }

	public List<VisitaServicio> lstVisitaServicio { get; set; }

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		TimeSpan min = TimeSpan.FromHours(9.0);
		TimeSpan max = TimeSpan.FromHours(21.0);
		if (Hora < min || Hora > max)
		{
			yield return new ValidationResult("La hora debe estar entre las 09:00 y las 21:00.", new string[1] { "Hora" });
		}
	}
}
