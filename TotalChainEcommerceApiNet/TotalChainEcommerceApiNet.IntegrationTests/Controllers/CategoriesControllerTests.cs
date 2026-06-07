using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.IntegrationTests.TestInfrastructure;

namespace TotalChainEcommerceApiNet.IntegrationTests.Controllers;

public class CategoriesControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public CategoriesControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> CreateTestCategory(string suffix)
    {
        var dto = new CategoryInsertDTO { Name = $"TestCat_{suffix}", Description = "test" };
        var response = await _client.PostAsJsonAsync("/api/Categories", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDTO>>(_jsonOptions);
        return apiResponse!.Data!.Id;
    }

    [Fact]
    public async Task GetAll_ReturnsCategories()
    {
        var response = await _client.GetAsync("/api/Categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<List<CategoryDTO>>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsCategory()
    {
        var id = await CreateTestCategory(Guid.NewGuid().ToString("N")[..8]);

        var response = await _client.GetAsync($"/api/Categories/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Id.Should().Be(id);
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/Categories/nonexistent");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchByName_FindsMatching()
    {
        var unique = Guid.NewGuid().ToString("N")[..8];
        await CreateTestCategory(unique);

        var response = await _client.GetAsync($"/api/Categories/search/TestCat_{unique}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<List<CategoryDTO>>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().HaveCount(1);
    }

    [Fact]
    public async Task SearchByName_NoMatch_ReturnsEmpty()
    {
        var response = await _client.GetAsync("/api/Categories/search/xyz");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<List<CategoryDTO>>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task Create_ValidDto_ReturnsCreated()
    {
        var dto = new CategoryInsertDTO { Name = $"NewCat_{Guid.NewGuid().ToString("N")[..8]}", Description = "desc" };

        var response = await _client.PostAsJsonAsync("/api/Categories", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Update_ExistingId_ReturnsOk()
    {
        var id = await CreateTestCategory(Guid.NewGuid().ToString("N")[..8]);
        var dto = new CategoryUpdateDTO { Name = "Updated", Description = "desc", IsActive = true };

        var response = await _client.PutAsJsonAsync($"/api/Categories/{id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Name.Should().Be("Updated");
    }

    [Fact]
    public async Task Update_NonExistingId_ReturnsNotFound()
    {
        var dto = new CategoryUpdateDTO { Name = "Updated", Description = "desc", IsActive = true };

        var response = await _client.PutAsJsonAsync("/api/Categories/nonexistent", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsOk()
    {
        var id = await CreateTestCategory(Guid.NewGuid().ToString("N")[..8]);

        var response = await _client.DeleteAsync($"/api/Categories/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Delete_NonExistingId_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/Categories/nonexistent");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
