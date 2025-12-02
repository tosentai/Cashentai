using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class RecurringTransactionConfiguration : IEntityTypeConfiguration<RecurringTransaction>
{
    public void Configure(EntityTypeBuilder<RecurringTransaction> builder)
    {
        builder.ToTable("recurring_transactions");

        builder.HasKey(rt => rt.Id);

        builder.Property(rt => rt.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(rt => rt.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(rt => rt.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(rt => rt.CategoryId)
            .HasColumnName("category_id");

        builder.Property(rt => rt.Amount)
            .HasColumnName("amount")
            .HasPrecision(19, 4)
            .IsRequired();

        builder.Property(rt => rt.TransactionType)
            .HasColumnName("transaction_type")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(rt => rt.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(rt => rt.Frequency)
            .HasColumnName("frequency")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(rt => rt.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(rt => rt.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date");

        builder.Property(rt => rt.NextOccurrence)
            .HasColumnName("next_occurrence")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(rt => rt.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.Property(rt => rt.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        builder.Property(rt => rt.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()");

        builder.HasOne(rt => rt.User)
            .WithMany(u => u.RecurringTransactions)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rt => rt.Account)
            .WithMany(a => a.RecurringTransactions)
            .HasForeignKey(rt => rt.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rt => rt.Category)
            .WithMany(c => c.RecurringTransactions)
            .HasForeignKey(rt => rt.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
