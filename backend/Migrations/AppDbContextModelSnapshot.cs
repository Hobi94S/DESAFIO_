using HomeExpenseManager.Api.Data;
using HomeExpenseManager.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace HomeExpenseManager.Api.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "8.0.8");

        modelBuilder.Entity("HomeExpenseManager.Api.Entities.FinancialTransaction", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<long>("AmountInCents")
                .HasColumnType("INTEGER");

            b.Property<string>("Description")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("TEXT");

            b.Property<int>("PersonId")
                .HasColumnType("INTEGER");

            b.Property<TransactionType>("Type")
                .HasConversion(new EnumToStringConverter<TransactionType>())
                .HasMaxLength(20)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("PersonId");

            b.ToTable("Transactions", t =>
            {
                t.HasCheckConstraint("CK_Transactions_AmountInCents_Positive", "\"AmountInCents\" > 0");
                t.HasCheckConstraint("CK_Transactions_Description_NotBlank", "length(trim(\"Description\")) > 0");
                t.HasCheckConstraint("CK_Transactions_Type_Valid", "\"Type\" IN ('Expense', 'Income')");
            });
        });

        modelBuilder.Entity("HomeExpenseManager.Api.Entities.Person", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<int>("Age")
                .HasColumnType("INTEGER");

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(120)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.ToTable("People", t =>
            {
                t.HasCheckConstraint("CK_People_Age_NonNegative", "\"Age\" >= 0");
                t.HasCheckConstraint("CK_People_Name_NotBlank", "length(trim(\"Name\")) > 0");
            });
        });

        modelBuilder.Entity("HomeExpenseManager.Api.Entities.FinancialTransaction", b =>
        {
            b.HasOne("HomeExpenseManager.Api.Entities.Person", "Person")
                .WithMany("Transactions")
                .HasForeignKey("PersonId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Person");
        });

        modelBuilder.Entity("HomeExpenseManager.Api.Entities.Person", b =>
        {
            b.Navigation("Transactions");
        });
#pragma warning restore 612, 618
    }
}
