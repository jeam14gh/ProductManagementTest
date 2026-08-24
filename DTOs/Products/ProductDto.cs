namespace ProductManagementTest.DTOs.Products;

public sealed record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    DateTime CreatedDate);
