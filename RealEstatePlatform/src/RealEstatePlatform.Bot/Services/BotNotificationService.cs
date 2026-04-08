using Telegram.Bot;

namespace RealEstatePlatform.Bot.Services;

public interface IBotNotificationService
{
    Task NotifyLeadApprovedAsync(long chatId, int propertyId);
    Task NotifyBookingConfirmedAsync(long chatId, int propertyId);
}

public class BotNotificationService(ITelegramBotClient botClient, IServiceProvider serviceProvider) : IBotNotificationService
{
    public async Task NotifyLeadApprovedAsync(long chatId, int propertyId)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RealEstatePlatform.Infrastructure.Data.ApplicationDbContext>();
        var prop = await context.Properties.FindAsync(propertyId);

        if (prop != null)
        {
            var message = $"✅ Your request for contact details has been approved!\n\n" +
                          $"📍 Address: {prop.Address}\n" +
                          $"📞 Phone: {prop.Phone}\n" +
                          $"✉️ Email: {prop.Email}\n" +
                          $"👤 Owner: {prop.OwnerName}";
            await botClient.SendMessage(chatId, message);
        }
    }

    public async Task NotifyBookingConfirmedAsync(long chatId, int propertyId)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RealEstatePlatform.Infrastructure.Data.ApplicationDbContext>();
        var prop = await context.Properties.FindAsync(propertyId);

        if (prop != null)
        {
            var message = $"📅 Your booking for the property at {prop.Address} has been confirmed!";
            await botClient.SendMessage(chatId, message);
        }
    }
}
