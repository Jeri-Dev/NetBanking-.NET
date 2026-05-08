using System;
using System.Collections.Generic;

namespace NetBanking.Entities;

public partial class Transaction
{
    public Guid Id { get; set; }

    public Guid? FromAccountId { get; set; }

    public Guid? ToAccountId { get; set; }

    public string TransactionType { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? Reference { get; set; }

    public string Status { get; set; } = null!;

    public DateTime TransactionDate { get; set; }

    public virtual Account? FromAccount { get; set; }
}
