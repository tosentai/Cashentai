using System.Net;
using System.Net.Http.Json;
using Application.Users.Commands.CreateUser;
using Application.Users.Commands.UpdateUser;
using Application.Users.Queries.GetAllUsers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.Users;

public class UsersControllerTests : BaseIntegrationTest
{
    private const string BaseRoute = "/api/Users";

    public UsersControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAllUsers()
    {
        // Arrange
        var testUser1 = UserData.FirstUser();
        var testUser2 = UserData.SecondUser();
        await Context.Users.AddRangeAsync(testUser1, testUser2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var users = await response.ToResponseModel<List<UserDto>>();
        users.Should().Contain(u => u.Email == testUser1.Email);
    }

    [Fact]
    public async Task ShouldGetUserById()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var userDto = await response.ToResponseModel<UserDto>();
        userDto.Id.Should().Be(testUser.Id);
        userDto.Email.Should().Be(testUser.Email);
    }

    [Fact]
    public async Task ShouldCreateUser()
    {
        // Arrange
        var uniqueEmail = $"user{Guid.NewGuid()}@test.com";
        var request = new CreateUserCommand(uniqueEmail, "password123", "New User");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var userId = await response.ToResponseModel<Guid>();

        var dbUser = await Context.Users.FirstAsync(u => u.Id == userId);
        dbUser.Email.Should().Be(request.Email);
    }

    [Fact]
    public async Task ShouldUpdateUser()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var uniqueEmail = $"updated{Guid.NewGuid()}@test.com";
        var request = new UpdateUserCommand(testUser.Id, "Updated Name", uniqueEmail);

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testUser.Id}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedUser = await Context.Users.AsNoTracking().FirstAsync(u => u.Id == testUser.Id);
        updatedUser.FullName.Should().Be(request.FullName);
        updatedUser.Email.Should().Be(uniqueEmail);
    }

    [Fact]
    public async Task ShouldDeleteUser()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{testUser.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var userExists = await Context.Users.AnyAsync(u => u.Id == testUser.Id);
        userExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenGettingNonExistentUser()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotCreateUserWithInvalidEmail()
    {
        // Arrange
        var request = new CreateUserCommand(
            "invalid-email-without-at",
            "password123",
            "Test User");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateUserWithEmptyPassword()
    {
        // Arrange
        var uniqueEmail = $"user{Guid.NewGuid()}@test.com";
        var request = new CreateUserCommand(
            uniqueEmail,
            "",
            "Test User");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotUpdateUserWithInvalidEmail()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var request = new UpdateUserCommand(
            testUser.Id,
            "Updated Name",
            "invalid-email");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testUser.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
