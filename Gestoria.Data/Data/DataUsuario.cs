using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using MySql.Data.MySqlClient;

namespace Gestoria.Data.Data;

public static class DataUsuario
{
	public static Usuario RecuperaUsuario(string username, string password, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			conn.Open();
			DynamicParameters parameters = new DynamicParameters();
			parameters.Add("p_Username", username);
			parameters.Add("p_Password", password);
			CommandType? commandType = CommandType.StoredProcedure;
			return conn.QueryFirstOrDefault<Usuario>("SPS_UsuarioLogin", parameters, null, null, commandType) ?? new Usuario();
		}
		catch (Exception)
		{
			return new Usuario();
		}
	}

	public static Usuario RecuperaUsuarioDirecto(string username, string password, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			conn.Open();
			string query = "\r\n                    SELECT IdUsuario, Username, Nombre, Apellido1, Apellido2, Nivel, Status, Puesto, Telefono, Email, Rol\r\n                    FROM cgusuarios\r\n                    WHERE Username = @Username\r\n                    AND CONVERT(AES_DECRYPT(Password, 'Lomelin') USING utf8) = @Password\r\n                    AND Status = 1";
			return conn.QueryFirstOrDefault<Usuario>(query, new
			{
				Username = username,
				Password = password
			}) ?? new Usuario();
		}
		catch (Exception)
		{
			return new Usuario();
		}
	}

	public static List<Usuario> ObtenerUsuarios(string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "\r\n                    SELECT IdUsuario, Username, Nombre, Apellido1, Apellido2, Nivel, Status, Puesto, Telefono, Email, Rol \r\n                    FROM cgusuarios \r\n                    WHERE Status = 1\r\n                    ORDER BY Nombre, Apellido1";
			return conn.Query<Usuario>(query).ToList();
		}
		catch (Exception)
		{
			return new List<Usuario>();
		}
	}

	public static Usuario ObtenerUsuarioPorId(int id, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "\r\n                    SELECT IdUsuario, Username, Nombre, Apellido1, Apellido2, Nivel, Status, Puesto, Telefono, Email, Rol \r\n                    FROM cgusuarios \r\n                    WHERE IdUsuario = @IdUsuario";
			return conn.QueryFirstOrDefault<Usuario>(query, new
			{
				IdUsuario = id
			});
		}
		catch (Exception)
		{
			return new Usuario();
		}
	}

	public static bool ValidaUsuario(string username, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "SELECT COUNT(1) FROM cgusuarios WHERE Username = @Username";
			return conn.ExecuteScalar<int>(query, new
			{
				Username = username
			}) > 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool ValidaUsuario(string username, int IdUsuario, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "SELECT COUNT(1) FROM cgusuarios WHERE Username = @Username AND IdUsuario != @IdUsuario";
			return conn.ExecuteScalar<int>(query, new
			{
				Username = username,
				IdUsuario = IdUsuario
			}) > 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool CrearUsuario(Usuario usuario, string password, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "\r\n                    INSERT INTO cgusuarios \r\n                    (Username, Nombre, Apellido1, Apellido2, Password, Nivel, Status, Puesto, Telefono, Email, Rol)\r\n                    VALUES \r\n                    (@Username, @Nombre, @Apellido1, @Apellido2, AES_ENCRYPT(@Password, 'Lomelin'), @Nivel, @Status, @Puesto, @Telefono, @Email, @Rol)";
			return conn.Execute(query, new
			{
				Username = usuario.Username,
				Nombre = (usuario.Nombre ?? ""),
				Apellido1 = (usuario.Apellido1 ?? ""),
				Apellido2 = (usuario.Apellido2 ?? ""),
				Password = password,
				Nivel = usuario.Nivel,
				Status = usuario.Status,
				Puesto = (usuario.Puesto ?? ""),
				Telefono = (usuario.Telefono ?? ""),
				Email = (usuario.Email ?? ""),
				Rol = (usuario.Rol ?? "Usuario")
			}) > 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool ActualizarPassword(int idUsuario, string nuevaPassword, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "\r\n                    UPDATE cgusuarios \r\n                    SET Password = AES_ENCRYPT(@Password, 'Lomelin'),\r\n                        DateEdit = CURRENT_TIMESTAMP\r\n                    WHERE IdUsuario = @IdUsuario";
			return conn.Execute(query, new
			{
				IdUsuario = idUsuario,
				Password = nuevaPassword
			}) > 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool ActualizarUsuario(Usuario usuario, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "\r\n                    UPDATE cgusuarios \r\n                    SET Nombre = @Nombre,\r\n                        Apellido1 = @Apellido1,\r\n                        Apellido2 = @Apellido2,\r\n                        Nivel = @Nivel,\r\n                        Status = @Status,\r\n                        Puesto = @Puesto,\r\n                        Telefono = @Telefono,\r\n                        Email = @Email,\r\n                        Rol = @Rol,\r\n                        DateEdit = CURRENT_TIMESTAMP\r\n                    WHERE IdUsuario = @IdUsuario";
			return conn.Execute(query, new
			{
				IdUsuario = usuario.IdUsuario,
				Nombre = (usuario.Nombre ?? ""),
				Apellido1 = (usuario.Apellido1 ?? ""),
				Apellido2 = (usuario.Apellido2 ?? ""),
				Nivel = usuario.Nivel,
				Status = usuario.Status,
				Puesto = (usuario.Puesto ?? ""),
				Telefono = (usuario.Telefono ?? ""),
				Email = (usuario.Email ?? ""),
				Rol = (usuario.Rol ?? "Usuario")
			}) > 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool EliminarUsuario(int idUsuario, string connectionString)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connectionString);
			string query = "\r\n                    UPDATE cgusuarios \r\n                    SET Status = 0,\r\n                        DateEdit = CURRENT_TIMESTAMP\r\n                    WHERE IdUsuario = @IdUsuario";
			return conn.Execute(query, new
			{
				IdUsuario = idUsuario
			}) > 0;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
