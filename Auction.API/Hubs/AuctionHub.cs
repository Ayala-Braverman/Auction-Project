using Microsoft.AspNetCore.SignalR;

namespace Auction.API.Hubs
{
    public class AuctionHub : Hub
    {
        public async Task JoinAuction(int auctionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Auction_{auctionId}");
        }

        public async Task JoinList()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "Auctions_List");
        }
    }
}