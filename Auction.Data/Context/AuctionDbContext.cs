using Auction.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Auction.Data.Context
{
    public class AuctionDbContext : DbContext
    {
        public AuctionDbContext(DbContextOptions<AuctionDbContext> options)
            : base(options)
        {
        }

        public DbSet<AuctionItem> Auctions { get; set; }

        public DbSet<Bid> Bids { get; set; }
    }
}