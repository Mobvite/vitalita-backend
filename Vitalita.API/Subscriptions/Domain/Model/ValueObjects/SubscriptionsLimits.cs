namespace Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Lengths, sizes and formats shared by the Subscriptions aggregates, resources and columns.
/// </summary>
public static class SubscriptionsLimits
{
    /// <summary>Maximum length of a plan name.</summary>
    public const int PlanNameMaxLength = 50;

    /// <summary>Maximum length of the enum columns.</summary>
    public const int EnumMaxLength = 20;

    /// <summary>Precision of the money columns (<c>decimal(8,2)</c>).</summary>
    public const int MoneyPrecision = 8;

    /// <summary>Scale of the money columns (<c>decimal(8,2)</c>).</summary>
    public const int MoneyScale = 2;

    /// <summary>Maximum length of a gateway transaction identifier (<c>chr_...</c>).</summary>
    public const int TransactionIdMaxLength = 100;

    /// <summary>Maximum length of a Culqi token.</summary>
    public const int PaymentTokenMaxLength = 100;

    /// <summary>A Culqi card (<c>tkn_</c>) or Yape (<c>ype_</c>) token, for example <c>tkn_test_0CjjdWhFpEAZlxlz</c>.</summary>
    public const string PaymentTokenPattern = "^(tkn|ype)_[A-Za-z0-9_]+$";

    /// <summary>Currency of every plan and charge (Peruvian sol).</summary>
    public const string Currency = "PEN";
}
