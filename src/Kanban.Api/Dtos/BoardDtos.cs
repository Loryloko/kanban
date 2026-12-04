namespace Kanban.Api.Dtos;

public record BoardDto(int Id, string Name);
public record CreateBoardDto(string Name);
public record UpdateBoardDto(string Name);