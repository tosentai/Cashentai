using Domain.Enums;

namespace Domain.Entities;

public class Budget
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    public decimal Amount { get; set; }
    public decimal SpentAmount { get; set; }
    public BudgetPeriodType PeriodType { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;

    public static Budget Create(
        Guid userId, 
        Guid categoryId, 
        decimal amount, 
        BudgetPeriodType periodType,
        DateTime periodStart, 
        DateTime periodEnd)
    {
        return new Budget
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CategoryId = categoryId,
            Amount = amount,
            SpentAmount = 0,
            PeriodType = periodType,
            PeriodStart = periodStart,
            PeriodEnd = periodEnd,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(decimal amount, DateTime periodStart, DateTime periodEnd)
    {
        Amount = amount;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSpentAmount(decimal amount)
    {
        SpentAmount += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}