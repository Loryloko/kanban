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
[Route("api")]
public class CardsController : ControllerBase
{
    private readonly KanbanDbContext _db;

    public CardsController(KanbanDbContext db) => _db = db;

    private static CardDto ToDto(Card c) =>
        new(c.Id, c.Title, c.Description, c.DueDate, c.Position);

    // Una card appartiene all'utente se la sua board ha lui come proprietario.
    private Task<Card?> FindOwnedCard(int id)
    {
        var userId = User.GetUserId();
        return _db.Cards.FirstOrDefaultAsync(c => c.Id == id && c.Column.Board.OwnerId == userId);
    }

    [HttpGet("cards/{id}")]
    public async Task<ActionResult<CardDto>> GetById(int id)
    {
        var card = await FindOwnedCard(id);
        if (card is null) return NotFound();
        return ToDto(card);
    }

    [HttpPost("columns/{columnId}/cards")]
    public async Task<ActionResult<CardDto>> Create(int columnId, CreateCardDto dto)
    {
        var userId = User.GetUserId();
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Il titolo è obbligatorio.");
        if (!await _db.Columns.AnyAsync(c => c.Id == columnId && c.Board.OwnerId == userId))
            return NotFound();

        var lastPosition = await _db.Cards
            .Where(c => c.ColumnId == columnId)
            .MaxAsync(c => (int?)c.Position) ?? -1;

        var card = new Card
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            ColumnId = columnId,
            Position = lastPosition + 1
        };
        _db.Cards.Add(card);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = card.Id }, ToDto(card));
    }

    [HttpPut("cards/{id}")]
    public async Task<IActionResult> Update(int id, UpdateCardDto dto)
    {
        var card = await FindOwnedCard(id);
        if (card is null) return NotFound();
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Il titolo è obbligatorio.");

        card.Title = dto.Title;
        card.Description = dto.Description;
        card.DueDate = dto.DueDate;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("cards/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var card = await FindOwnedCard(id);
        if (card is null) return NotFound();

        _db.Cards.Remove(card);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("cards/{id}/move")]
    public async Task<IActionResult> Move(int id, MoveCardDto dto)
    {
        var card = await FindOwnedCard(id);
        if (card is null) return NotFound();

        var sourceColumnId = card.ColumnId;
        var sourceColumn = await _db.Columns.FindAsync(sourceColumnId);
        var targetColumn = await _db.Columns.FindAsync(dto.ColumnId);

        // La destinazione deve stare nella stessa board (quindi dello stesso utente).
        if (targetColumn is null || targetColumn.BoardId != sourceColumn!.BoardId)
            return BadRequest("Colonna di destinazione non valida.");

        // Card della colonna di destinazione (senza quella spostata), in ordine
        var targetCards = await _db.Cards
            .Where(c => c.ColumnId == dto.ColumnId && c.Id != id)
            .OrderBy(c => c.Position)
            .ToListAsync();

        var index = Math.Clamp(dto.Position, 0, targetCards.Count);
        targetCards.Insert(index, card);
        card.ColumnId = dto.ColumnId;

        for (var i = 0; i < targetCards.Count; i++)
            targetCards[i].Position = i;

        // Se la card cambia colonna, ricompatta le posizioni di quella di origine
        if (sourceColumnId != dto.ColumnId)
        {
            var sourceCards = await _db.Cards
                .Where(c => c.ColumnId == sourceColumnId && c.Id != id)
                .OrderBy(c => c.Position)
                .ToListAsync();

            for (var i = 0; i < sourceCards.Count; i++)
                sourceCards[i].Position = i;
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
