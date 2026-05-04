using EnterpriseApi.Application.DTOs;
using EnterpriseApi.Application.Validators;
using FluentAssertions;

namespace EnterpriseApi.Tests.Validators;

public class CreateProductRequestValidatorTests
{
    private readonly CreateProductRequestValidator _validator = new();

    [Fact]
    public void Validate_WhenValidRequest_ReturnsValid()
    {
        var request = new CreateProductRequest { Name = "Valid Product", Price = 10.0m, Description = "Test" };

        var result = _validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenNameIsEmpty_ReturnsInvalid()
    {
        var request = new CreateProductRequest { Name = "", Price = 10.0m, Description = "Test" };

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_WhenPriceIsZero_ReturnsInvalid()
    {
        var request = new CreateProductRequest { Name = "Test", Price = 0, Description = "Test" };

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Price");
    }

    [Fact]
    public void Validate_WhenPriceIsNegative_ReturnsInvalid()
    {
        var request = new CreateProductRequest { Name = "Test", Price = -5.0m, Description = "Test" };

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Price");
    }

    [Fact]
    public void Validate_WhenNameExceedsMaxLength_ReturnsInvalid()
    {
        var request = new CreateProductRequest { Name = new string('A', 201), Price = 10.0m, Description = "Test" };

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }
}
