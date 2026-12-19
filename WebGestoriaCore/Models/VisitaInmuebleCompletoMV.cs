using System;

namespace WebGestoriaCore.Models;

public class VisitaInmuebleCompletoMV
{
	public int id_inmueble { get; set; }

	public string? folio_inmueble { get; set; }

	public string? folio_generico { get; set; }

	public string? estatus { get; set; }

	public string? estado { get; set; }

	public string? municipio { get; set; }

	public string? colonia { get; set; }

	public string? calle { get; set; }

	public string? no_exterior { get; set; }

	public string? no_interior { get; set; }

	public string? manzana { get; set; }

	public string? lote { get; set; }

	public string? referencia_calle { get; set; }

	public string? referencia_calle_2 { get; set; }

	public string? cp { get; set; }

	public string? direccion { get; set; }

	public string? estatusposesion { get; set; }

	public string? comentario { get; set; }

	public decimal latitud { get; set; }

	public decimal longitud { get; set; }

	public string? link_maps { get; set; }

	public int id_inmueblevisita { get; set; }

	public int estatus_visita { get; set; }

	public string? agua_toma { get; set; }

	public string? medidor { get; set; }

	public string? planta_emergencia { get; set; }

	public bool aire_acondicionado { get; set; }

	public DateTime? fecha_visita { get; set; }

	public string? Hora { get; set; }

	public string? fachada_inmueble { get; set; }

	public string? fachada_inmueble_salida { get; set; }

	public string? fachada_fraccionamiento { get; set; }

	public string? alrededor_1 { get; set; }

	public string? alrededor_2 { get; set; }

	public string? alrededor_3 { get; set; }

	public string? sala_comedor { get; set; }

	public string? cocina { get; set; }

	public string? bano_1 { get; set; }

	public string? bano_2 { get; set; }

	public string? bano_3 { get; set; }

	public string? medio_bano_1 { get; set; }

	public string? medio_bano_2 { get; set; }

	public string? recamara_1 { get; set; }

	public string? recamara_2 { get; set; }

	public string? recamara_3 { get; set; }

	public string? recamara_4 { get; set; }

	public string? escaleras { get; set; }

	public string? patio_delantero { get; set; }

	public string? patio_trasero { get; set; }

	public string? estacionamiento { get; set; }

	public string? area_lavado { get; set; }

	public string? terraza { get; set; }

	public string? medidor_agua { get; set; }

	public string? medidor_energia_electrica { get; set; }

	public string? medidor_gas { get; set; }

	public string? boiler { get; set; }

	public string? amenidades { get; set; }

	public int cajones_estacionamiento { get; set; }

	public int id_b_cg_conservacion { get; set; }

	public string? tipificacion { get; set; }

	public string? desocupado { get; set; }

	public string? invadido { get; set; }

	public string? observaciones { get; set; }

	public string? conclusiones { get; set; }

	public string? comentario_anuncio { get; set; }

	public string? numero_ticket { get; set; }

	public int id_servicio { get; set; }

	public int id_tipo_servicio { get; set; }

	public bool precio_mayorista { get; set; }

	public string? unidad_medida { get; set; }

	public decimal precio_unitario { get; set; }

	public decimal precio_unitariol { get; set; }

	public decimal penalizacion { get; set; }

	public int cantidad { get; set; }

	public int id_estatus_servicio { get; set; }

	public bool especial { get; set; }

	public string? anuncio { get; set; }

	public string? path_foto_planta_emergencia { get; set; }

	public bool requiereMantenimiento { get; set; }

	public string? mantenimiento { get; set; }

	public bool vistado { get; set; }

	public string? aire_acondicionado2 { get; set; }

	public string? nombre_tipo_servicio { get; set; }

	public int unidad_medida_minorista { get; set; }

	public decimal precio_unitario_minorista { get; set; }

	public decimal precio_unitariol_minorista { get; set; }

	public decimal penalizacion_minorista { get; set; }

	public int unidad_medida_mayorista { get; set; }

	public decimal precio_unitario_mayorista { get; set; }

	public decimal precio_unitariol_mayorista { get; set; }

	public decimal penalizacion_mayorista { get; set; }
}
