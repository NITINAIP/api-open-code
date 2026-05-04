using EnterpriseApi.Application.Common;
using EnterpriseApi.Application.DTOs;
using EnterpriseApi.Application.Interfaces;
using EnterpriseApi.Application.Interfaces.Services;
using EnterpriseApi.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace EnterpriseApi.Application.Services;

/// <summary>
/// Business logic implementation for product operations.
/// </summary>
public class ProductService(IUnitOfWork uow, IValidator<CreateProductRequest> createValidator, IValidator<UpdateProductRequest> updateValidator, ILogger<ProductService> logger) : IProductService
{
    /// <summary>Gets a product by ID.</summary>
    public async Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = await uow.Products.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Product with ID {id} not found");

        return product.ToResponse();
    }

    /// <summary>Gets all products.</summary>
    public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var products = await uow.Products.GetAllAsync(ct);
        return products.Select(p => p.ToResponse());
    }

    /// <summary>Creates a product atomically.</summary>
    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        await ValidationHelper.ValidateAsync(createValidator, request, ct);

        await uow.BeginTransactionAsync();
        try
        {
            var product = request.ToEntity();
            var id = await uow.Products.CreateAsync(product, ct);
            await uow.CommitAsync();
            logger.LogInformation("Product {Id} created", id);
            product.Id = id;
            return product.ToResponse();
        }
        catch
        {
            await uow.RollbackAsync();
            throw;
        }
    }

    /// <summary>Updates an existing product atomically.</summary>
    public async Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
    {
        await ValidationHelper.ValidateAsync(updateValidator, request, ct);

        var product = await uow.Products.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Product with ID {id} not found");

        await uow.BeginTransactionAsync();
        try
        {
            product.Name = request.Name;
            product.Price = request.Price;
            product.Description = request.Description;
            product.UpdatedAt = DateTime.UtcNow;

            await uow.Products.UpdateAsync(product, ct);
            await uow.CommitAsync();
            logger.LogInformation("Product {Id} updated", id);
            return product.ToResponse();
        }
        catch
        {
            await uow.RollbackAsync();
            throw;
        }
    }

    /// <summary>Deletes a product atomically.</summary>
    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await uow.Products.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Product with ID {id} not found");

        await uow.BeginTransactionAsync();
        try
        {
            await uow.Products.DeleteAsync(id, ct);
            await uow.CommitAsync();
            logger.LogInformation("Product {Id} deleted", id);
        }
        catch
        {
            await uow.RollbackAsync();
            throw;
        }
    }
}
