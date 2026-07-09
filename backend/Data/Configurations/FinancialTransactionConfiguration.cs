using HomeExpenseManager.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeExpenseManager.Api.Data.Configurations;

public sealed class FinancialTransactionConfiguration : IEntityTypeConfiguration<FinancialTransaction>
{
    public void Configure(EntityTypeBuilder<FinancialTransaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Description)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(transaction => transaction.AmountInCents)
            .HasColumnName("AmountInCents")
            .HasColumnType("INTEGER")
            .IsRequired();

        builder.Property(transaction => transaction.Type)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Ignore(transaction => transaction.Amount);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Transactions_AmountInCents_Positive", "\"AmountInCents\" > 0");
            table.HasCheckConstraint("CK_Transactions_Description_NotBlank", "length(trim(\"Description\")) > 0");
            table.HasCheckConstraint("CK_Transactions_Type_Valid", "\"Type\" IN ('Expense', 'Income')");
        });
    }
}
