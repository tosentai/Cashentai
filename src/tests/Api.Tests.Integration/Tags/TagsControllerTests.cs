using System.Net;
using System.Net.Http.Json;
using Application.Tags.Commands.CreateTag;
using Application.Tags.Commands.UpdateTag;
using Application.Tags.Queries.GetAllTags;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.Tags;

public class TagsControllerTests : BaseIntegrationTest
{
    private const string BaseRoute = "/api/Tags";

    public TagsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldGetAllTagsByUser()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testTag1 = TagData.FirstTag(testUser.Id);
        var testTag2 = TagData.SecondTag(testUser.Id);
        await Context.Tags.AddRangeAsync(testTag1, testTag2);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/user/{testUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tags = await response.ToResponseModel<List<TagDto>>();
        tags.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldCreateTag()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var request = new CreateTagCommand(testUser.Id, "New Tag", "#FFFF00");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var tagId = await response.ToResponseModel<Guid>();

        var dbTag = await Context.Tags.FirstAsync(t => t.Id == tagId);
        dbTag.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldUpdateTag()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testTag = TagData.FirstTag(testUser.Id);
        await Context.Tags.AddAsync(testTag);
        await SaveChangesAsync();

        var request = new UpdateTagCommand(testTag.Id, "Updated Tag", "#00FFFF");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{testTag.Id}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedTag = await Context.Tags.AsNoTracking().FirstAsync(t => t.Id == testTag.Id);
        updatedTag.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task ShouldDeleteTag()
    {
        // Arrange
        var testUser = UserData.FirstUser();
        await Context.Users.AddAsync(testUser);
        await SaveChangesAsync();

        var testTag = TagData.FirstTag(testUser.Id);
        await Context.Tags.AddAsync(testTag);
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{testTag.Id}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var tagExists = await Context.Tags.AnyAsync(t => t.Id == testTag.Id);
        tagExists.Should().BeFalse();
    }
}
