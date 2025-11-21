using PricingService.Api.Controllers;
using PricingService.Application.Service.Price;
using PricingService.Application.Service;
using PricingService.Domain.Entities;
using PricingService.Domain.Rules;
using PricingService.Domain.ValueObjects;

using PricingService.Infrastructure.Repositories;
using PricingService.Application.IService;




var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var gold = new Product(Guid.NewGuid(), "شمش طلای ۱۰ گرمی", basePrice: 10_000_000);

// Inventory 1: فروشگاه آنلاین
var inv1 = new Inventory(id: 1, name: "فروشگاه آنلاین", isSpecialActive: false);
inv1.Items.Add(new InventoryItem(gold.Id));
inv1.Rules.AddRange(new[]
{
    new PricingRule(gold.Id, 1200000, TimeRange.Daily(new(8,0),  new(18,0)), isSpecial:false),
    new PricingRule(gold.Id, 1500000, TimeRange.Daily(new(18,0), new(8,0)),  isSpecial:false),
    new PricingRule(gold.Id, 1600000, range:null, isSpecial:true), // حالت خاص
});




// Inventory 2: دیجی‌کالا
var inv2 = new Inventory(id: 2, name: "دیجی‌کالا", isSpecialActive: false);
inv2.Items.Add(new InventoryItem(gold.Id));
inv2.Rules.AddRange(new[]
{
    new PricingRule(gold.Id, 1150000, TimeRange.Daily(new(7,0),  new(13,0)), isSpecial:false),
    new PricingRule(gold.Id, 1160000, TimeRange.Daily(new(13,0), new(19,0)), isSpecial:false),
    new PricingRule(gold.Id, 1400000, TimeRange.Daily(new(19,0), new(7,0)),  isSpecial:false),
});




builder.Services.AddSingleton<IProductRepository>(_ =>
    new InMemoryProductRepository(new[] { gold }));

builder.Services.AddSingleton<IInventoryRepository>(_ =>
    new InMemoryInventoryRepository(new[] { inv1, inv2 }));

builder.Services.AddScoped<IPricingService, PricingService.Application.Service.Price.PricingService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(); ;


app.MapControllers();



app.Run();
