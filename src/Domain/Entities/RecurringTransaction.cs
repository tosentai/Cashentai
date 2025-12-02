using Domain.Enums;

namespace Domain.Entities;

public class RecurringTransaction
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public string? Description { get; set; }
    public RecurrenceFrequency Frequency { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime NextOccurrence { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public User User { get; set; } = null!;
    public Account Account { get; set; } = null!;
    public Category? Category { get; set; }

    public static RecurringTransaction Create(
        Guid userId,
        Guid accountId,
        decimal amount,
        TransactionType transactionType,
        RecurrenceFrequency frequency,
        DateTime startDate,
        DateTime nextOccurrence,
        Guid? categoryId = null,
        string? description = null,
        DateTime? endDate = null)
    {
        return new RecurringTransaction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            AccountId = accountId,
            CategoryId = categoryId,
            Amount = amount,
            TransactionType = transactionType,
            Description = description,
            Frequency = frequency,
            StartDate = startDate,
            EndDate = endDate,
            NextOccurrence = nextOccurrence,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(decimal amount, Guid? categoryId, string? description, DateTime? endDate, DateTime nextOccurrence)
    {
        Amount = amount;
        CategoryId = categoryId;
        Description = description;
        EndDate = endDate;
        NextOccurrence = nextOccurrence;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
