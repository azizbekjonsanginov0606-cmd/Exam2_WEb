using System.Data;

namespace WorkSpace.Infrastructure.Interfaces;

public interface IDbConnectionContext
{
    IDbConnection CreateConnection();
}
