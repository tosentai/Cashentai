using System.Net;
using System.Net.Http.Json;
using Application.RecurringTransactions.Commands.CreateRecurringTransaction;
using Application.RecurringTransactions.Commands.UpdateRecurringTransaction;
using Application.RecurringTransactions.Queries.GetAllRecurringTransactions;
using Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.RecurringTransactions;

public class RecurringTransactionsControllerTests : BaseIntegrationTest
{
    private const string BaseRoute = "/api/RecurringTransactions";

    public RecurringTransactionsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAllRecurringTransactionsByUser()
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

        var testRecurring1 =
            RecurringTransactionData.FirstRecurringTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        var testRecurring2 =
            RecurringTransactionData.SecondRecurringTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.RecurringTransactions.AddRangeAsync(testRecurring1, testRecurring2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/user/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recurringTransactions = await response.ToResponseModel<List<RecurringTransactionDto>>();
        recurringTransactions.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldCreateRecurringTransaction()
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

        var request = new CreateRecurringTransactionCommand(testUser.Id, testAccount.Id, 150.00m,
            TransactionType.Expense, RecurrenceFrequency.Biweekly, new DateTime(2025, 1, 1), new DateTime(2025, 12, 1),
            testCategory.Id, "New recurring payment", null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var recurringId = await response.ToResponseModel<Guid>();

        var dbRecurring = await Context.RecurringTransactions.FirstAsync(rt => rt.Id == recurringId);
        dbRecurring.Amount.Should().Be(request.Amount);
    }

    [Fact]
    public async Task ShouldUpdateRecurringTransaction()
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

        var testRecurring =
            RecurringTransactionData.FirstRecurringTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.RecurringTransactions.AddAsync(testRecurring);
        await SaveChangesAsync();

        var request = new UpdateRecurringTransactionCommand(testRecurring.Id, 750.00m, testCategory.Id, "Updated", null,
            new DateTime(2025, 12, 1));

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testRecurring.Id}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedRecurring =
            await Context.RecurringTransactions.AsNoTracking().FirstAsync(rt => rt.Id == testRecurring.Id);
        updatedRecurring.Amount.Should().Be(request.Amount);
    }

    [Fact]
    public async Task ShouldDeleteRecurringTransaction()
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

        var testRecurring =
            RecurringTransactionData.FirstRecurringTransaction(testUser.Id, testAccount.Id, testCategory.Id);
        await Context.RecurringTransactions.AddAsync(testRecurring);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{testRecurring.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var recurringExists = await Context.RecurringTransactions.AnyAsync(rt => rt.Id == testRecurring.Id);
        recurringExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldCreateRecurringTransactionWithRelationships()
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

        var request = new CreateRecurringTransactionCommand(
            testUser.Id,
            testAccount.Id,
            200.00m,
            TransactionType.Expense,
            RecurrenceFrequency.Monthly,
            new DateTime(2025, 1, 1),
            new DateTime(2025, 12, 1),
            testCategory.Id,
            "Test recurring with relationships",
            null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var recurringId = await response.ToResponseModel<Guid>();

        var dbRecurring = await Context.RecurringTransactions
            .Include(rt => rt.Account)
            .Include(rt => rt.Category)
            .FirstAsync(rt => rt.Id == recurringId);

        dbRecurring.AccountId.Should().Be(testAccount.Id);
        dbRecurring.Account.Should().NotBeNull();
        dbRecurring.Account.Name.Should().Be(testAccount.Name);

        dbRecurring.CategoryId.Should().Be(testCategory.Id);
        dbRecurring.Category.Should().NotBeNull();
        dbRecurring.Category.Name.Should().Be(testCategory.Name);
    }
}
