using Microsoft.AspNetCore.SignalR;

namespace PhanNgocBaoTramRazorPages.Hubs
{
    public class NewsHub : Hub
    {
        /// <summary>
        /// Called by clients to broadcast a news update to all connected clients.
        /// </summary>
        public async Task SendNewsUpdate(string action, string newsTitle, string updatedBy)
        {
            await Clients.All.SendAsync("ReceiveNewsUpdate", action, newsTitle, updatedBy, DateTime.Now.ToString("HH:mm:ss"));
        }

        /// <summary>
        /// Broadcast called from server-side (PageModel) to notify all clients.
        /// </summary>
        public static async Task BroadcastNewsUpdate(IHubContext<NewsHub> hubContext,
            string action, string newsTitle, string updatedBy)
        {
            await hubContext.Clients.All.SendAsync("ReceiveNewsUpdate", action, newsTitle, updatedBy, DateTime.Now.ToString("HH:mm:ss"));
        }
    }
}
