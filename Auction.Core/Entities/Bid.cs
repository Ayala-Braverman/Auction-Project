using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auction.Core.Entities
{
    public class Bid
    {
        public int Id { get; set; }

        public int AuctionId { get; set; }

        public decimal Amount { get; set; }

        public DateTime Time { get; set; }

        public string ClientId { get; set; }
    }
}