using Domain.Entities;
using Domain.Enums;

namespace Tests.Data;

public static class AccountData
{
    public static Account FirstAccount(Guid userId)
    {
        return Account.Create(
            userId,
            "Test Cash Account",
            AccountType.Cash,
            "UAH",
            "💵");
    }

    public static Account SecondAccount(Guid userId)
    {
        return Account.Create(
            userId,
            "Test Card Account",
            AccountType.Card,
            "UAH",
            "💳");
    }

    public static Account ThirdAccount(Guid userId)
    {
        return Account.Create(
            userId,
            "Test Bank Account",
            AccountType.BankAccount,
            "USD",
            "🏦");
    }
}