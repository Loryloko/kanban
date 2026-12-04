namespace Kanban.Api.Dtos;

public record ColumnDto(int Id, string Title, int Position);
public record CreateColumnDto(string Title);
public record UpdateColumnDto(string Title);

public record CardDto(int Id, string Title, string? Description, DateTime? DueDate, int Position);
public record ColumnDetailDto(int Id, string Title, int Position, List<CardDto> Cards);
public record BoardDetailDto(int Id, string Name, List<ColumnDetailDto> Columns);