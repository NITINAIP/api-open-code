using EnterpriseApi.Application.DTOs;

namespace EnterpriseApi.Application.Interfaces.Services;

/// <summary>
/// Service interface for product business operations.
/// </summary>
public interface IProductService
{
    /// <summary>Gets a product by ID.</summary>
    Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Gets all products.</summary>
    Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Creates a new product.</summary>
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default);

    /// <summary>Updates an existing product.</summary>
    Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default);

    /// <summary>Deletes a product.</summary>
    Task DeleteAsync(int id, CancellationToken ct = default);
}
