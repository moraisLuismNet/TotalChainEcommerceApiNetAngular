using Moq;
using FluentAssertions;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TotalChainEcommerceApiNet.Application.Services;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.UnitTests.Services;

public class TokenServiceTests
{
    private readonly Mock<IUserRepository> _mockRepo;
    private readonly TokenService _service;
    private readonly JwtSettings _jwtSettings;

    public TokenServiceTests()
    {
        _mockRepo = new Mock<IUserRepository>();
        _jwtSettings = new JwtSettings
        {
            Key = "SuperSecretKey12345678901234567890!",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            ExpirationHours = 24
        };
        var mockOptions = new Mock<IOptions<JwtSettings>>();
        mockOptions.Setup(x => x.Value).Returns(_jwtSettings);
        _service = new TokenService(_mockRepo.Object, mockOptions.Object);
    }

    private User CreateTestUser(string email = "test@test.com", string role = "User", int cartId = 1)
    {
        return new User { Email = email, Password = "Pass1234!", Role = role, CartId = cartId };
    }

    private UserLoginDTO CreateLoginDTO(string email = "test@test.com", string password = "Pass1234!")
    {
        return new UserLoginDTO { Email = email, Password = password };
    }

    [Fact]
    public async Task GenerateToken_ValidUser_ReturnsTokenResponse()
    {
        var user = CreateTestUser();
        _mockRepo.Setup(r => r.GetUserByEmail(user.Email)).ReturnsAsync(user);

        var result = await _service.GenerateToken(CreateLoginDTO());

        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.User.Should().NotBeNull();
        result.User.Email.Should().Be("test@test.com");
        result.User.Role.Should().Be("User");
        result.User.CartId.Should().Be(1);
        result.Expiration.Should().BeCloseTo(DateTime.UtcNow.AddHours(24), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task GenerateToken_NonExistingUser_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetUserByEmail(It.IsAny<string>())).ReturnsAsync((User?)null);

        var result = await _service.GenerateToken(CreateLoginDTO("unknown@test.com"));

        result.Should().BeNull();
    }

    [Fact]
    public async Task GenerateToken_TokenHasCorrectClaims()
    {
        var user = CreateTestUser();
        _mockRepo.Setup(r => r.GetUserByEmail(user.Email)).ReturnsAsync(user);

        var result = await _service.GenerateToken(CreateLoginDTO());

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(result.Token);

        jwtToken.Claims.Should().Contain(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "test@test.com");
        jwtToken.Claims.Should().Contain(c => c.Type == ClaimTypes.Name && c.Value == "test@test.com");
        jwtToken.Claims.Should().Contain(c => c.Type == ClaimTypes.Email && c.Value == "test@test.com");
        jwtToken.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "User");
    }

    [Fact]
    public async Task ValidateToken_ValidToken_ReturnsTrue()
    {
        var user = CreateTestUser();
        _mockRepo.Setup(r => r.GetUserByEmail(user.Email)).ReturnsAsync(user);
        var loginResult = await _service.GenerateToken(CreateLoginDTO());

        var result = _service.ValidateToken(loginResult.Token);

        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateToken_InvalidToken_ReturnsFalse()
    {
        var result = _service.ValidateToken("invalid_token_string");

        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetUserEmailFromToken_ValidToken_ReturnsEmail()
    {
        var user = CreateTestUser();
        _mockRepo.Setup(r => r.GetUserByEmail(user.Email)).ReturnsAsync(user);
        var loginResult = await _service.GenerateToken(CreateLoginDTO());

        var result = _service.GetUserEmailFromToken(loginResult.Token);

        result.Should().Be("test@test.com");
    }

    [Fact]
    public void GetUserEmailFromToken_InvalidToken_ReturnsNull()
    {
        var result = _service.GetUserEmailFromToken("invalid_token_string");

        result.Should().BeNull();
    }
}
