using System;
using System.Data;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace Gestoria.Data.Repository;

public class DataRepository : IDisposable
{
    private readonly MySqlConnection _connection;

    private bool _disposed;

    public DataRepository()
    {
        string connectionString = GetConnectionString();
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new Exception("No se encontró la cadena de conexión en appsettings.json");
        }
        _connection = new MySqlConnection(connectionString);
    }

    private string GetConnectionString()
    {
        try
        {
            IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).AddJsonFile("appsettings." + (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development") + ".json", optional: true)
                .Build();
            string connectionString = ((configuration["AppSettings:UseAWS"]?.ToLower() == "true") ? configuration.GetConnectionString("AWS") : configuration.GetConnectionString("Local"));
            if (!string.IsNullOrEmpty(connectionString))
            {
                return connectionString;
            }
            throw new Exception("No se encontró ninguna cadena de conexión válida");
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener cadena de conexión: " + ex.Message);
        }
    }

    public IDbConnection GetConnection()
    {
        try
        {
            MySqlConnection mySqlConnection = new MySqlConnection(_connection.ConnectionString);
            mySqlConnection.Open();
            return mySqlConnection;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al abrir conexión: " + ex.Message + ". ConnectionString: " + _connection.ConnectionString);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            if (_connection.State == ConnectionState.Open)
            {
                _connection.Close();
            }
            _connection.Dispose();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}
