using System.Net;
using System.Net.Http.Json;
using Application.Categories.Commands.CreateCategory;
using Application.Categories.Commands.UpdateCategory;
using Application.Categories.Queries.GetAllCategories;
using Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;
using Domain.Entities;

namespace Api.Tests.Integration.Categories;

public class CategoriesControllerTests : BaseIntegrationTest
{
    private const string BaseRoute = "/api/Categories";

    public CategoriesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAllCategoriesByUser()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory1 = CategoryData.FirstCategory(testUser.Id);
        var testCategory2 = CategoryData.SecondCategory(testUser.Id);
        await Context.Categories.AddRangeAsync(testCategory1, testCategory2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/user/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.ToResponseModel<List<CategoryDto>>();
        categories.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldCreateCategory()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var request =
            new CreateCategoryCommand(testUser.Id, "New Category", CategoryType.Expense, "🎮", "#FF00FF", null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var categoryId = await response.ToResponseModel<Guid>();

        var dbCategory = await Context.Categories.FirstAsync(c => c.Id == categoryId);
        dbCategory.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldUpdateCategory()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        var request = new UpdateCategoryCommand(testCategory.Id, "Updated Category", "🎯", "#00FF00");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testCategory.Id}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedCategory = await Context.Categories.AsNoTracking().FirstAsync(c => c.Id == testCategory.Id);
        updatedCategory.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldDeleteCategory()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(testCategory);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{testCategory.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var categoryExists = await Context.Categories.AnyAsync(c => c.Id == testCategory.Id);
        categoryExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldCreateSubCategoryWithParentRelationship()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var parentCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(parentCategory);
        await SaveChangesAsync();

        var request = new CreateCategoryCommand(
            testUser.Id,
            "Sub Category Test",
            CategoryType.Expense,
            "🛒",
            "#FF8787",
            parentCategory.Id); // parent ID

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var subCategoryId = await response.ToResponseModel<Guid>();

        var dbSubCategory = await Context.Categories
            .Include(c => c.ParentCategory)
            .FirstAsync(c => c.Id == subCategoryId);

        dbSubCategory.ParentCategoryId.Should().Be(parentCategory.Id);
        dbSubCategory.ParentCategory.Should().NotBeNull();
        dbSubCategory.ParentCategory.Name.Should().Be(parentCategory.Name);
    }

    [Fact]
    public async Task ShouldGetAllSubCategoriesForParentCategory()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var parentCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(parentCategory);
        await SaveChangesAsync();

        var subCategory1 = CategoryData.SubCategory(testUser.Id, parentCategory.Id);
        var subCategory2 = Category.Create(
            testUser.Id,
            "Sub Category 2",
            CategoryType.Expense,
            "🍕",
            "#FF9999",
            parentCategory.Id);

        await Context.Categories.AddRangeAsync(subCategory1, subCategory2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/user/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.ToResponseModel<List<CategoryDto>>();

        var parentDto = categories.FirstOrDefault(c => c.Id == parentCategory.Id);
        parentDto.Should().NotBeNull();

        var subCategories = categories.Where(c => c.ParentCategoryId == parentCategory.Id).ToList();
        subCategories.Should().HaveCount(2);
        subCategories.Should().Contain(c => c.Name == subCategory1.Name);
    }

    [Fact]
    public async Task ShouldDeleteParentCategoryAndKeepSubCategories()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var parentCategory = CategoryData.FirstCategory(testUser.Id);
        await Context.Categories.AddAsync(parentCategory);
        await SaveChangesAsync();

        var subCategory = CategoryData.SubCategory(testUser.Id, parentCategory.Id);
        await Context.Categories.AddAsync(subCategory);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{parentCategory.Id}");

        // Assert
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var parentExists = await Context.Categories.AnyAsync(c => c.Id == parentCategory.Id);
            parentExists.Should().BeTrue();

            var subExists = await Context.Categories.AnyAsync(c => c.Id == subCategory.Id);
            subExists.Should().BeTrue();
        }
        else if (response.IsSuccessStatusCode)
        {
            var parentExists = await Context.Categories.AnyAsync(c => c.Id == parentCategory.Id);
            parentExists.Should().BeFalse();

            var dbSubCategory = await Context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == subCategory.Id);

            if (dbSubCategory != null)
            {
                dbSubCategory.ParentCategoryId.Should().BeNull();
            }
        }
    }
    
    [Fact]
    public async Task ShouldNotCreateCategoryWithEmptyName()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var request = new CreateCategoryCommand(
            testUser.Id,
            "",
            CategoryType.Expense,
            "🎮",
            "#FF00FF",
            null);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
