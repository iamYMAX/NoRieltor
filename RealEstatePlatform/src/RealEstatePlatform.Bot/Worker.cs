using RealEstatePlatform.Bot.Services;
using RealEstatePlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot;
using Telegram.Bot.Polling;

namespace RealEstatePlatform.Bot;

public class Worker(ILogger<Worker> logger, IServiceProvider serviceProvider, IConfiguration configuration) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var token = configuration["BotToken"];
        if (string.IsNullOrEmpty(token))
        {
            logger.LogError("BotToken is missing in configuration.");
            return;
        }

        var botClient = new TelegramBotClient(token);

        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = [] // receive all update types
        };

        botClient.StartReceiving(
            updateHandler: async (client, update, ct) => {
                using var scope = serviceProvider.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<BotHandler>();
                await handler.HandleUpdateAsync(update, ct);
            },
            errorHandler: (client, ex, ct) => {
                logger.LogError(ex, "Error during bot polling");
                return Task.CompletedTask;
            },
            receiverOptions: receiverOptions,
            cancellationToken: stoppingToken
        );

        logger.LogInformation("Bot started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }
}
