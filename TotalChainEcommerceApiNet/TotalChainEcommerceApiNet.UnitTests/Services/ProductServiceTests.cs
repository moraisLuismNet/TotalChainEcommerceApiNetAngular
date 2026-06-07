using Moq;
using FluentAssertions;
using TotalChainEcommerceApiNet.Application.Services;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.UnitTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _service = new ProductService(_mockRepo.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsAllProducts()
    {
        var products = new List<ProductDTO>
        {
            new() { Id = "1", Code = "P001", Name = "Product A" },
            new() { Id = "2", Code = "P002", Name = "Product B" }
        };
        _mockRepo.Setup(r => r.GetAll()).ReturnsAsync(products);

        var result = await _service.GetAll();

        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(products);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsProduct()
    {
        var product = new Product
        {
            Id = "1",
            Code = "P001",
            Name = "Test Product",
            Description = "Desc",
            ImageProduct = "img.png",
            ReferenceId = "ref1",
            UnitPrice = 100,
            CostPrice = 50,
            MinStock = 5,
            IsActive = true,
            Reference = new Reference { Name = "Ref", SubCategory = new SubCategory { Name = "Sub", Category = new Category { Name = "Cat" } } }
        };
        _mockRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(product);

        var result = await _service.GetById("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        result.Name.Should().Be("Test Product");
        result.Code.Should().Be("P001");
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((Product?)null);

        var result = await _service.GetById("99");

        result.Should().BeNull();
    }

    [Fact]
    public async Task Add_ValidDto_ReferenceExists_AddsAndReturns()
    {
        var dto = new ProductInsertDTO
        {
            Code = "P001",
            Name = "New Product",
            Description = "Desc",
            ReferenceId = "ref1",
            UnitPrice = 100,
            CostPrice = 50,
            MinStock = 5
        };
        _mockRepo.Setup(r => r.ReferenceExists("ref1")).ReturnsAsync(true);
        Product? captured = null;
        _mockRepo.Setup(r => r.Add(It.IsAny<Product>())).Callback<Product>(p => captured = p).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var fullProduct = new Product
        {
            Id = "new-guid",
            Code = "P001",
            Name = "New Product",
            Reference = new Reference { Name = "Ref" }
        };
        _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(fullProduct);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("New Product");
        captured.Should().NotBeNull();
        captured!.Code.Should().Be("P001");
        captured.IsActive.Should().BeTrue();
        _mockRepo.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Add_ReferenceNotExists_ReturnsNullAndAddsError()
    {
        var dto = new ProductInsertDTO
        {
            Code = "P001",
            Name = "New Product",
            ReferenceId = "bad-ref",
            UnitPrice = 100,
            CostPrice = 50
        };
        _mockRepo.Setup(r => r.ReferenceExists("bad-ref")).ReturnsAsync(false);

        var result = await _service.Add(dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain(e => e.Contains("bad-ref") && e.Contains("does not exist"));
        _mockRepo.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Add_WithInitialStock_CreatesStockRecord()
    {
        var dto = new ProductInsertDTO
        {
            Code = "P001",
            Name = "Product With Stock",
            ReferenceId = "ref1",
            UnitPrice = 100,
            CostPrice = 50,
            InitialStock = 100
        };
        _mockRepo.Setup(r => r.ReferenceExists("ref1")).ReturnsAsync(true);
        Product? captured = null;
        _mockRepo.Setup(r => r.Add(It.IsAny<Product>())).Callback<Product>(p => captured = p).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var fullProduct = new Product
        {
            Id = "new-guid",
            Code = "P001",
            Name = "Product With Stock",
            Stocks = new List<Stock>
            {
                new() { Id = "s1", Quantity = 100, Warehouse = "Main", ProductId = "new-guid" }
            }
        };
        _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(fullProduct);

        await _service.Add(dto);

        captured.Should().NotBeNull();
        captured!.Stocks.Should().ContainSingle();
        captured.Stocks.First().Quantity.Should().Be(100);
        captured.Stocks.First().Warehouse.Should().Be("Main");
    }

    [Fact]
    public async Task Update_ExistingId_ReferenceExists_UpdatesAndReturns()
    {
        var existing = new Product
        {
            Id = "1",
            Code = "P001",
            Name = "Old Name",
            Description = "Old Desc",
            ReferenceId = "ref1",
            UnitPrice = 100,
            CostPrice = 50,
            MinStock = 5,
            IsActive = true
        };
        var dto = new ProductUpdateDTO
        {
            Code = "P002",
            Name = "Updated Name",
            Description = "Updated Desc",
            ReferenceId = "ref1",
            UnitPrice = 150,
            CostPrice = 75,
            MinStock = 10,
            Stock = 0,
            IsActive = false
        };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.ReferenceExists("ref1")).ReturnsAsync(true);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(existing);

        var result = await _service.Update("1", dto);

        result.Should().NotBeNull();
        existing.Code.Should().Be("P002");
        existing.Name.Should().Be("Updated Name");
        existing.IsActive.Should().BeFalse();
        _mockRepo.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task Update_NonExistingId_ReturnsNull()
    {
        var dto = new ProductUpdateDTO
        {
            Code = "P001",
            Name = "Test",
            ReferenceId = "ref1",
            UnitPrice = 100,
            CostPrice = 50
        };
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((Product?)null);

        var result = await _service.Update("99", dto);

        result.Should().BeNull();
        _service.Errors.Should().BeEmpty();
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Update_ReferenceNotExists_ReturnsNullAndAddsError()
    {
        var existing = new Product { Id = "1", Code = "P001", Name = "Test", ReferenceId = "ref1" };
        var dto = new ProductUpdateDTO
        {
            Code = "P002",
            Name = "Updated",
            ReferenceId = "bad-ref",
            UnitPrice = 100,
            CostPrice = 50
        };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.ReferenceExists("bad-ref")).ReturnsAsync(false);

        var result = await _service.Update("1", dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain(e => e.Contains("bad-ref") && e.Contains("does not exist"));
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Update_WithStock_UpdatesExistingStock()
    {
        var stock = new Stock { Id = "s1", Quantity = 50, Warehouse = "Main", ProductId = "1" };
        var existing = new Product
        {
            Id = "1",
            Code = "P001",
            Name = "Test",
            ReferenceId = "ref1",
            UnitPrice = 100,
            CostPrice = 50,
            Stocks = new List<Stock> { stock }
        };
        var dto = new ProductUpdateDTO
        {
            Code = "P001",
            Name = "Test",
            ReferenceId = "ref1",
            UnitPrice = 100,
            CostPrice = 50,
            Stock = 200
        };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.ReferenceExists("ref1")).ReturnsAsync(true);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(existing);

        var result = await _service.Update("1", dto);

        result.Should().NotBeNull();
        stock.Quantity.Should().Be(200);
        _mockRepo.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task Delete_ExistingId_DeletesAndReturns()
    {
        var product = new Product
        {
            Id = "1",
            Code = "P001",
            Name = "To Delete",
            Reference = new Reference { Name = "Ref" }
        };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(product);
        _mockRepo.Setup(r => r.Delete(product));
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Delete("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        _mockRepo.Verify(r => r.Delete(product), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistingId_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((Product?)null);

        var result = await _service.Delete("99");

        result.Should().BeNull();
        _mockRepo.Verify(r => r.Delete(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task SearchByName_ReturnsFiltered()
    {
        var searchResults = new List<Product>
        {
            new() { Id = "1", Code = "P001", Name = "Alpha" },
            new() { Id = "2", Code = "P002", Name = "Alpine" }
        };
        var full1 = new Product
        {
            Id = "1",
            Code = "P001",
            Name = "Alpha",
            Reference = new Reference { Name = "R1" }
        };
        var full2 = new Product
        {
            Id = "2",
            Code = "P002",
            Name = "Alpine",
            Reference = new Reference { Name = "R2" }
        };
        _mockRepo.Setup(r => r.SearchByName("Alp")).ReturnsAsync(searchResults);
        _mockRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(full1);
        _mockRepo.Setup(r => r.GetByIdAsync("2")).ReturnsAsync(full2);

        var result = await _service.SearchByName("Alp");

        result.Should().HaveCount(2);
        result.Should().Contain(d => d.Name == "Alpha");
        result.Should().Contain(d => d.Name == "Alpine");
    }

    [Fact]
    public async Task SearchByCode_ReturnsFiltered()
    {
        var searchResults = new List<Product>
        {
            new() { Id = "1", Code = "P001" },
            new() { Id = "2", Code = "P010" }
        };
        var full1 = new Product
        {
            Id = "1",
            Code = "P001",
            Name = "Product One",
            Reference = new Reference { Name = "R1" }
        };
        var full2 = new Product
        {
            Id = "2",
            Code = "P010",
            Name = "Product Ten",
            Reference = new Reference { Name = "R2" }
        };
        _mockRepo.Setup(r => r.SearchByCode("P0")).ReturnsAsync(searchResults);
        _mockRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(full1);
        _mockRepo.Setup(r => r.GetByIdAsync("2")).ReturnsAsync(full2);

        var result = await _service.SearchByCode("P0");

        result.Should().HaveCount(2);
        result.Should().Contain(d => d.Code == "P001");
        result.Should().Contain(d => d.Code == "P010");
    }
}
