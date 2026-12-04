using Kanban.Api.Auth;
using Kanban.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Api.Hubs;

[Authorize]
public class BoardHub(KanbanDbContext db) : Hub
{
    public static string GroupName(int boardId) => $"board-{boardId}";

    public async Task JoinBoard(int boardId)
    {
        var userId = Context.User!.GetUserId();
        var owns = await db.Boards.AnyAsync(b => b.Id == boardId && b.OwnerId == userId);
        if (!owns) throw new HubException("Board non trovata");
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(boardId));
    }

    public Task LeaveBoard(int boardId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(boardId));
}