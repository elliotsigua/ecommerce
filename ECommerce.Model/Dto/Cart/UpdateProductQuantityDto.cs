using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Dto;

public record UpdateProductQuantityDto(
    [Required, Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    int Quantity
);
