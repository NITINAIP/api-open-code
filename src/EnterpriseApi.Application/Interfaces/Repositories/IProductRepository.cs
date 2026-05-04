using EnterpriseApi.Domain.Entities;

namespace EnterpriseApi.Application.Interfaces.Repositories;

/// <summary>
/// Repository interface for Product entity operations.
/// </summary>
public interface IProductRepository
{
    /// <summary>Gets a product by its primary key.</summary>
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Gets all non-deleted products.</summary>
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Creates a new product and returns its ID.</summary>
    Task<int> CreateAsync(Product product, CancellationToken ct = default);

    /// <summary>Updates an existing product.</summary>
    Task UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>Soft deletes a product.</summary>
    Task DeleteAsync(int id, CancellationToken ct = default);
}
