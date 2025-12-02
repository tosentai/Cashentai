namespace Domain.Entities;

public class UserProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Currency { get; set; } = "UAH";
    public string Language { get; set; } = "uk-UA";
    public string Timezone { get; set; } = "Europe/Kiev";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public User User { get; set; } = null!;

    public static UserProfile Create(Guid userId, string currency = "UAH", string language = "uk-UA", string timezone = "Europe/Kiev")
    {
        return new UserProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Currency = currency,
            Language = language,
            Timezone = timezone,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(string currency, string language, string timezone)
    {
        Currency = currency;
        Language = language;
        Timezone = timezone;
        UpdatedAt = DateTime.UtcNow;
    }
}