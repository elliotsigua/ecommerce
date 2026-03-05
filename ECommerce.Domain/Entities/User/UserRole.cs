using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class UserRole : IdentityUserRole<long>, IBaseEntity
{
    [Key]
    public long Id { get; set; }
    public long CreatedBy { get; set; }
    public long? ModifiedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual Role Role { get; set; } = null!;
}
