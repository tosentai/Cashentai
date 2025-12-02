using Domain.Entities;
using Domain.Enums;

namespace Tests.Data;

public static class CategoryData
{
    public static Category FirstCategory(Guid userId)
    {
        return Category.Create(
            userId,
            "Test Food",
            CategoryType.Expense,
            "🍔",
            "#FF6B6B",
            null);
    }

    public static Category SecondCategory(Guid userId)
    {
        return Category.Create(
            userId,
            "Test Transport",
            CategoryType.Expense,
            "🚗",
            "#4ECDC4",
            null);
    }

    public static Category SubCategory(Guid userId, Guid parentCategoryId)
    {
        return Category.Create(
            userId,
            "Test Groceries",
            CategoryType.Expense,
            "🛒",
            "#FF8787",
            parentCategoryId);
    }

    public static Category IncomeCategory(Guid userId)
    {
        return Category.Create(
            userId,
            "Test Salary",
            CategoryType.Income,
            "💰",
            "#95E1D3",
            null);
    }
}