namespace Kanban.Domain.Entities;

public class Board
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    public List<Column> Columns { get; set; } = new();

}