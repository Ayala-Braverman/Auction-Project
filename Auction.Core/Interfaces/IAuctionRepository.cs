using Auction.Core.Entities;

namespace Auction.Core.Interfaces
{
    public interface IAuctionRepository
    {
        List<AuctionItem> GetAll();
        AuctionItem GetById(int id);
        void Update(AuctionItem auction);
    }
}