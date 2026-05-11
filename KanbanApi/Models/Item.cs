namespace KanbanApi.Models;

public class Item
{
    public int Id { get; set; }

    public int ColumnId { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public bool IsDone { get; set; }
}

public class PostItem
{
    public string Name { get; set; }
    
    public bool IsDone { get; set; }
    
    public string? Description { get; set; }
    
    public int ColumnId { get; set; }
}