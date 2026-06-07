using Moq;
using FluentAssertions;
using TotalChainEcommerceApiNet.Application.Services;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.UnitTests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepo;
    private readonly Mock<IHashService> _mockHash;
    private readonly Mock<ICartRepository> _mockCartRepo;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _mockRepo = new Mock<IUserRepository>();
        _mockHash = new Mock<IHashService>();
        _mockCartRepo = new Mock<ICartRepository>();
        _service = new UserService(_mockRepo.Object, _mockHash.Object, _mockCartRepo.Object);
    }

    [Fact]
    public async Task Add_NewEmail_AddsAndReturnsUserDTO()
    {
        var dto = new UserRegisterDTO { Email = "new@test.com", Password = "Pass1234!", ConfirmPassword = "Pass1234!" };
        _mockRepo.Setup(r => r.UserExists(dto.Email)).ReturnsAsync(false);
        _mockRepo.Setup(r => r.Add(It.IsAny<User>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);
        _mockHash.Setup(h => h.Hash(dto.Password)).Returns(new HashResult { Hash = "hashed", Salt = new byte[16] });
        _mockCartRepo.Setup(r => r.Add(It.IsAny<Cart>())).Returns(Task.CompletedTask);
        _mockCartRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Add(dto);

        result.Should().NotBeNull();
        result.Email.Should().Be("new@test.com");
        result.Role.Should().Be("User");
        _mockRepo.Verify(r => r.Add(It.IsAny<User>()), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Exactly(2));
    }

    [Fact]
    public async Task Add_ExistingEmail_ReturnsNull()
    {
        var dto = new UserRegisterDTO { Email = "existing@test.com", Password = "Pass1234!", ConfirmPassword = "Pass1234!" };
        _mockRepo.Setup(r => r.UserExists(dto.Email)).ReturnsAsync(true);

        var result = await _service.Add(dto);

        result.Should().BeNull();
        _mockRepo.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsLoginResponse()
    {
        var salt = new byte[16];
        var user = new User { Email = "user@test.com", Password = "hashedpass", Salt = salt, Role = "User", CartId = 1 };
        var dto = new UserLoginDTO { Email = "user@test.com", Password = "CorrectPass1!" };
        _mockRepo.Setup(r => r.GetUserByEmail(dto.Email)).ReturnsAsync(user);
        _mockHash.Setup(h => h.Hash(dto.Password, salt)).Returns(new HashResult { Hash = "hashedpass", Salt = salt });

        var result = await _service.Login(dto);

        result.Should().NotBeNull();
        result.User.Should().NotBeNull();
        result.User.Email.Should().Be("user@test.com");
        result.User.Role.Should().Be("User");
        result.User.CartId.Should().Be(1);
        result.Expiration.Should().BeCloseTo(DateTime.UtcNow.AddHours(24), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Login_InvalidEmail_ReturnsNull()
    {
        var dto = new UserLoginDTO { Email = "unknown@test.com", Password = "Pass1234!" };
        _mockRepo.Setup(r => r.GetUserByEmail(dto.Email)).ReturnsAsync((User?)null);

        var result = await _service.Login(dto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        var salt = new byte[16];
        var user = new User { Email = "user@test.com", Password = "hashedpass", Salt = salt, Role = "User" };
        var dto = new UserLoginDTO { Email = "user@test.com", Password = "WrongPass1!" };
        _mockRepo.Setup(r => r.GetUserByEmail(dto.Email)).ReturnsAsync(user);
        _mockHash.Setup(h => h.Hash(dto.Password, salt)).Returns(new HashResult { Hash = "wronghash", Salt = salt });

        var result = await _service.Login(dto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAll_ReturnsAllUsers()
    {
        var users = new List<User>
        {
            new() { Email = "a@test.com", Role = "User", CartId = 1 },
            new() { Email = "b@test.com", Role = "Admin", CartId = 2 }
        };
        _mockRepo.Setup(r => r.GetAll()).ReturnsAsync(users);

        var result = await _service.GetAll();

        result.Should().HaveCount(2);
        result.Should().Contain(u => u.Email == "a@test.com" && u.Role == "User");
        result.Should().Contain(u => u.Email == "b@test.com" && u.Role == "Admin");
    }

    [Fact]
    public async Task Delete_ExistingEmail_DeletesAndReturns()
    {
        var user = new User { Email = "del@test.com", Role = "User", CartId = 5 };
        _mockRepo.Setup(r => r.GetUserByEmail("del@test.com")).ReturnsAsync(user);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);

        var result = await _service.Delete("del@test.com");

        result.Should().NotBeNull();
        result.Email.Should().Be("del@test.com");
        result.Role.Should().Be("User");
        _mockRepo.Verify(r => r.Delete(user), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistingEmail_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetUserByEmail("missing@test.com")).ReturnsAsync((User?)null);

        var result = await _service.Delete("missing@test.com");

        result.Should().BeNull();
        _mockRepo.Verify(r => r.Delete(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task ChangePassword_Valid_UpdatesAndReturnsTrue()
    {
        var user = new User { Email = "user@test.com", Password = "oldhash", Salt = new byte[16] };
        var dto = new ChangePasswordDTO { CurrentPassword = "OldPass1!", NewPassword = "NewPass1!", ConfirmNewPassword = "NewPass1!" };
        _mockRepo.Setup(r => r.GetUserByEmail("user@test.com")).ReturnsAsync(user);
        _mockRepo.Setup(r => r.Save()).Returns(Task.CompletedTask);
        _mockHash.Setup(h => h.Hash(dto.NewPassword)).Returns(new HashResult { Hash = "newhash", Salt = new byte[16] });

        var result = await _service.ChangePassword("user@test.com", dto);

        result.Should().BeTrue();
        user.Password.Should().Be("newhash");
        _mockRepo.Verify(r => r.Update(user), Times.Once);
        _mockRepo.Verify(r => r.Save(), Times.Once);
    }

    [Fact]
    public async Task ChangePassword_NonExistingEmail_ReturnsFalse()
    {
        var dto = new ChangePasswordDTO { CurrentPassword = "OldPass1!", NewPassword = "NewPass1!", ConfirmNewPassword = "NewPass1!" };
        _mockRepo.Setup(r => r.GetUserByEmail("missing@test.com")).ReturnsAsync((User?)null);

        var result = await _service.ChangePassword("missing@test.com", dto);

        result.Should().BeFalse();
        _mockRepo.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UserExists_Existing_ReturnsTrue()
    {
        _mockRepo.Setup(r => r.UserExists("exists@test.com")).ReturnsAsync(true);

        var result = await _service.UserExists("exists@test.com");

        result.Should().BeTrue();
    }

    [Fact]
    public async Task UserExists_NonExisting_ReturnsFalse()
    {
        _mockRepo.Setup(r => r.UserExists("missing@test.com")).ReturnsAsync(false);

        var result = await _service.UserExists("missing@test.com");

        result.Should().BeFalse();
    }
}
