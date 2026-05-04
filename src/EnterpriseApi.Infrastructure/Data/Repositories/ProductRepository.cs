using System.Data;
using Dapper;
using EnterpriseApi.Application.Interfaces.Repositories;
using EnterpriseApi.Domain.Entities;

namespace EnterpriseApi.Infrastructure.Data.Repositories;

/// <summary>
/// Dapper-based repository for Product entity operations.
/// </summary>
public class ProductRepository(IDbConnection connection, IDbTransaction? transaction) : IProductRepository
{
    /// <summary>Gets a product by its primary key.</summary>
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM Products WHERE Id = @id AND IsDeleted = 0";
        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { id }, transaction);
    }

    /// <summary>Gets all non-deleted products.</summary>
    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM Products WHERE IsDeleted = 0 ORDER BY CreatedAt DESC";
        return await connection.QueryAsync<Product>(sql, transaction: transaction);
    }

    /// <summary>Creates a new product and returns its ID.</summary>
    public async Task<int> CreateAsync(Product product, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO Products (Name, Price, Description, Status, CreatedAt, UpdatedAt, IsDeleted)
            VALUES (@Name, @Price, @Description, @Status, @CreatedAt, @UpdatedAt, @IsDeleted);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.ExecuteScalarAsync<int>(sql, product, transaction);
    }

    /// <summary>Updates an existing product.</summary>
    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE Products
            SET Name = @Name, Price = @Price, Description = @Description, Status = @Status, UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND IsDeleted = 0";

        await connection.ExecuteAsync(sql, product, transaction);
    }

    /// <summary>Soft deletes a product.</summary>
    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE Products SET IsDeleted = 1, UpdatedAt = @UpdatedAt WHERE Id = @id";
        await connection.ExecuteAsync(sql, new { id, UpdatedAt = DateTime.UtcNow }, transaction);
    }
}
