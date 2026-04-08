using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using RealEstatePlatform.Bot.Models;
using RealEstatePlatform.Domain.Entities;
using RealEstatePlatform.Domain.Enums;
using RealEstatePlatform.Infrastructure.Data;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace RealEstatePlatform.Bot.Services;

public class BotHandler(ITelegramBotClient botClient, ApplicationDbContext context, ISubscriptionService subscriptionService)
{
    public async Task HandleUpdateAsync(Update update, CancellationToken cancellationToken)
    {
        if (update.CallbackQuery is { } callbackQuery)
        {
            await HandleCallbackQueryAsync(callbackQuery, cancellationToken);
            return;
        }

        if (update.Message is not { } message) return;

        var messageText = message.Text;
        if (messageText == null && message.Photo == null) return;

        var chatId = message.Chat.Id;

        var dbState = await context.UserBotStates.FirstOrDefaultAsync(s => s.TelegramId == chatId);
        if (dbState == null)
        {
            dbState = new UserBotState { TelegramId = chatId, State = "Idle" };
            context.UserBotStates.Add(dbState);
        }

        if (!Enum.TryParse<UserState>(dbState.State, out var currentState))
        {
            currentState = UserState.Idle;
        }

        var draft = string.IsNullOrEmpty(dbState.DraftJson)
            ? new PropertyDraft()
            : JsonSerializer.Deserialize<PropertyDraft>(dbState.DraftJson) ?? new PropertyDraft();

        if (messageText == "/start")
        {
            dbState.State = UserState.Idle.ToString();
            dbState.DraftJson = null;
            await context.SaveChangesAsync();
            await botClient.SendMessage(chatId, "Welcome to Real Estate Platform!\n/add - List property\n/browse - Browse properties\n/subscribe - Buy subscription", cancellationToken: cancellationToken);
            return;
        }

        if (messageText == "/subscribe")
        {
            var markup = new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("Buy 1 Month ($10)", "pay_30") }
            });
            await botClient.SendMessage(chatId, "Choose a subscription plan:", replyMarkup: markup, cancellationToken: cancellationToken);
            return;
        }

        if (messageText == "/add")
        {
            dbState.State = UserState.AddingProperty_City.ToString();
            dbState.DraftJson = JsonSerializer.Serialize(new PropertyDraft());
            await context.SaveChangesAsync();
            await botClient.SendMessage(chatId, "Enter the city:", cancellationToken: cancellationToken);
            return;
        }

        if (messageText == "/browse")
        {
            await BrowsePropertiesAsync(chatId, cancellationToken);
            return;
        }

        switch (currentState)
        {
            case UserState.AddingProperty_City:
                draft.City = messageText;
                dbState.State = UserState.AddingProperty_Type.ToString();
                await botClient.SendMessage(chatId, "Enter the property type (e.g., Apartment, House):", cancellationToken: cancellationToken);
                break;

            case UserState.AddingProperty_Type:
                draft.PropertyType = messageText;
                dbState.State = UserState.AddingProperty_Address.ToString();
                await botClient.SendMessage(chatId, "Enter the address:", cancellationToken: cancellationToken);
                break;

            case UserState.AddingProperty_Address:
                draft.Address = messageText;
                dbState.State = UserState.AddingProperty_Price.ToString();
                await botClient.SendMessage(chatId, "Enter the price:", cancellationToken: cancellationToken);
                break;

            case UserState.AddingProperty_Price:
                if (decimal.TryParse(messageText, out var price))
                {
                    draft.Price = price;
                    dbState.State = UserState.AddingProperty_Description.ToString();
                    await botClient.SendMessage(chatId, "Enter description:", cancellationToken: cancellationToken);
                }
                else
                {
                    await botClient.SendMessage(chatId, "Please enter a valid number for price:", cancellationToken: cancellationToken);
                }
                break;

            case UserState.AddingProperty_Description:
                draft.Description = messageText;
                dbState.State = UserState.AddingProperty_Photos.ToString();
                await botClient.SendMessage(chatId, "Send at least one photo. Send /done when finished.", cancellationToken: cancellationToken);
                break;

            case UserState.AddingProperty_Photos:
                if (message.Photo != null)
                {
                    draft.PhotoFileIds.Add(message.Photo.Last().FileId);
                    await botClient.SendMessage(chatId, $"Photo received. Total: {draft.PhotoFileIds.Count}. Send more or /done.", cancellationToken: cancellationToken);
                }
                else if (messageText == "/done")
                {
                    if (draft.PhotoFileIds.Count == 0)
                    {
                        await botClient.SendMessage(chatId, "Please send at least one photo.", cancellationToken: cancellationToken);
                    }
                    else
                    {
                        dbState.State = UserState.AddingProperty_Phone.ToString();
                        await botClient.SendMessage(chatId, "Enter your phone number:", cancellationToken: cancellationToken);
                    }
                }
                break;

            case UserState.AddingProperty_Phone:
                if (Regex.IsMatch(messageText ?? "", @"^\+?[\d\s-]{10,}$"))
                {
                    draft.Phone = messageText;
                    dbState.State = UserState.AddingProperty_Email.ToString();
                    await botClient.SendMessage(chatId, "Enter your email:", cancellationToken: cancellationToken);
                }
                else
                {
                    await botClient.SendMessage(chatId, "Invalid phone format. Try again:", cancellationToken: cancellationToken);
                }
                break;

            case UserState.AddingProperty_Email:
                if (Regex.IsMatch(messageText ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    draft.Email = messageText;
                    dbState.State = UserState.AddingProperty_OwnerName.ToString();
                    await botClient.SendMessage(chatId, "Enter your Full Name:", cancellationToken: cancellationToken);
                }
                else
                {
                    await botClient.SendMessage(chatId, "Invalid email format. Try again:", cancellationToken: cancellationToken);
                }
                break;

            case UserState.AddingProperty_OwnerName:
                draft.OwnerName = messageText;
                dbState.State = UserState.AddingProperty_ConfirmConsent.ToString();
                var markup = new ReplyKeyboardMarkup(new[]
                {
                    new KeyboardButton[] { "✅ Согласен", "❌ Отмена" }
                }) { ResizeKeyboard = true, OneTimeKeyboard = true };
                await botClient.SendMessage(chatId, "Вы соглашаетесь на передачу ваших контактных данных потенциальным арендаторам/покупателям", replyMarkup: markup, cancellationToken: cancellationToken);
                break;

            case UserState.AddingProperty_ConfirmConsent:
                if (messageText == "✅ Согласен")
                {
                    await SavePropertyAsync(chatId, draft);
                    dbState.State = UserState.Idle.ToString();
                    dbState.DraftJson = null;
                    await botClient.SendMessage(chatId, "Property submitted! Status: Pending moderation.", replyMarkup: new ReplyKeyboardRemove(), cancellationToken: cancellationToken);
                }
                else
                {
                    dbState.State = UserState.Idle.ToString();
                    dbState.DraftJson = null;
                    await botClient.SendMessage(chatId, "Submission cancelled.", replyMarkup: new ReplyKeyboardRemove(), cancellationToken: cancellationToken);
                }
                break;
        }

        dbState.DraftJson = JsonSerializer.Serialize(draft);
        await context.SaveChangesAsync();
    }

    private async Task BrowsePropertiesAsync(long chatId, CancellationToken cancellationToken)
    {
        var properties = await context.Properties
            .Include(p => p.Photos)
            .Where(p => p.Status == PropertyStatus.Approved || p.Status == PropertyStatus.Active)
            .ToListAsync();

        if (properties.Count == 0)
        {
            await botClient.SendMessage(chatId, "No properties available at the moment.", cancellationToken: cancellationToken);
            return;
        }

        var isSubscribed = await subscriptionService.HasActiveSubscriptionAsync(chatId);

        foreach (var prop in properties)
        {
            var text = new StringBuilder();
            text.AppendLine($"📍 City: {prop.City}");
            text.AppendLine($"🏠 Type: {prop.PropertyType}");
            text.AppendLine($"💰 Price: {prop.Price:C}");
            text.AppendLine($"📝 Description: {prop.Description}");

            if (!isSubscribed)
            {
                text.AppendLine("\n⚠️ Subscription required to see contact details.");
            }
            else
            {
                text.AppendLine("\n--- Request contact to see full details ---");
            }

            var buttons = new List<InlineKeyboardButton[]>();
            if (isSubscribed)
            {
                buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("📩 Запросить контакт", $"lead_{prop.Id}") });
                buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("📅 Забронировать", $"book_{prop.Id}") });
            }
            else
            {
                buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("💎 Buy Subscription", "pay_30") });
            }

            var inlineKeyboard = new InlineKeyboardMarkup(buttons);

            if (prop.Photos.Any())
            {
                await botClient.SendPhoto(chatId, InputFile.FromFileId(prop.Photos.First().Url), caption: text.ToString(), replyMarkup: inlineKeyboard, cancellationToken: cancellationToken);
            }
            else
            {
                await botClient.SendMessage(chatId, text.ToString(), replyMarkup: inlineKeyboard, cancellationToken: cancellationToken);
            }
        }
    }

    private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery, CancellationToken cancellationToken)
    {
        if (callbackQuery.Data == null) return;
        var chatId = callbackQuery.Message!.Chat.Id;

        if (callbackQuery.Data.StartsWith("pay_"))
        {
            var days = int.Parse(callbackQuery.Data.Split('_')[1]);
            await subscriptionService.GrantSubscriptionAsync(chatId, days);
            await botClient.AnswerCallbackQuery(callbackQuery.Id, "Subscription activated!", cancellationToken: cancellationToken);
            await botClient.SendMessage(chatId, $"🎉 Thank you! Your subscription for {days} days has been activated. You can now browse properties and request contacts.", cancellationToken: cancellationToken);
        }
        else if (callbackQuery.Data.StartsWith("lead_"))
        {
            if (!await subscriptionService.HasActiveSubscriptionAsync(chatId))
            {
                await botClient.AnswerCallbackQuery(callbackQuery.Id, "Subscription required!", cancellationToken: cancellationToken);
                await botClient.SendMessage(chatId, "You need an active subscription to request contacts.", cancellationToken: cancellationToken);
                return;
            }

            var propId = int.Parse(callbackQuery.Data.Split('_')[1]);
            var lead = new Lead { PropertyId = propId, TelegramUserId = chatId, Status = LeadStatus.Pending };
            context.Leads.Add(lead);
            await context.SaveChangesAsync();
            await botClient.AnswerCallbackQuery(callbackQuery.Id, "Request sent to admin.", cancellationToken: cancellationToken);
            await botClient.SendMessage(chatId, "Your request for contact details has been sent to the admin.", cancellationToken: cancellationToken);
        }
        else if (callbackQuery.Data.StartsWith("book_"))
        {
            if (!await subscriptionService.HasActiveSubscriptionAsync(chatId))
            {
                await botClient.AnswerCallbackQuery(callbackQuery.Id, "Subscription required!", cancellationToken: cancellationToken);
                return;
            }

            var propId = int.Parse(callbackQuery.Data.Split('_')[1]);

            var prop = await context.Properties.FindAsync(propId);
            if (prop?.Status == PropertyStatus.Booked)
            {
                await botClient.AnswerCallbackQuery(callbackQuery.Id, "Already booked.", cancellationToken: cancellationToken);
                return;
            }

            var booking = new Booking { PropertyId = propId, TelegramUserId = chatId, Status = BookingStatus.Pending };
            context.Bookings.Add(booking);
            await context.SaveChangesAsync();
            await botClient.AnswerCallbackQuery(callbackQuery.Id, "Booking request sent.", cancellationToken: cancellationToken);
            await botClient.SendMessage(chatId, "Your booking request has been sent to the admin.", cancellationToken: cancellationToken);
        }
    }

    private async Task SavePropertyAsync(long telegramId, PropertyDraft draft)
    {
        var property = new RealEstatePlatform.Domain.Entities.Property
        {
            City = draft.City!,
            PropertyType = draft.PropertyType!,
            Address = draft.Address!,
            Price = draft.Price,
            Description = draft.Description!,
            Phone = draft.Phone!,
            Email = draft.Email!,
            OwnerName = draft.OwnerName!,
            Status = PropertyStatus.Pending,
            Photos = draft.PhotoFileIds.Select(id => new Photo { Url = id }).ToList()
        };

        context.Properties.Add(property);
        await context.SaveChangesAsync();
    }
}
