using System.Data;
using Npgsql;

namespace ExamDotnet2.Data;

public interface IDbContext
{
    public IDbConnection GetConnection();
}
public class DbContext:IDbContext
{
    private readonly string _connection;

    public DbContext(string connection)
    {
        _connection = connection;
    }

    public IDbConnection GetConnection()
    {
        return new NpgsqlConnection(_connection);
    }
}