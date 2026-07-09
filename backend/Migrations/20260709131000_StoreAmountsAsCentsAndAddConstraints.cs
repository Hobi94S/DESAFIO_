using HomeExpenseManager.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeExpenseManager.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20260709131000_StoreAmountsAsCentsAndAddConstraints")]
public partial class StoreAmountsAsCentsAndAddConstraints : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            PRAGMA foreign_keys = OFF;

            CREATE TABLE "People_new" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_People" PRIMARY KEY AUTOINCREMENT,
                "Name" TEXT NOT NULL,
                "Age" INTEGER NOT NULL,
                CONSTRAINT "CK_People_Age_NonNegative" CHECK ("Age" >= 0),
                CONSTRAINT "CK_People_Name_NotBlank" CHECK (length(trim("Name")) > 0)
            );

            INSERT INTO "People_new" ("Id", "Name", "Age")
            SELECT "Id", "Name", "Age"
            FROM "People";

            CREATE TABLE "Transactions_new" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Transactions" PRIMARY KEY AUTOINCREMENT,
                "Description" TEXT NOT NULL,
                "AmountInCents" INTEGER NOT NULL,
                "Type" TEXT NOT NULL,
                "PersonId" INTEGER NOT NULL,
                CONSTRAINT "FK_Transactions_People_PersonId" FOREIGN KEY ("PersonId") REFERENCES "People_new" ("Id") ON DELETE CASCADE,
                CONSTRAINT "CK_Transactions_AmountInCents_Positive" CHECK ("AmountInCents" > 0),
                CONSTRAINT "CK_Transactions_Description_NotBlank" CHECK (length(trim("Description")) > 0),
                CONSTRAINT "CK_Transactions_Type_Valid" CHECK ("Type" IN ('Expense', 'Income'))
            );

            INSERT INTO "Transactions_new" ("Id", "Description", "AmountInCents", "Type", "PersonId")
            SELECT "Id",
                   "Description",
                   CAST(ROUND("Amount" * 100, 0) AS INTEGER),
                   "Type",
                   "PersonId"
            FROM "Transactions";

            DROP TABLE "Transactions";
            DROP TABLE "People";

            ALTER TABLE "People_new" RENAME TO "People";
            ALTER TABLE "Transactions_new" RENAME TO "Transactions";

            CREATE INDEX "IX_Transactions_PersonId" ON "Transactions" ("PersonId");

            PRAGMA foreign_keys = ON;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotSupportedException(
            "This migration cannot be safely reverted because the previous schema stored monetary values using SQLite numeric affinity instead of integer cents.");
    }
}
