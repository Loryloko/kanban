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
[Route("api/[controller]")]
public class BoardsController : ControllerBase
{
    private readonly KanbanDbContext _db;
    private readonly BoardNotifier _notifier;

    public BoardsController(KanbanDbContext db, BoardNotifier notifier)
    {_db = db;
        _notifier = notifier;
    }  

    [HttpGet]
    public async Task<ActionResult<List<BoardDto>>> GetAll()
    {
        var userId = User.GetUserId();
        var boards = await _db.Boards
            .Where(b => b.OwnerId == userId)
            .Select(b => new BoardDto(b.Id, b.Name))
            .ToListAsync();
        return boards;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BoardDetailDto>> GetById(int id)
    {
        var userId = User.GetUserId();
        var board = await _db.Boards
            .Where(b => b.Id == id && b.OwnerId == userId)
            .Select(b => new BoardDetailDto(
                b.Id,
                b.Name,
                b.Columns.OrderBy(c => c.Position).Select(c => new ColumnDetailDto(
                    c.Id,
                    c.Title,
                    c.Position,
                    c.Cards.OrderBy(k => k.Position)
                        .Select(k => new CardDto(k.Id, k.Title, k.Description, k.DueDate, k.Position))
                        .ToList()
                )).ToList()
            ))
            .FirstOrDefaultAsync();

        if (board is null) return NotFound();
        return board;
    }

    [HttpPost]
    public async Task<ActionResult<BoardDto>> Create(CreateBoardDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Il nome è obbligatorio.");

        var board = new Board { Name = dto.Name, OwnerId = User.GetUserId() };
        _db.Boards.Add(board);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = board.Id },
            new BoardDto(board.Id, board.Name));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBoardDto dto)
    {
        var userId = User.GetUserId();
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == id && b.OwnerId == userId);
        if (board is null) return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Il nome è obbligatorio.");

        board.Name = dto.Name;
        await _db.SaveChangesAsync();
        await _notifier.Changed(id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserId();
        var board = await _db.Boards.FirstOrDefaultAsync(b => b.Id == id && b.OwnerId == userId);
        if (board is null) return NotFound();

        _db.Boards.Remove(board);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
