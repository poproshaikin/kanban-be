using Dapper;
using KanbanApi.Models;

namespace KanbanApi.Repositories;

public class UserRepository : RepositoryBase
{
    public UserRepository(string connectionString) : base(connectionString)
    {
    }

    public IEnumerable<User> GetUsers()
    {
        return Connection.Query<User>("SELECT * FROM users");
    }
}