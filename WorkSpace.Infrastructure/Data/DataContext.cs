using System.Data;
using Npgsql;
using WorkSpace.Infrastructure.Interfaces;
namespace Infrastrucutre.Data;

public class DataContext:IDbConnectionContext
{
    private const string _connectionString = @"Host = localhost;
                                            Port=5433;
                                            Database = exam2_web_rest_api;
                                            Username = hacker;
                                            Password = 200606;"; 

    public IDbConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}
