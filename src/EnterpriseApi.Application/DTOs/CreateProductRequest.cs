namespace EnterpriseApi.Application.DTOs;

/// <summary>
/// Request DTO for creating a product.
/// </summary>
public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
}
