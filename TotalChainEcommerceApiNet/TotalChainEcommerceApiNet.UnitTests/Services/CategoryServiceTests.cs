using Moq;
using FluentAssertions;
using Xunit;
using TotalChainEcommerceApiNet.Application.Services;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.UnitTests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _mockRepo;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _mockRepo = new Mock<ICategoryRepository>();
        _service = new CategoryService(_mockRepo.Object);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllCategories()
    {
        var categories = new List<Category>
        {
            new Category { Id = "1", Name = "Cat1" },
            new Category { Id = "2", Name = "Cat2" }
        };
        _mockRepo.Setup(r => r.GetAll()).ReturnsAsync(categories);

        var result = await _service.GetAll();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsCategory()
    {
        var category = new Category { Id = "1", Name = "Test" };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(category);

        var result = await _service.GetById("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        result.Name.Should().Be("Test");
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((Category?)null);

        var result = await _service.GetById("99");

        result.Should().BeNull();
    }

    [Fact]
    public async Task Add_ValidDto_AddsAndReturnsCategory()
    {
        var dto = new CategoryInsertDTO { Name = "NewCat", Description = "Desc" };
        _mockRepo.Setup(r => r.Add(It.IsAny<Category>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("NewCat");
        _mockRepo.Verify(r => r.Add(It.IsAny<Category>()), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Update_ExistingId_UpdatesAndReturnsCategory()
    {
        var existing = new Category { Id = "1", Name = "Old", Description = "OldDesc", IsActive = false };
        var dto = new CategoryUpdateDTO { Name = "New", Description = "NewDesc", IsActive = true };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Update("1", dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("New");
        result.Description.Should().Be("NewDesc");
        result.IsActive.Should().BeTrue();
        _mockRepo.Verify(r => r.Update(existing), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Update_NonExistingId_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((Category?)null);

        var result = await _service.Update("99", new CategoryUpdateDTO());

        result.Should().BeNull();
        _service.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_ExistingId_DeletesAndReturnsDTO()
    {
        var category = new Category { Id = "1", Name = "ToDelete" };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(category);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Delete("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        _mockRepo.Verify(r => r.Delete(category), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistingId_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((Category?)null);

        var result = await _service.Delete("99");

        result.Should().BeNull();
    }

    [Fact]
    public async Task SearchByName_ReturnsFilteredResults()
    {
        var categories = new List<Category>
        {
            new Category { Id = "1", Name = "Food" },
            new Category { Id = "2", Name = "Fashion" }
        };
        _mockRepo.Setup(r => r.SearchByName("Fo")).ReturnsAsync(categories);

        var result = await _service.SearchByName("Fo");

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetSortedByName_ReturnsSorted()
    {
        var categories = new List<Category>
        {
            new Category { Id = "1", Name = "A" },
            new Category { Id = "2", Name = "B" }
        };
        _mockRepo.Setup(r => r.GetSortedByName(true)).ReturnsAsync(categories);

        var result = await _service.GetSortedByName(true);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task CategoryExists_ReturnsTrue()
    {
        _mockRepo.Setup(r => r.Exists("1")).ReturnsAsync(true);

        var result = await _service.CategoryExists("1");

        result.Should().BeTrue();
    }

    [Fact]
    public async Task CategoryExists_ReturnsFalse()
    {
        _mockRepo.Setup(r => r.Exists("1")).ReturnsAsync(false);

        var result = await _service.CategoryExists("1");

        result.Should().BeFalse();
    }
}
