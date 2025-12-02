using Domain.Enums;

namespace Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string? Description { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public User User { get; set; } = null!;
    public Account Account { get; set; } = null!;
    public Category? Category { get; set; }
    public ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();

    public static Transaction Create(
        Guid userId, 
        Guid accountId, 
        decimal amount, 
        TransactionType transactionType,
        DateTime transactionDate,
        Guid? categoryId = null, 
        string? description = null)
    {
        return new Transaction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            AccountId = accountId,
            CategoryId = categoryId,
            Amount = amount,
            TransactionType = transactionType,
            Description = description,
            TransactionDate = transactionDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(decimal amount, Guid? categoryId, string? description, DateTime transactionDate)
    {
        Amount = amount;
        CategoryId = categoryId;
        Description = description;
        TransactionDate = transactionDate;
        UpdatedAt = DateTime.UtcNow;
    }
}