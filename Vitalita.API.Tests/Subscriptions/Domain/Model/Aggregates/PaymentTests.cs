using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Tests.Subscriptions.Domain.Model.Aggregates;

public class PaymentTests
{
    private static readonly DateTime Now = new(2026, 11, 27, 15, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Approved_KeepsTheTransaction()
    {
        var payment = Payment.Approved(1, 19.90m, PaymentMethod.CreditCard, " chr_test_123 ", Now);

        Assert.Equal(PaymentStatus.Approved, payment.Status);
        Assert.Equal("chr_test_123", payment.TransactionId);
        Assert.Equal(19.90m, payment.Amount);
        Assert.Equal(Now, payment.PaidAt);
    }

    [Fact]
    public void Approved_RequiresATransaction()
    {
        Assert.Throws<ArgumentException>(() => Payment.Approved(1, 19.90m, PaymentMethod.CreditCard, "", Now));
    }

    [Fact]
    public void Rejected_MayHaveNoTransaction()
    {
        var payment = Payment.Rejected(1, 19.90m, PaymentMethod.Yape, "  ", Now);

        Assert.Equal(PaymentStatus.Rejected, payment.Status);
        Assert.Null(payment.TransactionId);
    }

    [Fact]
    public void AmountMustBePositive()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Payment.Rejected(1, 0, PaymentMethod.CreditCard, null, Now));
    }
}
