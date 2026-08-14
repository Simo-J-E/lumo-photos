using LumoPhotos.Api.Models;

namespace LumoPhotos.Api.Tests;

public sealed class BookingRulesTests
{
    [Fact]
    public void Deposit_and_balance_equal_total()
    {
        const int totalCents = 149_000;
        var deposit = (int)Math.Round(totalCents * .30m, MidpointRounding.AwayFromZero);
        var balance = totalCents - deposit;
        Assert.Equal(44_700, deposit);
        Assert.Equal(totalCents, deposit + balance);
    }

    [Theory]
    [InlineData(BookingStatus.Confirmed)]
    [InlineData(BookingStatus.Completed)]
    public void Paid_booking_states_are_explicit(BookingStatus status) => Assert.True(Enum.IsDefined(status));
}

