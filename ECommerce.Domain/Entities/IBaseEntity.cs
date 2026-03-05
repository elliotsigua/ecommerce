namespace ECommerce.Domain.Entities;

public interface IBaseEntity
{
    long Id { get; set; }
    long CreatedBy { get; set; }
    long? ModifiedBy { get; set; }
    DateTime CreatedOn { get; set; }
    DateTime? ModifiedOn { get; set; }
}
