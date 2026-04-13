using Auction.Core.Entities;
using Auction.Core.Interfaces;
using Auction.Data.Context;

namespace Auction.Data.Repositories
{
    public class AuctionRepository : IAuctionRepository
    {
        private readonly AuctionDbContext _context;

        public AuctionRepository(AuctionDbContext context)
        {
            _context = context;
        }

        public List<AuctionItem> GetAll()
        {
            return _context.Auctions.ToList();
        }

        public AuctionItem GetById(int id)
        {
            return _context.Auctions.FirstOrDefault(a => a.Id == id);
        }

        public void Update(AuctionItem auction)
        {
            _context.Auctions.Update(auction);
            _context.SaveChanges();
        }
    }
}