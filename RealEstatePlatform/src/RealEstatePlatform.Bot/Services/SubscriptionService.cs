using RealEstatePlatform.Domain.Entities;
using RealEstatePlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace RealEstatePlatform.Bot.Services;

public interface ISubscriptionService
{
    Task<bool> HasActiveSubscriptionAsync(long telegramId);
    Task GrantSubscriptionAsync(long telegramId, int days);
}

public class SubscriptionService(IServiceProvider serviceProvider) : ISubscriptionService
{
    public async Task<bool> HasActiveSubscriptionAsync(long telegramId)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var user = await context.TelegramUsers.FirstOrDefaultAsync(u => u.TelegramId == telegramId);
        return user != null && user.SubscriptionUntil > DateTime.UtcNow;
    }

    public async Task GrantSubscriptionAsync(long telegramId, int days)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var user = await context.TelegramUsers.FirstOrDefaultAsync(u => u.TelegramId == telegramId);
        if (user == null)
        {
            user = new TelegramUser { TelegramId = telegramId };
            context.TelegramUsers.Add(user);
        }

        var start = user.SubscriptionUntil > DateTime.UtcNow ? user.SubscriptionUntil.Value : DateTime.UtcNow;
        user.SubscriptionUntil = start.AddDays(days);

        await context.SaveChangesAsync();
    }
}
