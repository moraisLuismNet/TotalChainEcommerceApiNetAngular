using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.IntegrationTests.TestInfrastructure;

namespace TotalChainEcommerceApiNet.IntegrationTests.Controllers;

public class ProductsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ProductsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> CreateTestProduct(string suffix)
    {
        var dto = new
        {
            Code = $"CODE_{suffix}",
            Name = $"Product_{suffix}",
            Description = "test product",
            ReferenceId = "ref1",
            UnitPrice = 99.99m,
            CostPrice = 49.99m,
            MinStock = 5,
            InitialStock = 10
        };
        var response = await _client.PostAsJsonAsync("/api/Products", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<ProductDTO>>(_jsonOptions);
        return apiResponse!.Data!.Id;
    }

    [Fact]
    public async Task GetAll_ReturnsProducts()
    {
        await CreateTestProduct(Guid.NewGuid().ToString("N")[..8]);

        var response = await _client.GetAsync("/api/Products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<ProductDTO>>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsProduct()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var id = await CreateTestProduct(suffix);

        var response = await _client.GetAsync($"/api/Products/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<ProductDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Id.Should().Be(id);
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/Products/nonexistent");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchByName_FindsMatching()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        await CreateTestProduct(suffix);

        var response = await _client.GetAsync($"/api/Products/search/name/Product_{suffix}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<ProductDTO>>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().HaveCount(1);
    }

    [Fact]
    public async Task SearchByCode_FindsMatching()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        await CreateTestProduct(suffix);

        var response = await _client.GetAsync($"/api/Products/search/code/CODE_{suffix}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<ProductDTO>>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().HaveCount(1);
    }

    [Fact]
    public async Task Create_ValidDto_ReturnsCreated()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var dto = new
        {
            Code = $"TST_{suffix}",
            Name = $"Test Product {suffix}",
            Description = "A test product",
            ReferenceId = "ref1",
            UnitPrice = 99.99m,
            CostPrice = 49.99m,
            MinStock = 5,
            InitialStock = 10
        };

        var response = await _client.PostAsJsonAsync("/api/Products", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<ProductDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Code.Should().Be($"TST_{suffix}");
    }

    [Fact]
    public async Task Create_InvalidReference_ReturnsBadRequest()
    {
        var dto = new
        {
            Code = "BADREF",
            Name = "Bad Reference Product",
            ReferenceId = "nonexistent-ref",
            UnitPrice = 10.0m,
            CostPrice = 5.0m
        };

        var response = await _client.PostAsJsonAsync("/api/Products", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Update_ExistingId_ReturnsOk()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var id = await CreateTestProduct(suffix);
        var dto = new
        {
            Code = $"CODE_{suffix}",
            Name = "Updated Product Name",
            Description = "Updated description",
            ReferenceId = "ref1",
            UnitPrice = 1099.99m,
            CostPrice = 899.99m,
            MinStock = 5,
            Stock = 20,
            IsActive = true
        };

        var response = await _client.PutAsJsonAsync($"/api/Products/{id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<ProductDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Name.Should().Be("Updated Product Name");
    }

    [Fact]
    public async Task Update_NonExistingId_ReturnsNotFound()
    {
        var dto = new
        {
            Code = "NONEXIST",
            Name = "Non Existent",
            ReferenceId = "ref1",
            UnitPrice = 10.0m,
            CostPrice = 5.0m,
            MinStock = 1,
            Stock = 0,
            IsActive = true
        };

        var response = await _client.PutAsJsonAsync("/api/Products/nonexistent", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsOk()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var id = await CreateTestProduct(suffix);

        var response = await _client.DeleteAsync($"/api/Products/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<ProductDTO>>(_jsonOptions);
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Delete_NonExistingId_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/Products/nonexistent");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
