using FluentAssertions;
using Moq;
using TotalChainEcommerceApiNet.Application.Services;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.UnitTests.Services;

public class SubCategoryServiceTests
{
    private readonly Mock<ISubCategoryRepository> _mockRepo;
    private readonly SubCategoryService _service;

    public SubCategoryServiceTests()
    {
        _mockRepo = new Mock<ISubCategoryRepository>();
        _service = new SubCategoryService(_mockRepo.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsAllSubCategories()
    {
        var categories = new List<SubCategory>
        {
            new() { Id = "1", Name = "A", Category = new Category { Name = "Cat1" } },
            new() { Id = "2", Name = "B", Category = new Category { Name = "Cat2" } }
        };
        _mockRepo.Setup(r => r.GetAll()).ReturnsAsync(categories);

        var result = await _service.GetAll();

        result.Should().HaveCount(2);
        result.First().Id.Should().Be("1");
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsSubCategory()
    {
        var entity = new SubCategory { Id = "1", Name = "Test", Category = new Category { Name = "Cat" } };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(entity);

        var result = await _service.GetById("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        result.Name.Should().Be("Test");
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((SubCategory?)null);

        var result = await _service.GetById("99");

        result.Should().BeNull();
    }

    [Fact]
    public async Task Add_ValidDto_CategoryExists_AddsAndReturns()
    {
        var dto = new SubCategoryInsertDTO { Name = "New", Description = "Desc", CategoryId = "cat1" };
        _mockRepo.Setup(r => r.CategoryExists("cat1")).ReturnsAsync(true);
        SubCategory? added = null;
        _mockRepo.Setup(r => r.Add(It.IsAny<SubCategory>())).Callback<SubCategory>(e => added = e);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("New");
        added.Should().NotBeNull();
        added!.Name.Should().Be("New");
        added.IsActive.Should().BeTrue();
        _mockRepo.Verify(r => r.Add(It.IsAny<SubCategory>()), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Add_CategoryNotExists_ReturnsNullAndAddsError()
    {
        var dto = new SubCategoryInsertDTO { Name = "New", CategoryId = "bad" };
        _mockRepo.Setup(r => r.CategoryExists("bad")).ReturnsAsync(false);

        var result = await _service.Add(dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain(e => e.Contains("bad"));
        _mockRepo.Verify(r => r.Add(It.IsAny<SubCategory>()), Times.Never);
    }

    [Fact]
    public async Task Update_ExistingId_CategoryExists_UpdatesAndReturns()
    {
        var existing = new SubCategory { Id = "1", Name = "Old", CategoryId = "cat1", IsActive = true };
        var dto = new SubCategoryUpdateDTO { Name = "New", Description = "Updated", CategoryId = "cat1", IsActive = false };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.CategoryExists("cat1")).ReturnsAsync(true);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Update("1", dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("New");
        result.IsActive.Should().BeFalse();
        existing.Name.Should().Be("New");
        existing.IsActive.Should().BeFalse();
        _mockRepo.Verify(r => r.Update(existing), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Update_NonExistingId_ReturnsNullAndAddsError()
    {
        var dto = new SubCategoryUpdateDTO { Name = "N", CategoryId = "cat1" };
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((SubCategory?)null);

        var result = await _service.Update("99", dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain(e => e.Contains("not found"));
        _mockRepo.Verify(r => r.Update(It.IsAny<SubCategory>()), Times.Never);
    }

    [Fact]
    public async Task Update_CategoryNotExists_ReturnsNullAndAddsError()
    {
        var existing = new SubCategory { Id = "1", Name = "Old", CategoryId = "cat1" };
        var dto = new SubCategoryUpdateDTO { Name = "New", CategoryId = "bad" };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.CategoryExists("bad")).ReturnsAsync(false);

        var result = await _service.Update("1", dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain(e => e.Contains("bad"));
        _mockRepo.Verify(r => r.Update(It.IsAny<SubCategory>()), Times.Never);
    }

    [Fact]
    public async Task Delete_ExistingId_DeletesAndReturns()
    {
        var entity = new SubCategory { Id = "1", Name = "ToDelete", Category = new Category { Name = "Cat" } };
        _mockRepo.Setup(r => r.GetById("1")).ReturnsAsync(entity);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Delete("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        _mockRepo.Verify(r => r.Delete(entity), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistingId_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetById("99")).ReturnsAsync((SubCategory?)null);

        var result = await _service.Delete("99");

        result.Should().BeNull();
        _mockRepo.Verify(r => r.Delete(It.IsAny<SubCategory>()), Times.Never);
    }

    [Fact]
    public async Task GetByCategoryId_ReturnsFiltered()
    {
        var list = new List<SubCategory>
        {
            new() { Id = "1", Name = "A", Category = new Category { Name = "C" } },
            new() { Id = "2", Name = "B", Category = new Category { Name = "C" } }
        };
        _mockRepo.Setup(r => r.GetByCategoryId("cat1")).ReturnsAsync(list);

        var result = await _service.GetByCategoryId("cat1");

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task SearchByName_ReturnsFiltered()
    {
        var list = new List<SubCategory>
        {
            new() { Id = "1", Name = "Alpha", Category = new Category { Name = "C" } }
        };
        _mockRepo.Setup(r => r.SearchByName("Alpha")).ReturnsAsync(list);

        var result = await _service.SearchByName("Alpha");

        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Alpha");
    }

    [Fact]
    public async Task SubCategoryExists_ReturnsBool()
    {
        _mockRepo.Setup(r => r.Exists("1")).ReturnsAsync(true);
        _mockRepo.Setup(r => r.Exists("99")).ReturnsAsync(false);

        var exists = await _service.SubCategoryExists("1");
        var notExists = await _service.SubCategoryExists("99");

        exists.Should().BeTrue();
        notExists.Should().BeFalse();
    }
}
