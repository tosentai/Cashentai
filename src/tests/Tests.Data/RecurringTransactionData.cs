using Domain.Entities;
using Domain.Enums;

namespace Tests.Data;

public static class RecurringTransactionData
{
    public static RecurringTransaction FirstRecurringTransaction(Guid userId, Guid accountId, Guid categoryId)
    {
        return RecurringTransaction.Create(
            userId,
            accountId,
            500.00m,
            TransactionType.Expense,
            RecurrenceFrequency.Monthly,
            new DateTime(2025, 1, 1),
            new DateTime(2025, 11, 1),
            categoryId,
            "Test monthly subscription",
            null);
    }

    public static RecurringTransaction SecondRecurringTransaction(Guid userId, Guid accountId, Guid categoryId)
    {
        return RecurringTransaction.Create(
            userId,
            accountId,
            100.00m,
            TransactionType.Expense,
            RecurrenceFrequency.Weekly,
            new DateTime(2025, 1, 1),
            new DateTime(2025, 11, 1),
            categoryId,
            "Test weekly payment",
            null);
    }
}