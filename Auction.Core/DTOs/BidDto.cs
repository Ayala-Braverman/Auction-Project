using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auction.Core.DTOs
{
    public class BidDto
    {
        public decimal Amount { get; set; }

        public string ClientId { get; set; }

        public byte[] Version { get; set; }
    }
}