using ProductManagementTest.Common.Results;
using ProductManagementTest.DTOs.Products;

namespace ProductManagementTest.Services;

public interface IProductService
{
    Task<Result<PagedResultDto<ProductDto>>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> CreateAsync(ProductRequestDto request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int id, ProductRequestDto request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
