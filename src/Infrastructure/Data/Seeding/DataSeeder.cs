using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Seeding;

public static class DataSeeder
{
    private static readonly DateTime SeedDate = new DateTime(2025, 10, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void SeedData(ModelBuilder modelBuilder)
    {
        // Users
        var user1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var user2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");

        var users = new List<User>
        {
            new User
            {
                Id = user1Id,
                Email = "john.doe@example.com",
                PasswordHash = "$2a$11$xQYZ5K3tJ9mNwF7HvL6k8OJXh8fZKq.wR2Vc5N8pTmL1Qr3Ss4Uu6",
                FullName = "John Doe",
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new User
            {
                Id = user2Id,
                Email = "jane.smith@example.com",
                PasswordHash = "$2a$11$xQYZ5K3tJ9mNwF7HvL6k8OJXh8fZKq.wR2Vc5N8pTmL1Qr3Ss4Uu6",
                FullName = "Jane Smith",
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            }
        };

        modelBuilder.Entity<User>().HasData(users);

        // User Profiles
        var userProfiles = new List<UserProfile>
        {
            new UserProfile
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111112"),
                UserId = user1Id,
                Currency = "UAH",
                Language = "uk-UA",
                Timezone = "Europe/Kiev",
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new UserProfile
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222223"),
                UserId = user2Id,
                Currency = "USD",
                Language = "en-US",
                Timezone = "America/New_York",
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            }
        };

        modelBuilder.Entity<UserProfile>().HasData(userProfiles);

        // Accounts
        var account1Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var account2Id = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var account3Id = Guid.Parse("55555555-5555-5555-5555-555555555555");

        var accounts = new List<Account>
        {
            new Account
            {
                Id = account1Id,
                UserId = user1Id,
                Name = "Готівка",
                AccountType = AccountType.Cash,
                Balance = 5000.00m,
                Currency = "UAH",
                Icon = "💵",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Account
            {
                Id = account2Id,
                UserId = user1Id,
                Name = "ПриватБанк",
                AccountType = AccountType.Card,
                Balance = 15000.50m,
                Currency = "UAH",
                Icon = "💳",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Account
            {
                Id = account3Id,
                UserId = user2Id,
                Name = "Chase Checking",
                AccountType = AccountType.BankAccount,
                Balance = 3500.00m,
                Currency = "USD",
                Icon = "🏦",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            }
        };

        modelBuilder.Entity<Account>().HasData(accounts);

        // Categories
        var foodCategoryId = Guid.Parse("66666666-6666-6666-6666-666666666666");
        var transportCategoryId = Guid.Parse("77777777-7777-7777-7777-777777777777");
        var groceriesCategoryId = Guid.Parse("88888888-8888-8888-8888-888888888888");
        var salaryIncomeCategoryId = Guid.Parse("99999999-9999-9999-9999-999999999999");
        var entertainmentCategoryId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        var categories = new List<Category>
        {
            new Category
            {
                Id = foodCategoryId,
                UserId = user1Id,
                Name = "Їжа",
                Icon = "🍔",
                Color = "#FF6B6B",
                CategoryType = CategoryType.Expense,
                ParentCategoryId = null,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Category
            {
                Id = groceriesCategoryId,
                UserId = user1Id,
                Name = "Продукти",
                Icon = "🛒",
                Color = "#FF8787",
                CategoryType = CategoryType.Expense,
                ParentCategoryId = foodCategoryId,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Category
            {
                Id = transportCategoryId,
                UserId = user1Id,
                Name = "Транспорт",
                Icon = "🚗",
                Color = "#4ECDC4",
                CategoryType = CategoryType.Expense,
                ParentCategoryId = null,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Category
            {
                Id = salaryIncomeCategoryId,
                UserId = user1Id,
                Name = "Зарплата",
                Icon = "💰",
                Color = "#95E1D3",
                CategoryType = CategoryType.Income,
                ParentCategoryId = null,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Category
            {
                Id = entertainmentCategoryId,
                UserId = user2Id,
                Name = "Entertainment",
                Icon = "🎮",
                Color = "#F38181",
                CategoryType = CategoryType.Expense,
                ParentCategoryId = null,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            }
        };

        modelBuilder.Entity<Category>().HasData(categories);

        // Transactions
        var transaction1Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var transaction2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var transaction3Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
        var transaction4Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

        var transactions = new List<Transaction>
        {
            new Transaction
            {
                Id = transaction1Id,
                UserId = user1Id,
                AccountId = account1Id,
                CategoryId = groceriesCategoryId,
                Amount = 450.00m,
                TransactionType = TransactionType.Expense,
                Description = "Сільпо - продукти на тиждень",
                TransactionDate = new DateTime(2025, 9, 26),
                CreatedAt = new DateTime(2025, 9, 26, 10, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 9, 26, 10, 0, 0, DateTimeKind.Utc)
            },
            new Transaction
            {
                Id = transaction2Id,
                UserId = user1Id,
                AccountId = account2Id,
                CategoryId = transportCategoryId,
                Amount = 120.00m,
                TransactionType = TransactionType.Expense,
                Description = "Заправка авто",
                TransactionDate = new DateTime(2025, 9, 28),
                CreatedAt = new DateTime(2025, 9, 28, 14, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 9, 28, 14, 30, 0, DateTimeKind.Utc)
            },
            new Transaction
            {
                Id = transaction3Id,
                UserId = user1Id,
                AccountId = account2Id,
                CategoryId = salaryIncomeCategoryId,
                Amount = 25000.00m,
                TransactionType = TransactionType.Income,
                Description = "Зарплата за жовтень",
                TransactionDate = new DateTime(2025, 9, 30),
                CreatedAt = new DateTime(2025, 9, 30, 9, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 9, 30, 9, 0, 0, DateTimeKind.Utc)
            },
            new Transaction
            {
                Id = transaction4Id,
                UserId = user2Id,
                AccountId = account3Id,
                CategoryId = entertainmentCategoryId,
                Amount = 60.00m,
                TransactionType = TransactionType.Expense,
                Description = "Netflix subscription",
                TransactionDate = new DateTime(2025, 9, 29),
                CreatedAt = new DateTime(2025, 9, 29, 12, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 9, 29, 12, 0, 0, DateTimeKind.Utc)
            }
        };

        modelBuilder.Entity<Transaction>().HasData(transactions);

        // Tags
        var urgentTagId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");
        var plannedTagId = Guid.Parse("11111111-2222-3333-4444-555555555555");
        var subscriptionTagId = Guid.Parse("22222222-3333-4444-5555-666666666666");

        var tags = new List<Tag>
        {
            new Tag
            {
                Id = urgentTagId,
                UserId = user1Id,
                Name = "Терміново",
                Color = "#FF0000",
                CreatedAt = SeedDate
            },
            new Tag
            {
                Id = plannedTagId,
                UserId = user1Id,
                Name = "Заплановано",
                Color = "#00FF00",
                CreatedAt = SeedDate
            },
            new Tag
            {
                Id = subscriptionTagId,
                UserId = user2Id,
                Name = "Subscription",
                Color = "#0000FF",
                CreatedAt = SeedDate
            }
        };

        modelBuilder.Entity<Tag>().HasData(tags);

        // Transaction Tags (Many-to-Many)
        var transactionTags = new List<TransactionTag>
        {
            new TransactionTag
            {
                TransactionId = transaction1Id,
                TagId = urgentTagId,
                CreatedAt = SeedDate
            },
            new TransactionTag
            {
                TransactionId = transaction2Id,
                TagId = plannedTagId,
                CreatedAt = SeedDate
            },
            new TransactionTag
            {
                TransactionId = transaction4Id,
                TagId = subscriptionTagId,
                CreatedAt = SeedDate
            }
        };

        modelBuilder.Entity<TransactionTag>().HasData(transactionTags);

        // Budgets
        var budget1Id = Guid.Parse("33333333-4444-5555-6666-777777777777");
        var budget2Id = Guid.Parse("44444444-5555-6666-7777-888888888888");

        var budgets = new List<Budget>
        {
            new Budget
            {
                Id = budget1Id,
                UserId = user1Id,
                CategoryId = foodCategoryId,
                Amount = 5000.00m,
                SpentAmount = 450.00m,
                PeriodType = BudgetPeriodType.Monthly,
                PeriodStart = new DateTime(2025, 10, 1),
                PeriodEnd = new DateTime(2025, 10, 31),
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Budget
            {
                Id = budget2Id,
                UserId = user1Id,
                CategoryId = transportCategoryId,
                Amount = 2000.00m,
                SpentAmount = 120.00m,
                PeriodType = BudgetPeriodType.Monthly,
                PeriodStart = new DateTime(2025, 10, 1),
                PeriodEnd = new DateTime(2025, 10, 31),
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            }
        };

        modelBuilder.Entity<Budget>().HasData(budgets);

        // Recurring Transactions
        var recurringTransaction1Id = Guid.Parse("55555555-6666-7777-8888-999999999999");
        var recurringTransaction2Id = Guid.Parse("66666666-7777-8888-9999-aaaaaaaaaaaa");

        var recurringTransactions = new List<RecurringTransaction>
        {
            new RecurringTransaction
            {
                Id = recurringTransaction1Id,
                UserId = user1Id,
                AccountId = account2Id,
                CategoryId = transportCategoryId,
                Amount = 500.00m,
                TransactionType = TransactionType.Expense,
                Description = "Проїзний на метро",
                Frequency = RecurrenceFrequency.Monthly,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = null,
                NextOccurrence = new DateTime(2025, 11, 1),
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new RecurringTransaction
            {
                Id = recurringTransaction2Id,
                UserId = user2Id,
                AccountId = account3Id,
                CategoryId = entertainmentCategoryId,
                Amount = 60.00m,
                TransactionType = TransactionType.Expense,
                Description = "Netflix monthly",
                Frequency = RecurrenceFrequency.Monthly,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = null,
                NextOccurrence = new DateTime(2025, 11, 1),
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            }
        };

        modelBuilder.Entity<RecurringTransaction>().HasData(recurringTransactions);
    }
}
