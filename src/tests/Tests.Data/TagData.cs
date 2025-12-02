using Domain.Entities;

namespace Tests.Data;

public static class TagData
{
    public static Tag FirstTag(Guid userId)
    {
        return Tag.Create(userId, "Test Urgent", "#FF0000");
    }

    public static Tag SecondTag(Guid userId)
    {
        return Tag.Create(userId, "Test Planned", "#00FF00");
    }

    public static Tag ThirdTag(Guid userId)
    {
        return Tag.Create(userId, "Test Important", "#0000FF");
    }
}