using RealEstatePlatform.Domain.Enums;
using RealEstatePlatform.Domain.Entities;
using Xunit;

namespace RealEstatePlatform.Tests;

public class BusinessLogicTests
{
    [Fact]
    public void Property_DefaultStatus_IsPending()
    {
        var property = new Property();
        Assert.Equal(PropertyStatus.Pending, property.Status);
    }

    [Fact]
    public void Lead_DefaultStatus_IsPending()
    {
        var lead = new Lead();
        Assert.Equal(LeadStatus.Pending, lead.Status);
    }

    [Fact]
    public void Booking_DefaultStatus_IsPending()
    {
        var booking = new Booking();
        Assert.Equal(BookingStatus.Pending, booking.Status);
    }

    [Fact]
    public void UserBotState_DefaultState_IsIdle()
    {
        var state = new UserBotState();
        Assert.Equal("Idle", state.State);
    }
}
