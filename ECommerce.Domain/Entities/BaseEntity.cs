using System.ComponentModel.DataAnnotations;

namespace ECommerce.Domain.Entities;

public class BaseEntity : IBaseEntity
{
    [Key]
    public long Id { get; set; }
    public long CreatedBy { get; set; }
    public long? ModifiedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
}
