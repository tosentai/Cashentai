using System.Net;
using System.Net.Http.Json;
using Application.Transactions.Commands.CreateTransaction;
using Application.Transactions.Commands.UpdateTransaction;
using Application.Transactions.Queries.GetAllTransactions;
using Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.Transactions;

public class TransactionsControllerTests : BaseIntegrationTest
{
    private const string BaseRoute = "/api/Transactions";

    public TransactionsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAllTransactionsByUser()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testTransaction1 = TransactionData.FirstTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        var testTransaction2 = TransactionData.SecondTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.Transactions.AddRangeAsync(testTransaction1, testTransaction2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/user/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var transactions = await response.ToResponseModel<List<TransactionDto>>();
        transactions.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldCreateTransaction()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateTransactionCommand(testUser.Id, testAccount.Id, 500.75m, TransactionType.Expense,
            DateTime.UtcNow.Date, testCategory.Id, "New test transaction");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var transactionId = await response.ToResponseModel<Guid>();

        var dbTransaction = await Context.Transactions.FirstAsync(t => t.Id == transactionId);
        dbTransaction.Amount.Should().Be(request.Amount);
        dbTransaction.AccountId.Should().Be(testAccount.Id);
        dbTransaction.CategoryId.Should().Be(testCategory.Id);
    }

    [Fact]
    public async Task ShouldUpdateTransaction()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testTransaction = TransactionData.FirstTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.Transactions.AddAsync(testTransaction);
        await SaveChangesAsync();

        var request = new UpdateTransactionCommand(testTransaction.Id, 999.99m, testCategory.Id, "Updated",
            DateTime.UtcNow.Date);

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testTransaction.Id}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedTransaction = await Context.Transactions.AsNoTracking().FirstAsync(t => t.Id == testTransaction.Id);
        updatedTransaction.Amount.Should().Be(request.Amount);
    }

    [Fact]
    public async Task ShouldDeleteTransaction()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testTransaction = TransactionData.FirstTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.Transactions.AddAsync(testTransaction);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{testTransaction.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var transactionExists = await Context.Transactions.AnyAsync(t => t.Id == testTransaction.Id);
        transactionExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldCreateTransactionWithAccountAndCategory()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateTransactionCommand(
            testUser.Id,
            testAccount.Id,
            500.00m,
            TransactionType.Expense,
            DateTime.UtcNow.Date,
            testCategory.Id,
            "Test transaction with relationships");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var transactionId = await response.ToResponseModel<Guid>();

        var dbTransaction = await Context.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .FirstAsync(t => t.Id == transactionId);

        dbTransaction.AccountId.Should().Be(testAccount.Id);
        dbTransaction.Account.Should().NotBeNull();
        dbTransaction.Account.Name.Should().Be(testAccount.Name);

        dbTransaction.CategoryId.Should().Be(testCategory.Id);
        dbTransaction.Category.Should().NotBeNull();
        dbTransaction.Category.Name.Should().Be(testCategory.Name);
    }

    [Fact]
    public async Task ShouldDeleteAccountAndCascadeDeleteTransactions()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testTransaction = TransactionData.FirstTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.Transactions.AddAsync(testTransaction);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"/api/Accounts/{testAccount.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var accountExists = await Context.Accounts.AnyAsync(a => a.Id == testAccount.Id);
        accountExists.Should().BeFalse();

        var transactionExists = await Context.Transactions.AnyAsync(t => t.Id == testTransaction.Id);
        transactionExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldGetTransactionWithRelatedAccountAndCategory()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testTransaction = TransactionData.FirstTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.Transactions.AddAsync(testTransaction);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{testTransaction.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var transactionDto = await response.ToResponseModel<TransactionDto>();

        transactionDto.Id.Should().Be(testTransaction.Id);
        transactionDto.Amount.Should().Be(testTransaction.Amount);
    }
    
    [Fact]
    public async Task ShouldNotCreateTransactionWithNegativeAmount()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateTransactionCommand(
            testUser.Id,
            testAccount.Id,
            -100m,
            TransactionType.Expense,
            DateTime.UtcNow.Date,
            testCategory.Id,
            "Invalid transaction");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateTransactionWithZeroAmount()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testAccount = AccountData.FirstAccount(testUser.Id);
        await Context.Accounts.AddAsync(testAccount);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateTransactionCommand(
            testUser.Id,
            testAccount.Id,
            0m,
            TransactionType.Expense,
            DateTime.UtcNow.Date,
            testCategory.Id,
            "Invalid transaction");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
