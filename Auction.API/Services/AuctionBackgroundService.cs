using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Auction.Data.Context;
using Microsoft.EntityFrameworkCore;
using Auction.Core.Entities;
using Microsoft.AspNetCore.SignalR;
using Auction.API.Hubs;

namespace Auction.API.Services
{
    public class AuctionBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public AuctionBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("🔥 BackgroundService STARTED");

            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AuctionDbContext>();
                    var hub = scope.ServiceProvider.GetRequiredService<IHubContext<AuctionHub>>();

                    var now = DateTime.Now;

                    // 🔍 מציאת מכירות שהסתיימו
                    var auctions = await db.Auctions
                    .Where(a => a.EndTime < now && a.Status != AuctionStatus.Closed)
                    .ToListAsync();

                    Console.WriteLine($"Found {auctions.Count} auctions to close");
                    foreach (var a in db.Auctions)
                    {
                        Console.WriteLine($"ID: {a.Id}, Status: {a.Status}, End: {a.EndTime}");
                    }

                    if (auctions.Any())
                    {
                        foreach (var auction in auctions)
                        {
                            // 🔄 עדכון סטטוס
                            auction.Status = AuctionStatus.Closed;
                            auction.Version = Guid.NewGuid().ToByteArray();
                        }

                        // 💾 שמירה
                        await db.SaveChangesAsync();

                        // 📡 שליחה ל־SignalR
                        foreach (var auction in auctions)
                        {
                            Console.WriteLine($"📡 Sending update for auction {auction.Id}");

                            // 📋 עדכון לרשימה
                            await hub.Clients.Group("Auctions_List")
                                .SendAsync("AuctionUpdated", new
                                {
                                    id = auction.Id,
                                    currentPrice = auction.CurrentPrice,
                                    status = auction.Status,
                                    version = auction.Version
                                });

                            // 📄 עדכון למסך פרטים
                            await hub.Clients.Group($"Auction_{auction.Id}")
                                .SendAsync("BidPlaced", new
                                {
                                    id = auction.Id,
                                    currentPrice = auction.CurrentPrice,
                                    status = auction.Status,
                                    version = auction.Version
                                });
                        }
                    }
                }
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}