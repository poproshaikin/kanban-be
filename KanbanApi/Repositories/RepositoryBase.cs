using System.Data.Common;
using Npgsql;

namespace KanbanApi.Repositories;

public abstract class RepositoryBase : IDisposable
{
    protected DbConnection Connection { get; }

    protected RepositoryBase(string connectionString)
    {
        Connection = new NpgsqlConnection(connectionString);
        Connection.Open();
    }

    public void Dispose()
    {
        Connection.Close();
        Connection.Dispose();
    }
}