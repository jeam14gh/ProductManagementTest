using System.ComponentModel.DataAnnotations;

namespace ProductManagementTest.DTOs.Products;

public sealed class ProductRequestDto
{
    [Required, StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(500)]
    public string Description { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal Price { get; init; }
}
