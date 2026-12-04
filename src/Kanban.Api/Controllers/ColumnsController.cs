using Kanban.Api.Dtos;
using Kanban.Domain.Entities;
using Kanban.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("api/boards/{boardId}/columns")]
public class ColumnsController : ControllerBase
{
    private readonly KanbanDbContext _db;

    public ColumnsController(KanbanDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<ColumnDto>>> GetAll(int boardId)
    {
        if (!await _db.Boards.AnyAsync(b => b.Id == boardId)) return NotFound();

        return await _db.Columns
            .Where(c => c.BoardId == boardId)
            .OrderBy(c => c.Position)
            .Select(c => new ColumnDto(c.Id, c.Title, c.Position))
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<ColumnDto>> Create(int boardId, CreateColumnDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Il titolo è obbligatorio.");
        if (!await _db.Boards.AnyAsync(b => b.Id == boardId)) return NotFound();

        var lastPosition = await _db.Columns
            .Where(c => c.BoardId == boardId)
            .MaxAsync(c => (int?)c.Position) ?? -1;

        var column = new Column { Title = dto.Title, BoardId = boardId, Position = lastPosition + 1 };
        _db.Columns.Add(column);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { boardId },
            new ColumnDto(column.Id, column.Title, column.Position));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int boardId, int id, UpdateColumnDto dto)
    {
        var column = await _db.Columns.FirstOrDefaultAsync(c => c.Id == id && c.BoardId == boardId);
        if (column is null) return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Il titolo è obbligatorio.");

        column.Title = dto.Title;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int boardId, int id)
    {
        var column = await _db.Columns.FirstOrDefaultAsync(c => c.Id == id && c.BoardId == boardId);
        if (column is null) return NotFound();

        _db.Columns.Remove(column);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}