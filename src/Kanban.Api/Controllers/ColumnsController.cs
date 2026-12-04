using Kanban.Api.Hubs;
using Kanban.Api.Auth;
using Kanban.Api.Dtos;
using Kanban.Domain.Entities;
using Kanban.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/boards/{boardId}/columns")]
public class ColumnsController : ControllerBase
{
    private readonly KanbanDbContext _db;
    private readonly BoardNotifier _notifier;

    public ColumnsController(KanbanDbContext db, BoardNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    [HttpGet]
    public async Task<ActionResult<List<ColumnDto>>> GetAll(int boardId)
    {
        var userId = User.GetUserId();
        if (!await _db.Boards.AnyAsync(b => b.Id == boardId && b.OwnerId == userId)) return NotFound();

        return await _db.Columns
            .Where(c => c.BoardId == boardId)
            .OrderBy(c => c.Position)
            .Select(c => new ColumnDto(c.Id, c.Title, c.Position))
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<ColumnDto>> Create(int boardId, CreateColumnDto dto)
    {
        var userId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Il titolo è obbligatorio.");
        if (!await _db.Boards.AnyAsync(b => b.Id == boardId && b.OwnerId == userId)) return NotFound();

        var lastPosition = await _db.Columns
            .Where(c => c.BoardId == boardId)
            .MaxAsync(c => (int?)c.Position) ?? -1;

        var column = new Column { Title = dto.Title, BoardId = boardId, Position = lastPosition + 1 };
        _db.Columns.Add(column);
        await _db.SaveChangesAsync();
        await _notifier.Changed(boardId);

        return CreatedAtAction(nameof(GetAll), new { boardId },
            new ColumnDto(column.Id, column.Title, column.Position));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int boardId, int id, UpdateColumnDto dto)
    {
        var userId = User.GetUserId();
        var column = await _db.Columns.FirstOrDefaultAsync(
            c => c.Id == id && c.BoardId == boardId && c.Board.OwnerId == userId);
        if (column is null) return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Il titolo è obbligatorio.");

        column.Title = dto.Title;
        await _db.SaveChangesAsync();
        await _notifier.Changed(boardId);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int boardId, int id)
    {
        var userId = User.GetUserId();
        var column = await _db.Columns.FirstOrDefaultAsync(
            c => c.Id == id && c.BoardId == boardId && c.Board.OwnerId == userId);
        if (column is null) return NotFound();

        _db.Columns.Remove(column);
        await _db.SaveChangesAsync();
        await _notifier.Changed(boardId);
        return NoContent();
    }
}
