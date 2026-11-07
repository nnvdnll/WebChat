using Microsoft.AspNetCore.SignalR;

namespace WebChat.Hubs;

public class ChatHub : Hub
{
    public async Task Send(string message)
    {
        var model = new
        {
            id = Guid.NewGuid().ToString(),
            date = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
            user = Context.User?.Identity?.Name ?? "Аноним",
            message = message
        };

        await Clients.All.SendAsync("SendMessage", model);
    }

    public async Task Remove(string id)
    {
        // Проверяем, что запрос действительно от администратора (по ролям)
        if (Context.User?.IsInRole("admin") == true)
        {
            await Clients.All.SendAsync("RemoveMessage", id);
        }
    }
}