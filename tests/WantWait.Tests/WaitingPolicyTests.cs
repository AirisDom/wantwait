using Microsoft.Extensions.Time.Testing;
using WantWait.Api.Models;
using WantWait.Api.Waiting;

namespace WantWait.Tests;

public class WaitingPolicyTests
{
    private static readonly DateTimeOffset Start = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeTimeProvider _fakeTime = new(Start);
    private readonly WaitingPolicy _policy;

    public WaitingPolicyTests()
    {
        _policy = new WaitingPolicy(_fakeTime);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(19.99, 1)]
    [InlineData(20, 3)]
    [InlineData(99.99, 3)]
    [InlineData(100, 7)]
    [InlineData(249.99, 7)]
    [InlineData(250, 14)]
    [InlineData(500, 14)]
    [InlineData(500.01, 30)]
    public void GetWaitPeriod_ReturnsTierForPrice(double price, int expectedDays)
    {
        var wait = WaitingPolicy.GetWaitPeriod((decimal)price);

        Assert.Equal(TimeSpan.FromDays(expectedDays), wait);
    }

    [Fact]
    public void GetWaitPeriod_NegativePrice_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WaitingPolicy.GetWaitPeriod(-0.01m));
    }

    [Fact]
    public void GetReadyAt_AddsWaitPeriodToCurrentTime()
    {
        var readyAt = _policy.GetReadyAt(50m);

        Assert.Equal(_fakeTime.GetUtcNow() + TimeSpan.FromDays(3), readyAt);
        Assert.Equal(Start.AddDays(3), readyAt);
    }

    [Fact]
    public void IsReady_FalseBeforeWaitEnds_TrueAfterWaitEnds()
    {
        var item = CreateItem(50m);

        Assert.False(_policy.IsReady(item));

        _fakeTime.Advance(TimeSpan.FromDays(3));

        Assert.True(_policy.IsReady(item));
    }

    [Fact]
    public void IsReady_FalseOneSecondBeforeWaitEnds()
    {
        var item = CreateItem(50m);

        _fakeTime.Advance(TimeSpan.FromDays(3) - TimeSpan.FromSeconds(1));

        Assert.False(_policy.IsReady(item));
    }

    [Fact]
    public void IsReady_SkippedItem_IsNeverReady()
    {
        var item = CreateItem(50m);
        item.Decision = Decision.Skipped;

        Assert.False(_policy.IsReady(item));

        _fakeTime.Advance(TimeSpan.FromDays(365));

        Assert.False(_policy.IsReady(item));
    }

    private WishItem CreateItem(decimal price) => new()
    {
        Name = "Headphones",
        Price = price,
        Category = "Electronics",
        AddedAt = _fakeTime.GetUtcNow(),
        ReadyAt = _policy.GetReadyAt(price),
    };
}
