namespace Kanban.Api.Dtos;

public record CreateCardDto(string Title, string? Description, DateTime? DueDate);
public record UpdateCardDto(string Title, string? Description, DateTime? DueDate);
public record MoveCardDto(int ColumnId, int Position);