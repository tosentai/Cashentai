namespace Domain.Entities;

public class Tag
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#808080";
    public DateTime CreatedAt { get; set; }
    
    public User User { get; set; } = null!;
    public ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();

    public static Tag Create(Guid userId, string name, string color = "#808080")
    {
        return new Tag
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name,
            Color = color,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string color)
    {
        Name = name;
        Color = color;
    }
}