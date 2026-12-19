using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;
using WebGestoriaCore.Models;

namespace WebGestoriaCore.Data;

public class DataVisitainmueblecrear
{
    private readonly DatabaseHelper _db;
    private readonly string _connectionString;

    public DataVisitainmueblecrear(DatabaseHelper db, IConfiguration configuration)
    {
        _db = db;
        _connectionString = configuration.GetValue<bool>("AppSettings:UseAWS")
            ? configuration.GetConnectionString("AWS")
            : configuration.GetConnectionString("Local");
    }

    // ⭐ El parámetro cantidad recibe decimal
    public int GuardarVisita(VisitaInmuebleCompletoMV model, int id_tipo_servicio, int precio_mayorista, int unidad_medida, decimal precio_unitario, decimal precio_unitariol, decimal penalizacion, decimal cantidad)
    {
        try
        {
            DateTime fechaVisita = model.fecha_visita ?? DateTime.Now;
            if (!string.IsNullOrEmpty(model.Hora) && TimeSpan.TryParse(model.Hora, out var hora))
            {
                fechaVisita = fechaVisita.Date.Add(hora);
            }

            using MySqlConnection cn = new MySqlConnection(_connectionString);
            cn.Open();

            using MySqlCommand cmd = new MySqlCommand("SPI_InmuebleVisita", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            // ============================================================
            // MAPEO DE PARÁMETROS DEL SP (Inmueble)
            // ============================================================
            cmd.Parameters.AddWithValue("@p_id_inmueble", model.id_inmueble);
            cmd.Parameters.AddWithValue("@p_estatus_visita", model.estatus_visita);
            cmd.Parameters.AddWithValue("@p_fecha_visita", fechaVisita);
            cmd.Parameters.AddWithValue("@p_mapa_seguridad", 0);
            cmd.Parameters.AddWithValue("@p_inclusion", 0);
            cmd.Parameters.AddWithValue("@p_no_anuncios", 0);
            cmd.Parameters.AddWithValue("@p_marquesina", 0);
            cmd.Parameters.AddWithValue("@p_letras_rotuladas", 0);
            cmd.Parameters.AddWithValue("@p_bandera", 0);
            cmd.Parameters.AddWithValue("@p_paleta", 0);
            cmd.Parameters.AddWithValue("@p_unipolar", 0);
            cmd.Parameters.AddWithValue("@p_totem", 0);
            cmd.Parameters.AddWithValue("@p_contrato_renta", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_sucursal_precio", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_totales", 0.00m);
            cmd.Parameters.AddWithValue("@p_no_comparables", 0);
            cmd.Parameters.AddWithValue("@p_valor_mercado", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_rango_inf", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_rango_sup", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_rango_inf2", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_rango_sup2", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_rango_inf3", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_rango_sup3", 0.00m);
            cmd.Parameters.AddWithValue("@p_id_b_cg_valor_mercado", 0);
            cmd.Parameters.AddWithValue("@p_id_b_cg_conservacion", model.id_b_cg_conservacion);
            cmd.Parameters.AddWithValue("@p_aire_acondicionado", model.aire_acondicionado ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_planta_emergencia", model.planta_emergencia ?? "");
            cmd.Parameters.AddWithValue("@p_impermeabilizacion", "");
            cmd.Parameters.AddWithValue("@p_medidor", model.medidor ?? "");
            cmd.Parameters.AddWithValue("@p_medidor_direccion", "");
            cmd.Parameters.AddWithValue("@p_agua_toma", model.agua_toma ?? "");
            cmd.Parameters.AddWithValue("@p_agua_toma_direccion", "");
            cmd.Parameters.AddWithValue("@p_practicajas", 0);
            cmd.Parameters.AddWithValue("@p_practicajas_servicio", 0);
            cmd.Parameters.AddWithValue("@p_ventanillas", 0);
            cmd.Parameters.AddWithValue("@p_ventanillas_servicio", 0);
            cmd.Parameters.AddWithValue("@p_cajeros_automaticos", 0);
            cmd.Parameters.AddWithValue("@p_cajeros_automaticos_servicio", 0);
            cmd.Parameters.AddWithValue("@p_cajones_estacionamiento", model.cajones_estacionamiento);
            cmd.Parameters.AddWithValue("@p_cajones_estacionamiento_servicio", 0);
            cmd.Parameters.AddWithValue("@p_cajones_estacionamiento_ejecutivo", 0);
            cmd.Parameters.AddWithValue("@p_cajones_estacionamiento_ejecutivo_servicio", 0);
            cmd.Parameters.AddWithValue("@p_operador_estacionamiento", "");
            cmd.Parameters.AddWithValue("@p_libre", 0);
            cmd.Parameters.AddWithValue("@p_cortesias", 0);
            cmd.Parameters.AddWithValue("@p_concesionaria", 0);
            cmd.Parameters.AddWithValue("@p_valet_parking", 0);
            cmd.Parameters.AddWithValue("@p_personal_exterior", 0);

            // Fotos
            cmd.Parameters.AddWithValue("@p_fachada_inmueble", model.fachada_inmueble ?? "");
            cmd.Parameters.AddWithValue("@p_fachada_inmueble_salida", model.fachada_inmueble_salida ?? "");
            cmd.Parameters.AddWithValue("@p_fachada_fraccionamiento", model.fachada_fraccionamiento ?? "");
            cmd.Parameters.AddWithValue("@p_alrededor_1", model.alrededor_1 ?? "");
            cmd.Parameters.AddWithValue("@p_alrededor_2", model.alrededor_2 ?? "");
            cmd.Parameters.AddWithValue("@p_alrededor_3", model.alrededor_3 ?? "");
            cmd.Parameters.AddWithValue("@p_sala_comedor", model.sala_comedor ?? "");
            cmd.Parameters.AddWithValue("@p_cocina", model.cocina ?? "");
            cmd.Parameters.AddWithValue("@p_bano_1", model.bano_1 ?? "");
            cmd.Parameters.AddWithValue("@p_bano_2", model.bano_2 ?? "");
            cmd.Parameters.AddWithValue("@p_bano_3", model.bano_3 ?? "");
            cmd.Parameters.AddWithValue("@p_medio_bano_1", model.medio_bano_1 ?? "");
            cmd.Parameters.AddWithValue("@p_medio_bano_2", model.medio_bano_2 ?? "");
            cmd.Parameters.AddWithValue("@p_recamara_1", model.recamara_1 ?? "");
            cmd.Parameters.AddWithValue("@p_recamara_2", model.recamara_2 ?? "");
            cmd.Parameters.AddWithValue("@p_recamara_3", model.recamara_3 ?? "");
            cmd.Parameters.AddWithValue("@p_recamara_4", model.recamara_4 ?? "");
            cmd.Parameters.AddWithValue("@p_escaleras", model.escaleras ?? "");
            cmd.Parameters.AddWithValue("@p_patio_delantero", model.patio_delantero ?? "");
            cmd.Parameters.AddWithValue("@p_patio_trasero", model.patio_trasero ?? "");
            cmd.Parameters.AddWithValue("@p_estacionamiento", model.estacionamiento ?? "");
            cmd.Parameters.AddWithValue("@p_area_lavado", model.area_lavado ?? "");
            cmd.Parameters.AddWithValue("@p_terraza", model.terraza ?? "");
            cmd.Parameters.AddWithValue("@p_medidor_agua", model.medidor_agua ?? "");
            cmd.Parameters.AddWithValue("@p_medidor_energia_electrica", model.medidor_energia_electrica ?? "");
            cmd.Parameters.AddWithValue("@p_medidor_gas", model.medidor_gas ?? "");
            cmd.Parameters.AddWithValue("@p_boiler", model.boiler ?? "");
            cmd.Parameters.AddWithValue("@p_amenidades", model.amenidades ?? "");

            // Datos generales
            cmd.Parameters.AddWithValue("@p_observaciones", model.observaciones ?? "");
            cmd.Parameters.AddWithValue("@p_conclusiones", model.conclusiones ?? "");
            cmd.Parameters.AddWithValue("@p_vinculo_mapa", "");
            cmd.Parameters.AddWithValue("@p_m2_terreno", 0.00m);
            cmd.Parameters.AddWithValue("@p_area_rentable", 0.00m);
            cmd.Parameters.AddWithValue("@p_m2_construccion", 0.00m);
            cmd.Parameters.AddWithValue("@p_superficie_estacionamiento", 0.00m);
            cmd.Parameters.AddWithValue("@p_valor_comercial", 0.00m);
            cmd.Parameters.AddWithValue("@p_id_b_variacion_inmueble", 1);
            cmd.Parameters.AddWithValue("@p_revisado", 0);
            cmd.Parameters.AddWithValue("@p_vistado", model.vistado ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_especial", model.especial ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_especial_otro", "");
            cmd.Parameters.AddWithValue("@p_requiereMantenimiento", 0);
            cmd.Parameters.AddWithValue("@p_mantenimiento", model.mantenimiento ?? "");
            cmd.Parameters.AddWithValue("@p_aire_acondicionado2", model.aire_acondicionado2 ?? "");
            cmd.Parameters.AddWithValue("@p_NSE_1", "");
            cmd.Parameters.AddWithValue("@p_NSE_2", "");
            cmd.Parameters.AddWithValue("@p_vandalizado", "");
            cmd.Parameters.AddWithValue("@p_invadido", model.invadido ?? "");
            cmd.Parameters.AddWithValue("@p_desocupado", model.desocupado ?? "");
            cmd.Parameters.AddWithValue("@p_estacionamiento2", "");
            cmd.Parameters.AddWithValue("@p_tipificacion", model.tipificacion ?? "");
            cmd.Parameters.AddWithValue("@p_asentamiento", "");
            cmd.Parameters.AddWithValue("@p_tendencia", "");
            cmd.Parameters.AddWithValue("@p_segmento", "");
            cmd.Parameters.AddWithValue("@p_areas_convivencia", "No");
            cmd.Parameters.AddWithValue("@p_areas_convivencia_desc", "");
            cmd.Parameters.AddWithValue("@p_anuncio", model.anuncio ?? "");
            cmd.Parameters.AddWithValue("@p_comentario", model.comentario ?? "");
            cmd.Parameters.AddWithValue("@p_requiereObservacion", 0);
            cmd.Parameters.AddWithValue("@p_numero_ticket", model.numero_ticket ?? "");
            cmd.Parameters.AddWithValue("@p_id_servicio", model.id_servicio);
            cmd.Parameters.AddWithValue("@p_id_estatus_servicio", model.id_estatus_servicio);

            // ============================================================
            // MAPEO DE SERVICIOS
            // ============================================================
            cmd.Parameters.AddWithValue("@p_id_tipo_servicio", id_tipo_servicio);
            cmd.Parameters.AddWithValue("@p_precio_mayorista", precio_mayorista);
            cmd.Parameters.AddWithValue("@p_unidad_medida", unidad_medida);
            cmd.Parameters.AddWithValue("@p_precio_unitario", precio_unitario);
            cmd.Parameters.AddWithValue("@p_precio_unitariol", precio_unitariol);
            cmd.Parameters.AddWithValue("@p_penalizacion", penalizacion);

            // ⭐ Se fuerza el tipo de dato explícitamente para que no marque error
            cmd.Parameters.Add("@p_cantidad", MySqlDbType.Decimal).Value = cantidad;

            // Ejecutamos el SP y obtenemos el ID insertado
            int nuevoId = Convert.ToInt32(cmd.ExecuteScalar());
            return nuevoId;
        }
        catch (Exception ex)
        {
            // ⭐ En lugar de tragarnos el error, lo lanzamos al Controlador
            throw new Exception("Error al insertar visita (Data): " + ex.Message, ex);
        }
    }
}