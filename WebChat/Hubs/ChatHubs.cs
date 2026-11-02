using Microsoft.AspNetCore.SignalR;

namespace WebChat.Hubs
{
    public class ChatHub : Hub
    {
        // Название метода "Send" должно точно совпадать с тем, что вызывается на клиенте
        public async Task Send(string message)
        {
            // Эта строка рассылает полученное сообщение ВСЕМ подключенным клиентам (включая отправителя)
            await this.Clients.All.SendAsync("SendMessage", message);
        }
    }
}