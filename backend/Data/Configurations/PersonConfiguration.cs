using HomeExpenseManager.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeExpenseManager.Api.Data.Configurations;

public sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("People");

        builder.HasKey(person => person.Id);

        builder.Property(person => person.Name)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(person => person.Age)
            .IsRequired();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_People_Age_NonNegative", "\"Age\" >= 0");
            table.HasCheckConstraint("CK_People_Name_NotBlank", "length(trim(\"Name\")) > 0");
        });

        // A exclusão em cascata reflete a regra de negócio: remover uma pessoa remove suas transações.
        builder.HasMany(person => person.Transactions)
            .WithOne(transaction => transaction.Person)
            .HasForeignKey(transaction => transaction.PersonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
