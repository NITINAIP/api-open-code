using EnterpriseApi.Application.DTOs;
using EnterpriseApi.Application.Interfaces;
using EnterpriseApi.Application.Interfaces.Repositories;
using EnterpriseApi.Application.Interfaces.Services;
using EnterpriseApi.Application.Services;
using EnterpriseApi.Domain.Entities;
using EnterpriseApi.Domain.Enums;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;

namespace EnterpriseApi.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly Mock<IValidator<CreateProductRequest>> _mockCreateValidator;
    private readonly Mock<IValidator<UpdateProductRequest>> _mockUpdateValidator;
    private readonly Mock<ILogger<ProductService>> _mockLogger;
    private readonly IProductService _sut;

    public ProductServiceTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockRepo = new Mock<IProductRepository>();
        _mockCreateValidator = new Mock<IValidator<CreateProductRequest>>();
        _mockUpdateValidator = new Mock<IValidator<UpdateProductRequest>>();
        _mockLogger = new Mock<ILogger<ProductService>>();

        _mockUow.Setup(u => u.Products).Returns(_mockRepo.Object);
        _mockCreateValidator.Setup(v => v.ValidateAsync(It.IsAny<CreateProductRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());
        _mockUpdateValidator.Setup(v => v.ValidateAsync(It.IsAny<UpdateProductRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        _sut = new ProductService(_mockUow.Object, _mockCreateValidator.Object, _mockUpdateValidator.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProductResponse()
    {
        var product = new Product { Id = 1, Name = "Test Product", Price = 10.0m, Status = ProductStatus.Active };
        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(1);

        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Name.Should().Be("Test Product");
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ThrowsKeyNotFoundException()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        await FluentActions.Awaiting(() => _sut.GetByIdAsync(999))
            .Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WhenValidRequest_ReturnsProductResponse()
    {
        var request = new CreateProductRequest { Name = "New Product", Price = 20.0m, Description = "Test" };
        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _sut.CreateAsync(request);

        result.Should().NotBeNull();
        result.Name.Should().Be("New Product");
        _mockUow.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Product 1", Price = 10.0m, Status = ProductStatus.Active },
            new() { Id = 2, Name = "Product 2", Price = 20.0m, Status = ProductStatus.Active }
        };
        _mockRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(products);

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_CompletesSuccessfully()
    {
        var product = new Product { Id = 1, Name = "Test", Price = 10.0m };
        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        await _sut.DeleteAsync(1);

        _mockRepo.Verify(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
        _mockUow.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductDoesNotExist_ThrowsKeyNotFoundException()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        await FluentActions.Awaiting(() => _sut.DeleteAsync(999))
            .Should().ThrowAsync<KeyNotFoundException>();
    }
}
