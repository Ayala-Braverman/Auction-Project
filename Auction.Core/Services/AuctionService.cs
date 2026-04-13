using Auction.Core.Entities;
using Auction.Core.Interfaces;

namespace Auction.Core.Services
{
    public class AuctionService : IAuctionService
    {
        private readonly IAuctionRepository _repository;

        public AuctionService(IAuctionRepository repository)
        {
            _repository = repository;
        }

        public List<AuctionItem> GetAll()
        {
            return _repository.GetAll();
        }

        public AuctionItem GetById(int id)
        {
            return _repository.GetById(id);
        }

        public bool PlaceBid(int auctionId, decimal amount, string clientId, byte[] version)
        {
            var auction = _repository.GetById(auctionId);

            if (auction == null)
                return false;

            if (auction.Status != AuctionStatus.Active)
                return false;

            if (amount <= auction.CurrentPrice)
                return false;

            if (!auction.Version.SequenceEqual(version))
            {
                var updatedAuction = _repository.GetById(auctionId);

                if (updatedAuction == null)
                    return false;

                if (updatedAuction.Status != AuctionStatus.Active)
                    return false;

                if (amount <= updatedAuction.CurrentPrice)
                    return false;

                auction = updatedAuction;
            }

            auction.CurrentPrice = amount;
            auction.Version = Guid.NewGuid().ToByteArray();

            try
            {
                _repository.Update(auction);
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}