using Auction.API.Hubs;
using Auction.API.Services;
using Auction.Core.Entities;
using Auction.Core.Interfaces;
using Auction.Core.Services;
using Auction.Data.Context;
using Auction.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AuctionDbContext>(options =>
    options.UseSqlite("Data Source=auction.db"));

builder.Services.AddScoped<IAuctionRepository, AuctionRepository>();
builder.Services.AddScoped<IAuctionService, AuctionService>();
builder.Services.AddSignalR();
builder.Services.AddHostedService<AuctionBackgroundService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

var app = builder.Build();

app.UseCors("AllowAngular");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Auction.Data.Context.AuctionDbContext>();
    db.Database.EnsureCreated();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Auction.Data.Context.AuctionDbContext>();

    db.Database.EnsureCreated();

    // ?? כדי שלא יוסיף כל פעם
    if (db.Auctions.Any())
    {
        db.Auctions.AddRange(
            new AuctionItem
            {
                Title = "Laptop",
                CurrentPrice = 500,
                EndTime = DateTime.Now.AddMinutes(2),
                Status = AuctionStatus.Active,
                Version = Guid.NewGuid().ToByteArray()
            },
            new AuctionItem
            {
                Title = "Phone",
                CurrentPrice = 300,
                EndTime = DateTime.Now.AddMinutes(4),
                Status = AuctionStatus.Active,
                Version = Guid.NewGuid().ToByteArray()
            }
        );

        db.SaveChanges();
    }
}

app.MapHub<AuctionHub>("/auctionHub");

app.Run();
