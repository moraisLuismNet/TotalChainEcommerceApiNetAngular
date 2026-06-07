using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.IntegrationTests.TestInfrastructure;

namespace TotalChainEcommerceApiNet.IntegrationTests.Controllers;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var loginDto = new UserLoginDTO { Email = "luis@mail.com", Password = "123456" };

        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<LoginResponseDTO>>(json, options);

        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Token.Should().NotBeNullOrEmpty();
        apiResponse.Data.User.Role.Should().Be("Admin");
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        var loginDto = new UserLoginDTO { Email = "luis@mail.com", Password = "wrongpassword" };

        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_NonExistingUser_ReturnsUnauthorized()
    {
        var loginDto = new UserLoginDTO { Email = "nobody@mail.com", Password = "password" };

        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_NewUser_ReturnsCreated()
    {
        var registerDto = new UserRegisterDTO
        {
            Email = "new@test.com",
            Name = "Test User",
            Password = "Test1234!",
            ConfirmPassword = "Test1234!"
        };

        var response = await _client.PostAsJsonAsync("/api/Auth/register", registerDto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<UserDTO>>(json, options);

        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.Email.Should().Be("new@test.com");
    }

    [Fact]
    public async Task Register_ExistingEmail_ReturnsBadRequest()
    {
        var registerDto = new UserRegisterDTO
        {
            Email = "luis@mail.com",
            Name = "Admin",
            Password = "Test1234!",
            ConfirmPassword = "Test1234!"
        };

        var response = await _client.PostAsJsonAsync("/api/Auth/register", registerDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
