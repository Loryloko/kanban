namespace Kanban.Domain.Entities;

public class Card
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public int Position { get; set; }
    public int ColumnId { get; set; }
    public Column Column { get; set; } = null!;
}