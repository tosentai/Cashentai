using Domain.Entities;
using Domain.Enums;

namespace Tests.Data;

public static class TransactionData
{
    public static Transaction FirstTransaction(Guid userId, Guid accountId, Guid categoryId)
    {
        return Transaction.Create(
            userId,
            accountId,
            100.50m,
            TransactionType.Expense,
            DateTime.UtcNow.Date,
            categoryId,
            "Test transaction 1");
    }

    public static Transaction SecondTransaction(Guid userId, Guid accountId, Guid categoryId)
    {
        return Transaction.Create(
            userId,
            accountId,
            250.00m,
            TransactionType.Expense,
            DateTime.UtcNow.Date.AddDays(-1),
            categoryId,
            "Test transaction 2");
    }

    public static Transaction IncomeTransaction(Guid userId, Guid accountId, Guid categoryId)
    {
        return Transaction.Create(
            userId,
            accountId,
            5000.00m,
            TransactionType.Income,
            DateTime.UtcNow.Date,
            categoryId,
            "Test salary");
    }
}