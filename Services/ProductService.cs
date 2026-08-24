using ProductManagementTest.Common.Results;
using ProductManagementTest.DTOs.Products;
using ProductManagementTest.Models;
using ProductManagementTest.Repositories;

namespace ProductManagementTest.Services;

public sealed class ProductService(IProductRepository repository) : IProductService
{
    public async Task<Result<PagedResultDto<ProductDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, totalItems) = await repository.GetPagedAsync(pageNumber, pageSize, cancellationToken);
        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);

        if (totalPages > 0 && pageNumber > totalPages)
            return Result<PagedResultDto<ProductDto>>.Failure("The requested page does not exist.");

        return Result<PagedResultDto<ProductDto>>.Success(new PagedResultDto<ProductDto>(
            items.Select(Map).ToList(), pageNumber, pageSize, totalItems, totalPages));
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return Result<ProductDto>.Failure("Product id must be greater than zero.");
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null
            ? Result<ProductDto>.Failure("Product not found.")
            : Result<ProductDto>.Success(Map(product));
    }

    public async Task<Result<int>> CreateAsync(ProductRequestDto request, CancellationToken cancellationToken = default)
    {
        var product = new Product { Name = request.Name, Description = request.Description, Price = request.Price };
        var id = await repository.CreateAsync(product, cancellationToken);
        return Result<int>.Success(id);
    }

    public async Task<Result> UpdateAsync(int id, ProductRequestDto request, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return Result.Failure("Product id must be greater than zero.");
        var updated = await repository.UpdateAsync(new Product
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price
        }, cancellationToken);
        return updated ? Result.Success() : Result.Failure("Product not found.");
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return Result.Failure("Product id must be greater than zero.");
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return deleted ? Result.Success() : Result.Failure("Product not found.");
    }

    private static ProductDto Map(Product product) => new(product.Id, product.Name, product.Description, product.Price, product.CreatedDate);
}
