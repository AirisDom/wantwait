namespace WantWait.Api.Models;

public class WishItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Category { get; set; } = string.Empty;

    public DateTimeOffset AddedAt { get; set; }

    public DateTimeOffset ReadyAt { get; set; }

    public Decision Decision { get; set; } = Decision.Pending;

    public DateTimeOffset? DecidedAt { get; set; }
}
