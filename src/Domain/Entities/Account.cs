using Domain.Enums;

namespace Domain.Entities;

public class Account
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "UAH";
    public string? Icon { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public User User { get; set; } = null!;
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<RecurringTransaction> RecurringTransactions { get; set; } = new List<RecurringTransaction>();

    public static Account Create(Guid userId, string name, AccountType accountType, string currency = "UAH", string? icon = null)
    {
        return new Account
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name,
            AccountType = accountType,
            Balance = 0,
            Currency = currency,
            Icon = icon,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, AccountType accountType, string? icon)
    {
        Name = name;
        AccountType = accountType;
        Icon = icon;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateBalance(decimal amount)
    {
        Balance += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}