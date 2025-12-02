using System.Net;
using System.Net.Http.Json;
using Application.Accounts.Commands.CreateAccount;
using Application.Accounts.Commands.UpdateAccount;
using Application.Accounts.Queries.GetAllAccounts;
using Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.Accounts;

public class AccountsControllerTests : BaseIntegrationTest
{
    private const string BaseRoute = "/api/Accounts";

    public AccountsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAllAccountsByUser()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount1 = AccountData.FirstAccount(testUser.Id);
        var testAccount2 = AccountData.SecondAccount(testUser.Id);
        await Context.Accounts.AddRangeAsync(testAccount1, testAccount2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/user/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var accounts = await response.ToResponseModel<List<AccountDto>>();
        accounts.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldGetAccountById()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{testAccount.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var accountDto = await response.ToResponseModel<AccountDto>();
        accountDto.Id.Should().Be(testAccount.Id);
    }

    [Fact]
    public async Task ShouldCreateAccount()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var request = new CreateAccountCommand(testUser.Id, "New Account", AccountType.Savings, "EUR", "💰");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var accountId = await response.ToResponseModel<Guid>();

        var dbAccount = await Context.Accounts.FirstAsync(a => a.Id == accountId);
        dbAccount.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldUpdateAccount()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var request = new UpdateAccountCommand(testAccount.Id, "Updated Name", AccountType.Card, "🏦");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testAccount.Id}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedAccount = await Context.Accounts.AsNoTracking().FirstAsync(a => a.Id == testAccount.Id);
        updatedAccount.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldDeleteAccount()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{testAccount.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var accountExists = await Context.Accounts.AnyAsync(a => a.Id == testAccount.Id);
        accountExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenGettingNonExistentAccount()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldNotCreateAccountWithEmptyName()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var request = new CreateAccountCommand(
            testUser.Id,
            "",
            AccountType.Cash,
            "UAH",
            null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotUpdateAccountWithEmptyName()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var request = new UpdateAccountCommand(
            testAccount.Id,
            "",
            AccountType.Cash,
            null);

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testAccount.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
