using System.ComponentModel.DataAnnotations;

namespace ContosoInventory.Shared.DTOs;

/// <summary>
/// Data transfer object for restocking a product.
/// </summary>
public class RestockProductDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public int Quantity { get; set; }
}
