namespace AuthCheck.Domain.Entities;

public class QrLoginSession
{
    public Guid Id { get; set; }
    public string Token { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public bool IsConsumed { get; set; }
    public string? ConsumedByIp { get; set; }
    public string? ConsumedUserAgent { get; set; }
    public DateTime CreatedAt { get; set; }
    public ApplicationUser User { get; set; } = default!;
}
