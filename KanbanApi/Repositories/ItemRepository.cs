using Dapper;
using KanbanApi.Models;

namespace KanbanApi.Repositories;

public class ItemRepository : RepositoryBase
{
    public ItemRepository(string connectionString) : base(connectionString)
    {
    }

    public IEnumerable<Item> GetItems()
    {
        return Connection.Query<Item>("SELECT * FROM items");
    }
    
    public Item? GetItem(int id)
    {
        return Connection.QueryFirstOrDefault<Item>("SELECT * FROM items WHERE id = @Id", new { Id = id});
    }

    public IEnumerable<Item> GetItems(int columnId)
    {
        return Connection.Query<Item>("SELECT * FROM items WHERE column_id = @ColumnId", new
        {
            ColumnId = columnId
        });
    }

    public int Add(PostItem item)
    {
        return Connection.ExecuteScalar<int>("INSERT INTO items(name, is_done, description, column_id) VALUES(@Name, @IsDone, @Description, @ColumnId) RETURNING id", new
        {
            item.Name, item.IsDone, Description = item.Description ?? "", item.ColumnId
        });
    }

    public void ToggleDone(int itemId)
    {
        var isDone = Connection.ExecuteScalar<bool>("SELECT is_done FROM items WHERE id = @ItemId", new
        {
            ItemId = itemId
        });

        Connection.Execute("UPDATE items SET is_done = @OppositeIsDone WHERE id = @ItemId", new
        {
            ItemId = itemId,
            OppositeIsDone = !isDone
        });
    }

    public void Delete(int id)
    {
        Connection.Execute("DELETE FROM items WHERE id = @Id", new
        {
            Id = id
        });
    }

    public void ChangeDescription(int itemId, string newDescription)
    {
        Connection.Execute("UPDATE items SET description = @NewDescription WHERE id = @Id", new
        {
            ItemId = itemId,
            NewDescription = newDescription
        });
    }
}