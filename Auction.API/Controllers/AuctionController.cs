using Auction.API.Hubs;
using Auction.Core.DTOs;
using Auction.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Auction.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionController : ControllerBase
    {
        private readonly IAuctionService _service;

        private readonly IHubContext<AuctionHub> _hub;
        public AuctionController(IAuctionService service, IHubContext<AuctionHub> hub)
        {
            _service = service;
            _hub = hub;
        }

        [HttpPost("{id}/bid")]
        public async Task<IActionResult> PlaceBid(int id, [FromBody] BidDto bid)
        {
            var success = _service.PlaceBid(id, bid.Amount, bid.ClientId, bid.Version);

            if (!success)
                return BadRequest("Bid failed");

            var updatedAuction = _service.GetById(id);

            await _hub.Clients.Group($"Auction_{id}")
    .SendAsync("BidPlaced", new
    {
        id = updatedAuction.Id,
        currentPrice = updatedAuction.CurrentPrice,
        status = updatedAuction.Status,
        version = updatedAuction.Version
    });

            await _hub.Clients.Group("Auctions_List")
                .SendAsync("AuctionUpdated", new
                {
                    id = updatedAuction.Id,
                    currentPrice = updatedAuction.CurrentPrice,
                    status = updatedAuction.Status,
                    version = updatedAuction.Version
                });

            return Ok();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var auctions = _service.GetAll();
            return Ok(auctions);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var auction = _service.GetById(id);

            if (auction == null)
                return NotFound();

            return Ok(auction);
        }
    }
}