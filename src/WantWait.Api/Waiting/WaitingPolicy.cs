using WantWait.Api.Models;

namespace WantWait.Api.Waiting;

/// <summary>
/// Decides how long an item must wait before a purchase decision, based on its price.
/// </summary>
public sealed class WaitingPolicy(TimeProvider timeProvider)
{
    /// <summary>
    /// Returns the cooling-off period for a given price.
    /// </summary>
    /// <remarks>
    /// Under $20: 1 day. Under $100: 3 days. Under $250: 7 days.
    /// Up to and including $500: 14 days. Over $500: 30 days.
    /// </remarks>
    public static TimeSpan GetWaitPeriod(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        return price switch
        {
            < 20m => TimeSpan.FromDays(1),
            < 100m => TimeSpan.FromDays(3),
            < 250m => TimeSpan.FromDays(7),
            <= 500m => TimeSpan.FromDays(14),
            _ => TimeSpan.FromDays(30),
        };
    }

    /// <summary>
    /// Returns the moment an item with the given price, added now, becomes ready to decide on.
    /// </summary>
    public DateTimeOffset GetReadyAt(decimal price) =>
        timeProvider.GetUtcNow() + GetWaitPeriod(price);

    /// <summary>
    /// True when the item is still pending and its waiting period has ended.
    /// </summary>
    public bool IsReady(WishItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return item.Decision == Decision.Pending && timeProvider.GetUtcNow() >= item.ReadyAt;
    }
}
