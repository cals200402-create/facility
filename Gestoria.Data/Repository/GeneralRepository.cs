using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;

namespace Gestoria.Data.Repository;

public class GeneralRepository<T> : IDisposable where T : class
{
	public DataTable GetDataTable(string spName, DynamicParameters parameters = null)
	{
		using IDbConnection connection = new DataRepository().GetConnection();
		DataTable dataTable = new DataTable();
		using (IDbCommand command = connection.CreateCommand())
		{
			command.CommandText = spName;
			command.CommandType = CommandType.StoredProcedure;
			if (parameters != null)
			{
				foreach (string param in parameters.ParameterNames)
				{
					IDbDataParameter dbParam = command.CreateParameter();
					dbParam.ParameterName = param;
					dbParam.Value = parameters.Get<object>(param);
					command.Parameters.Add(dbParam);
				}
			}
			using IDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection);
			dataTable.Load(reader);
		}
		return dataTable;
	}

	public async Task<DataTable> GetDataTableAsync(string spName, DynamicParameters? parameters = null)
	{
		DataRepository _db = new DataRepository();
		using IDbConnection connection = _db.GetConnection();
		DataTable dataTable = new DataTable();
		CommandType? commandType = CommandType.StoredProcedure;
		using IDataReader reader = await connection.ExecuteReaderAsync(spName, parameters, null, null, commandType);
		dataTable.Load(reader);
		return dataTable;
	}

	public List<T> GetList(string spName, DynamicParameters? parameters = null)
	{
		using IDbConnection connection = new DataRepository().GetConnection();
		CommandType? commandType = CommandType.StoredProcedure;
		return connection.Query<T>(spName, parameters, null, buffered: true, null, commandType).ToList();
	}

	public async Task<List<T>> GetListAsync(string spName, DynamicParameters? parameters = null)
	{
		DataRepository _db = new DataRepository();
		using IDbConnection connection = _db.GetConnection();
		CommandType? commandType = CommandType.StoredProcedure;
		return (await connection.QueryAsync<T>(spName, parameters, null, null, commandType)).ToList();
	}

	public T? GetSingle(string spName, DynamicParameters? parameters = null)
	{
		using IDbConnection connection = new DataRepository().GetConnection();
		CommandType? commandType = CommandType.StoredProcedure;
		return connection.QueryFirstOrDefault<T>(spName, parameters, null, null, commandType);
	}

	public int Execute(string spName, DynamicParameters? parameters = null)
	{
		using IDbConnection connection = new DataRepository().GetConnection();
		CommandType? commandType = CommandType.StoredProcedure;
		return connection.Execute(spName, parameters, null, null, commandType);
	}

	public string ExecuteS(string spName, DynamicParameters parameters = null, bool returnId = false)
	{
		using IDbConnection connection = new DataRepository().GetConnection();
		CommandType? commandType = CommandType.StoredProcedure;
		return connection.ExecuteScalar<string>(spName, parameters, null, null, commandType) ?? "";
	}

	public int GetScalar(string spName, DynamicParameters? parameters = null)
	{
		using IDbConnection connection = new DataRepository().GetConnection();
		CommandType? commandType = CommandType.StoredProcedure;
		return connection.ExecuteScalar<int>(spName, parameters, null, null, commandType);
	}

	public void Dispose()
	{
	}
}
