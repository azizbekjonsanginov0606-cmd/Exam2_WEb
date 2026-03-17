using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Diagnostics;

public static class DapperLoggingExtensions
{
    public static async Task<List<T>> QueryWithLogAsync<T>(
        this IDbConnection db,
        string sql,
        object? param,
        ILogger logger)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            logger.LogInformation("SQL Query: {Sql} | Params: {@Params}", sql, param);

            var result = await db.QueryAsync<T>(sql, param);

            stopwatch.Stop();

            logger.LogInformation("SQL Completed in {Elapsed} ms", stopwatch.ElapsedMilliseconds);

            return result.ToList();
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            logger.LogError(ex, "SQL ERROR: {Sql}", sql);

            throw;
        }
    }

    public static async Task<T?> ExecuteScalarWithLogAsync<T>(
        this IDbConnection db,
        string sql,
        object? param,
        ILogger logger)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            logger.LogInformation("SQL Scalar: {Sql} | Params: {@Params}", sql, param);

            var result = await db.ExecuteScalarAsync<T>(sql, param);

            stopwatch.Stop();

            logger.LogInformation("SQL Completed in {Elapsed} ms", stopwatch.ElapsedMilliseconds);

            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            logger.LogError(ex, "SQL ERROR: {Sql}", sql);

            throw;
        }
    }

    public static async Task<int> ExecuteWithLogAsync(
        this IDbConnection db,
        string sql,
        object? param,
        ILogger logger)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            logger.LogInformation("SQL Execute: {Sql} | Params: {@Params}", sql, param);

            var rows = await db.ExecuteAsync(sql, param);

            stopwatch.Stop();

            logger.LogInformation("SQL Affected Rows: {Rows} | Time: {Elapsed} ms",
                rows, stopwatch.ElapsedMilliseconds);

            return rows;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            logger.LogError(ex, "SQL ERROR: {Sql}", sql);

            throw;
        }
    }
}