using System.Net;
using System.Net.Http.Json;
using Application.Budgets.Commands.CreateBudget;
using Application.Budgets.Commands.UpdateBudget;
using Application.Budgets.Queries.GetAllBudgets;
using Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.Budgets;

public class BudgetsControllerTests : BaseIntegrationTest
{
    private const string BaseRoute = "/api/Budgets";

    public BudgetsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAllBudgetsByUser()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testBudget1 = BudgetData.FirstBudget(testUser.Id, testCategory.Id);
        var testBudget2 = BudgetData.SecondBudget(testUser.Id, testCategory.Id);
        await Context.Budgets.AddRangeAsync(testBudget1, testBudget2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/user/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var budgets = await response.ToResponseModel<List<BudgetDto>>();
        budgets.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldCreateBudget()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateBudgetCommand(testUser.Id, testCategory.Id, 2000.00m, BudgetPeriodType.Monthly,
            new DateTime(2025, 11, 1), new DateTime(2025, 11, 30));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var budgetId = await response.ToResponseModel<Guid>();

        var dbBudget = await Context.Budgets.FirstAsync(b => b.Id == budgetId);
        dbBudget.Amount.Should().Be(request.Amount);
    }

    [Fact]
    public async Task ShouldUpdateBudget()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testBudget = BudgetData.FirstBudget(testUser.Id, testCategory.Id);
        await Context.Budgets.AddAsync(testBudget);
        await SaveChangesAsync();

        var request = new UpdateBudgetCommand(testBudget.Id, 1500.00m, new DateTime(2025, 11, 1),
            new DateTime(2025, 11, 30));

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testBudget.Id}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedBudget = await Context.Budgets.AsNoTracking().FirstAsync(b => b.Id == testBudget.Id);
        updatedBudget.Amount.Should().Be(request.Amount);
    }

    [Fact]
    public async Task ShouldDeleteBudget()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testBudget = BudgetData.FirstBudget(testUser.Id, testCategory.Id);
        await Context.Budgets.AddAsync(testBudget);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{testBudget.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var budgetExists = await Context.Budgets.AnyAsync(b => b.Id == testBudget.Id);
        budgetExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldCreateBudgetWithCategoryRelationship()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateBudgetCommand(
            testUser.Id,
            testCategory.Id,
            1500.00m,
            BudgetPeriodType.Monthly,
            new DateTime(2025, 11, 1),
            new DateTime(2025, 11, 30));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var budgetId = await response.ToResponseModel<Guid>();
        
        var dbBudget = await Context.Budgets
            .Include(b => b.Category)
            .FirstAsync(b => b.Id == budgetId);

        dbBudget.CategoryId.Should().Be(testCategory.Id);
        dbBudget.Category.Should().NotBeNull();
        dbBudget.Category.Name.Should().Be(testCategory.Name);
    }

    [Fact]
    public async Task ShouldDeleteCategoryAndCascadeDeleteBudgets()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var testBudget = BudgetData.FirstBudget(testUser.Id, testCategory.Id);
        await Context.Budgets.AddAsync(testBudget);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"/api/Categories/{testCategory.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var categoryExists = await Context.Categories.AnyAsync(c => c.Id == testCategory.Id);
        categoryExists.Should().BeFalse();

        var budgetExists = await Context.Budgets.AnyAsync(b => b.Id == testBudget.Id);
        budgetExists.Should().BeFalse();
    }
    
    [Fact]
    public async Task ShouldNotCreateBudgetWithNegativeAmount()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateBudgetCommand(
            testUser.Id,
            testCategory.Id,
            -100m,
            BudgetPeriodType.Monthly,
            new DateTime(2025, 11, 1),
            new DateTime(2025, 11, 30));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateBudgetWithInvalidDateRange()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new CreateBudgetCommand(
            testUser.Id,
            testCategory.Id,
            1000m,
            BudgetPeriodType.Monthly,
            new DateTime(2025, 11, 30),
            new DateTime(2025, 11, 1));

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
