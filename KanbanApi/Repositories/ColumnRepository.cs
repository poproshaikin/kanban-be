using Dapper;
using KanbanApi.Models;

namespace KanbanApi.Repositories;

public class ColumnRepository : RepositoryBase
{
    public ColumnRepository(string connectionString) : base(connectionString)
    {
    }

    public IEnumerable<Column> GetAll()
    {
        return Connection.Query<Column>("SELECT * FROM columns");
    }

    public int Add(PostColumn column)
    {
        return Connection.ExecuteScalar<int>("INSERT INTO columns (title, user_id) VALUES (@Title, @UserId) RETURNING id", new
        {
            column.Title,
            column.UserId
        });
    }

    public void Delete(int id)
    {
        Connection.Execute("DELETE FROM columns WHERE id = @Id", new { Id = id });
    }
}