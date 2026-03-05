using Microsoft.AspNetCore.Identity;

namespace ECommerce.Domain.Entities;

public class Role : IdentityRole<long>, IBaseEntity
{
    public string? Description { get; set; }

    public long CreatedBy { get; set; }
    public long? ModifiedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = [];
    public virtual ICollection<UserRole> UserRoles { get; set; } = [];
}
