namespace EnterpriseApi.Application.DTOs;

/// <summary>
/// Request DTO for updating a product.
/// </summary>
public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
}
