using Domain.Entities;
using Domain.Enums;

namespace Tests.Data;

public static class BudgetData
{
    public static Budget FirstBudget(Guid userId, Guid categoryId)
    {
        return Budget.Create(
            userId,
            categoryId,
            1000.00m,
            BudgetPeriodType.Monthly,
            new DateTime(2025, 10, 1),
            new DateTime(2025, 10, 31));
    }

    public static Budget SecondBudget(Guid userId, Guid categoryId)
    {
        return Budget.Create(
            userId,
            categoryId,
            500.00m,
            BudgetPeriodType.Weekly,
            new DateTime(2025, 10, 1),
            new DateTime(2025, 10, 7));
    }
}