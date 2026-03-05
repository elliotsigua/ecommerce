using Microsoft.AspNetCore.Identity;

namespace ECommerce.Domain.Entities;

public class User : IdentityUser<long>, IBaseEntity
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsActive { get; set; }

    public long CreatedBy { get; set; }
    public long? ModifiedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public virtual Cart? Cart { get; set; }
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public virtual ICollection<UserRole> UserRoles { get; set; } = [];
}
