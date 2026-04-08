using RealEstatePlatform.Bot;
using RealEstatePlatform.Bot.Services;
using RealEstatePlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=realestate.db"));

builder.Services.AddSingleton<ITelegramBotClient>(sp =>
    new TelegramBotClient(builder.Configuration["BotToken"] ?? "YOUR_TEST_TOKEN"));

builder.Services.AddScoped<BotHandler>();
builder.Services.AddScoped<IBotNotificationService, BotNotificationService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
