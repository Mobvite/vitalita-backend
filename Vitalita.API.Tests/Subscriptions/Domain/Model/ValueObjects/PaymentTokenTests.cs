using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.Exceptions;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Tests.Subscriptions.Domain.Model.ValueObjects;

public class PaymentTokenTests
{
    private const string Token = "tkn_test_0CjjdWhFpEAZlxlz";

    [Theory]
    [InlineData("tkn_test_abc", PaymentMethod.CreditCard)]
    [InlineData("ype_test_abc", PaymentMethod.Yape)]
    public void MatchingPrefix_IsAccepted(string value, PaymentMethod method)
    {
        Assert.Equal(method, new PaymentToken(value, method).Method);
    }

    [Theory]
    [InlineData("ype_test_abc", PaymentMethod.CreditCard)]
    [InlineData("tkn_test_abc", PaymentMethod.Yape)]
    [InlineData("crd_test_abc", PaymentMethod.CreditCard)]
    public void OtherPrefix_IsRejected(string value, PaymentMethod method)
    {
        Assert.Throws<PaymentMethodMismatchException>(() => new PaymentToken(value, method));
    }

    [Fact]
    public void CommandsAndRequests_NeverPrintTheTokenOrTheEmail()
    {
        var token = new PaymentToken(Token, PaymentMethod.CreditCard);
        var requester = new Requester(1, Requester.CaregiverRole, "andrea@vitalita.test");

        var command = new CreatePaymentCommand(requester, 7, token).ToString();
        var request = new ChargeRequest(1990, "PEN", "andrea@vitalita.test", token, "Vitalita Pro Monthly", 7).ToString();

        Assert.DoesNotContain(Token, command);
        Assert.DoesNotContain(Token, request);
        Assert.DoesNotContain("andrea@vitalita.test", command);
        Assert.DoesNotContain("andrea@vitalita.test", request);
        Assert.Contains("SubscriptionId = 7", command);
    }
}
