using System;
using System.Data;
using System.Data.Common;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AppNorthwind.ApiService;

public class SqlDataAccess
{
    private IConfiguration _config;
    public SqlDataAccess(IConfiguration config)
    {
        _config = config;
    }

    public async Task<List<T>> LoadDataAsync<T,U>(
        string storedProcedure, 
        U parameters, 
        string connectionStringName)
    {
        string connectionString = _config.GetConnectionString(connectionStringName) 
            ?? throw new Exception("The connection string does not exist");

        using DbConnection connection = new SqlConnection(connectionString);

        List<T> rows = (await connection.QueryAsync<T>(
            storedProcedure, 
            parameters, 
            commandType: CommandType.StoredProcedure)).ToList();

        return rows;
    }

    public async Task SaveDataAsync<T>(
        string storedProcedure, 
        T parameters, 
        string connectionStringName)
    {
        string connectionString = _config.GetConnectionString(connectionStringName) 
            ?? throw new Exception("The connection string does not exist");

        using DbConnection connection = new SqlConnection(connectionString);

        await connection.ExecuteAsync(
            storedProcedure, 
            parameters, 
            commandType: CommandType.StoredProcedure);
    }
}
