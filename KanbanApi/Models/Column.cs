namespace KanbanApi.Models;

public class Column
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public int UserId { get; set; }
}

public class PostColumn
{
    public string Title { get; set; }
    
    public int? UserId { get; set; }
}