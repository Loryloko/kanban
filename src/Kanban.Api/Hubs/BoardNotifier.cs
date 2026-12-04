using Microsoft.AspNetCore.SignalR;

namespace Kanban.Api.Hubs;

public class BoardNotifier(IHubContext<BoardHub> hub)
{
    public Task Changed(int boardId) =>
        hub.Clients.Group(BoardHub.GroupName(boardId)).SendAsync("BoardChanged");
}