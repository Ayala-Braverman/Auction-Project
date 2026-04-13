using Auction.Core.Entities;

namespace Auction.Core.Interfaces
{
    public interface IAuctionService
    {
        List<AuctionItem> GetAll();

        AuctionItem GetById(int id);

        bool PlaceBid(int auctionId, decimal amount, string clientId, byte[] version);
    }
}