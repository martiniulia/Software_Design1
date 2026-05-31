using Microsoft.AspNetCore.SignalR;

namespace FlowerShop.Hubs;

public class ChatHub : Hub
{
    public async Task SendMessage(string message)
    {
        var httpContext = Context.GetHttpContext();
        var email = httpContext?.Session.GetString("UserEmail");

        if (string.IsNullOrEmpty(email))
        {
            throw new HubException("Unauthorized");
        }

        var timestamp = DateTime.UtcNow.ToString("o");
        await Clients.All.SendAsync("ReceiveMessage", email, message, timestamp);
    }
}
