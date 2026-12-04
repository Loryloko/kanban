using System.Security.Claims;
using Kanban.Api.Controllers;
using Kanban.Api.Dtos;
using Kanban.Api.Hubs;
using Kanban.Domain.Entities;
using Kanban.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Kanban.Api.Tests;

public class CardsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly KanbanDbContext _db;
    private readonly int _userId;
    private readonly int _todoId;
    private readonly int _doingId;
    private readonly List<int> _cardIds;   // c1, c2, c3 in "Da fare"; c4 in "In corso"

    public CardsControllerTests()
    {
        // Database SQLite in memoria: vive finché la connessione resta aperta.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<KanbanDbContext>().UseSqlite(_connection).Options;
        _db = new KanbanDbContext(options);
        _db.Database.EnsureCreated();

        var user = new User { Email = "a@test.it", PasswordHash = "x" };
        var board = new Board { Name = "Test", Owner = user };
        var todo = new Column { Title = "Da fare", Position = 0, Board = board };
        var doing = new Column { Title = "In corso", Position = 1, Board = board };
        var cards = new[]
        {
            new Card { Title = "c1", Position = 0, Column = todo },
            new Card { Title = "c2", Position = 1, Column = todo },
            new Card { Title = "c3", Position = 2, Column = todo },
            new Card { Title = "c4", Position = 0, Column = doing },
        };
        _db.Cards.AddRange(cards);
        _db.SaveChanges();

        _userId = user.Id;
        _todoId = todo.Id;
        _doingId = doing.Id;
        _cardIds = cards.Select(c => c.Id).ToList();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private CardsController CreateController(int userId)
    {
        // L'hub è finto: ai test non interessa davvero la notifica.
        var hub = Substitute.For<IHubContext<BoardHub>>();
        var controller = new CardsController(_db, new BoardNotifier(hub));
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId.ToString())], "test");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    private List<int> CardIdsIn(int columnId) =>
        _db.Cards.Where(c => c.ColumnId == columnId)
            .OrderBy(c => c.Position)
            .Select(c => c.Id)
            .ToList();

    [Fact]
    public async Task Move_TraColonne_RinumeraLePosizioniDiEntrambe()
    {
        var controller = CreateController(_userId);

        // sposto c2 in cima a "In corso"
        var result = await controller.Move(_cardIds[1], new MoveCardDto(_doingId, 0));

        Assert.IsType<NoContentResult>(result);
        Assert.Equal([_cardIds[0], _cardIds[2]], CardIdsIn(_todoId));
        Assert.Equal([_cardIds[1], _cardIds[3]], CardIdsIn(_doingId));

        var positions = _db.Cards.Where(c => c.ColumnId == _todoId)
            .OrderBy(c => c.Position).Select(c => c.Position).ToList();
        Assert.Equal([0, 1], positions);
    }

    [Fact]
    public async Task Move_NellaStessaColonna_CambiaOrdine()
    {
        var controller = CreateController(_userId);

        // sposto c1 in fondo a "Da fare"
        await controller.Move(_cardIds[0], new MoveCardDto(_todoId, 2));

        Assert.Equal([_cardIds[1], _cardIds[2], _cardIds[0]], CardIdsIn(_todoId));
    }

    [Fact]
    public async Task Move_DiUnaCardAltrui_RestituisceNotFound()
    {
        var controller = CreateController(_userId + 999);

        var result = await controller.Move(_cardIds[0], new MoveCardDto(_doingId, 0));

        Assert.IsType<NotFoundResult>(result);
    }
}