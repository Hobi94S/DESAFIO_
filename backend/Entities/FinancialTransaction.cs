using System.ComponentModel.DataAnnotations.Schema;
using HomeExpenseManager.Api.Utils;

namespace HomeExpenseManager.Api.Entities;

public sealed class FinancialTransaction
{
    public int Id { get; set; }

    public string Description { get; set; } = string.Empty;

    public long AmountInCents { get; private set; }

    [NotMapped]
    public decimal Amount
    {
        get => Money.FromCents(AmountInCents);
        set => AmountInCents = Money.ToCents(value);
    }

    public TransactionType Type { get; set; }

    public int PersonId { get; set; }

    public Person Person { get; set; } = null!;
}
