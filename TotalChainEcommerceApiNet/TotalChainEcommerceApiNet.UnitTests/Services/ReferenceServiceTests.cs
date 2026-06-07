using FluentAssertions;
using Moq;
using TotalChainEcommerceApiNet.Application.Services;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.UnitTests.Services;

public class ReferenceServiceTests
{
    private readonly Mock<IReferenceRepository> _repositoryMock;
    private readonly ReferenceService _service;

    public ReferenceServiceTests()
    {
        _repositoryMock = new Mock<IReferenceRepository>();
        _service = new ReferenceService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsAllReferences()
    {
        var references = new List<Reference>
        {
            new() { Id = "1", Name = "Ref1", Description = "Desc1", SubCategoryId = "SC1", IsActive = true },
            new() { Id = "2", Name = "Ref2", Description = "Desc2", SubCategoryId = "SC2", IsActive = true }
        };
        _repositoryMock.Setup(r => r.GetAll()).ReturnsAsync(references);

        var result = await _service.GetAll();

        result.Should().HaveCount(2);
        result.Should().Contain(r => r.Id == "1" && r.Name == "Ref1");
        result.Should().Contain(r => r.Id == "2" && r.Name == "Ref2");
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsReference()
    {
        var reference = new Reference { Id = "1", Name = "Ref1", Description = "Desc1", SubCategoryId = "SC1", IsActive = true };
        _repositoryMock.Setup(r => r.GetById("1")).ReturnsAsync(reference);

        var result = await _service.GetById("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        result.Name.Should().Be("Ref1");
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNull()
    {
        _repositoryMock.Setup(r => r.GetById("99")).ReturnsAsync((Reference?)null);

        var result = await _service.GetById("99");

        result.Should().BeNull();
    }

    [Fact]
    public async Task Add_ValidDto_SubCategoryExists_AddsAndReturns()
    {
        var dto = new ReferenceInsertDTO { Name = "NewRef", Description = "NewDesc", SubCategoryId = "SC1" };
        _repositoryMock.Setup(r => r.SubCategoryExists("SC1")).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.Add(It.IsAny<Reference>())).Returns(Task.CompletedTask);
        _repositoryMock.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("NewRef");
        result.Description.Should().Be("NewDesc");
        result.SubCategoryId.Should().Be("SC1");
        result.IsActive.Should().BeTrue();
        _repositoryMock.Verify(r => r.Add(It.IsAny<Reference>()), Times.Once);
        _repositoryMock.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Add_SubCategoryNotExists_ReturnsNullAndAddsError()
    {
        var dto = new ReferenceInsertDTO { Name = "NewRef", Description = "NewDesc", SubCategoryId = "SC99" };
        _repositoryMock.Setup(r => r.SubCategoryExists("SC99")).ReturnsAsync(false);

        var result = await _service.Add(dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain("SubCategory with ID SC99 does not exist");
        _repositoryMock.Verify(r => r.Add(It.IsAny<Reference>()), Times.Never);
        _repositoryMock.Verify(r => r.Save(), Times.Never);
    }

    [Fact]
    public async Task Update_ExistingId_SubCategoryExists_UpdatesAndReturns()
    {
        var existing = new Reference { Id = "1", Name = "Old", Description = "OldDesc", SubCategoryId = "SC1", IsActive = true };
        var dto = new ReferenceUpdateDTO { Name = "Updated", Description = "UpdatedDesc", SubCategoryId = "SC2", IsActive = false };
        _repositoryMock.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.SubCategoryExists("SC2")).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.Save()).Returns(Task.CompletedTask);
        _repositoryMock.Setup(r => r.Update(It.IsAny<Reference>()));

        var result = await _service.Update("1", dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("Updated");
        result.Description.Should().Be("UpdatedDesc");
        result.SubCategoryId.Should().Be("SC2");
        result.IsActive.Should().BeFalse();
        existing.Name.Should().Be("Updated");
        existing.Description.Should().Be("UpdatedDesc");
        existing.SubCategoryId.Should().Be("SC2");
        existing.IsActive.Should().BeFalse();
        _repositoryMock.Verify(r => r.Update(existing), Times.Once);
        _repositoryMock.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Update_NonExistingId_ReturnsNullAndAddsError()
    {
        var dto = new ReferenceUpdateDTO { Name = "Updated", Description = "Desc", SubCategoryId = "SC1", IsActive = true };
        _repositoryMock.Setup(r => r.GetById("99")).ReturnsAsync((Reference?)null);

        var result = await _service.Update("99", dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain("Reference not found");
        _repositoryMock.Verify(r => r.Update(It.IsAny<Reference>()), Times.Never);
        _repositoryMock.Verify(r => r.Save(), Times.Never);
    }

    [Fact]
    public async Task Update_SubCategoryNotExists_ReturnsNullAndAddsError()
    {
        var existing = new Reference { Id = "1", Name = "Old", Description = "OldDesc", SubCategoryId = "SC1", IsActive = true };
        var dto = new ReferenceUpdateDTO { Name = "Updated", Description = "Desc", SubCategoryId = "SC99", IsActive = true };
        _repositoryMock.Setup(r => r.GetById("1")).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.SubCategoryExists("SC99")).ReturnsAsync(false);

        var result = await _service.Update("1", dto);

        result.Should().BeNull();
        _service.Errors.Should().Contain("SubCategory with ID SC99 does not exist");
        _repositoryMock.Verify(r => r.Update(It.IsAny<Reference>()), Times.Never);
        _repositoryMock.Verify(r => r.Save(), Times.Never);
    }

    [Fact]
    public async Task Delete_ExistingId_DeletesAndReturns()
    {
        var reference = new Reference { Id = "1", Name = "Ref1", Description = "Desc1", SubCategoryId = "SC1", IsActive = true };
        _repositoryMock.Setup(r => r.GetById("1")).ReturnsAsync(reference);
        _repositoryMock.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Delete("1");

        result.Should().NotBeNull();
        result.Id.Should().Be("1");
        _repositoryMock.Verify(r => r.Delete(reference), Times.Once);
        _repositoryMock.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistingId_ReturnsNull()
    {
        _repositoryMock.Setup(r => r.GetById("99")).ReturnsAsync((Reference?)null);

        var result = await _service.Delete("99");

        result.Should().BeNull();
        _repositoryMock.Verify(r => r.Delete(It.IsAny<Reference>()), Times.Never);
        _repositoryMock.Verify(r => r.Save(), Times.Never);
    }

    [Fact]
    public async Task GetBySubCategoryId_ReturnsFiltered()
    {
        var references = new List<Reference>
        {
            new() { Id = "1", Name = "Ref1", Description = "Desc1", SubCategoryId = "SC1", IsActive = true },
            new() { Id = "2", Name = "Ref2", Description = "Desc2", SubCategoryId = "SC1", IsActive = true }
        };
        _repositoryMock.Setup(r => r.GetBySubCategoryId("SC1")).ReturnsAsync(references);

        var result = await _service.GetBySubCategoryId("SC1");

        result.Should().HaveCount(2);
        result.Should().AllSatisfy(r => r.SubCategoryId.Should().Be("SC1"));
    }

    [Fact]
    public async Task SearchByName_ReturnsFiltered()
    {
        var references = new List<Reference>
        {
            new() { Id = "1", Name = "TestRef1", Description = "Desc1", SubCategoryId = "SC1", IsActive = true },
            new() { Id = "2", Name = "TestRef2", Description = "Desc2", SubCategoryId = "SC2", IsActive = true }
        };
        _repositoryMock.Setup(r => r.SearchByName("Test")).ReturnsAsync(references);

        var result = await _service.SearchByName("Test");

        result.Should().HaveCount(2);
        result.Should().Contain(r => r.Name == "TestRef1");
        result.Should().Contain(r => r.Name == "TestRef2");
    }

    [Fact]
    public async Task ReferenceExists_ReturnsTrue()
    {
        _repositoryMock.Setup(r => r.Exists("1")).ReturnsAsync(true);

        var result = await _service.ReferenceExists("1");

        result.Should().BeTrue();
    }

    [Fact]
    public async Task ReferenceExists_ReturnsFalse()
    {
        _repositoryMock.Setup(r => r.Exists("99")).ReturnsAsync(false);

        var result = await _service.ReferenceExists("99");

        result.Should().BeFalse();
    }
}
