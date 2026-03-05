namespace ECommerce.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public long UserId { get; set; }
    public string Token { get; set; } = null!;
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }

    public virtual User User { get; set; } = null!;
}
