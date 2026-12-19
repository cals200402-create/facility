using System;
using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;

namespace WebGestoriaCore.Data;

public class DatabaseHelper
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseHelper>? _logger;

    public DatabaseHelper(IConfiguration configuration, ILogger<DatabaseHelper>? logger = null)
    {
        _logger = logger;
        bool useAWS = configuration["AppSettings:UseAWS"]?.ToLower() == "true";
        _connectionString = useAWS
            ? configuration.GetConnectionString("AWS")
            : configuration.GetConnectionString("Local");

        _logger?.LogInformation($"DatabaseHelper usando conexión: {(useAWS ? "AWS" : "Local")}");
    }

    public DataTable GetDataTable(string query, params MySqlParameter[] parameters)
    {
        DataTable dt = new DataTable();
        try
        {
            _logger?.LogInformation($"GetDataTable - Query: {query}");
            if (parameters != null && parameters.Length > 0)
            {
                foreach (var p in parameters)
                {
                    _logger?.LogInformation($"GetDataTable - Parámetro: {p.ParameterName} = {p.Value}");
                }
            }

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();
            using MySqlCommand cmd = new MySqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            da.Fill(dt);
            _logger?.LogInformation($"GetDataTable - Registros obtenidos: {dt.Rows.Count}");
            return dt;
        }
        catch (Exception ex)
        {
            _logger?.LogError($"GetDataTable - Error: {ex.Message}");
            _logger?.LogError($"GetDataTable - StackTrace: {ex.StackTrace}");
            throw;
        }
    }

    public int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
    {
        try
        {
            _logger?.LogInformation($"ExecuteNonQuery - Query: {query}");
            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();
            using MySqlCommand cmd = new MySqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            int result = cmd.ExecuteNonQuery();
            _logger?.LogInformation($"ExecuteNonQuery - Filas afectadas: {result}");
            return result;
        }
        catch (Exception ex)
        {
            _logger?.LogError($"ExecuteNonQuery - Error: {ex.Message}");
            throw;
        }
    }

    public object ExecuteScalar(string query, params MySqlParameter[] parameters)
    {
        try
        {
            _logger?.LogInformation($"ExecuteScalar - Query: {query}");
            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();
            using MySqlCommand cmd = new MySqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            object result = cmd.ExecuteScalar();
            _logger?.LogInformation($"ExecuteScalar - Resultado: {result}");
            return result;
        }
        catch (Exception ex)
        {
            _logger?.LogError($"ExecuteScalar - Error: {ex.Message}");
            throw;
        }
    }
}