namespace Kanban.Domain.Entities;

public class Column
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Position { get; set; }
    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;
    public List<Card> Cards { get; set; } = new();
}