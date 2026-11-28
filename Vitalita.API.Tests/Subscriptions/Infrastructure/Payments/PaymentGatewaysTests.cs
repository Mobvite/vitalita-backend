using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Infrastructure.Payments.Culqi.Configuration;
using Vitalita.API.Subscriptions.Infrastructure.Payments.Culqi.Services;
using Vitalita.API.Subscriptions.Infrastructure.Payments.Simulated;

namespace Vitalita.API.Tests.Subscriptions.Infrastructure.Payments;

public class PaymentGatewaysTests
{
    private const string FakeSecretKey = "sk_test_unit_tests_only";

    private static ChargeRequest Request(string token = "tkn_test_0CjjdWhFpEAZlxlz") =>
        new(1990, "PEN", "andrea@vitalita.test", new PaymentToken(token, PaymentMethod.CreditCard),
            "Vitalita Pro Monthly", 7);

    private static (CulqiPaymentGateway Gateway, StubHandler Handler) Culqi(HttpStatusCode status, string body)
    {
        var handler = new StubHandler(status, body);
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.culqi.com/v2/") };
        var settings = Options.Create(new CulqiSettings { SecretKey = FakeSecretKey });
        return (new CulqiPaymentGateway(client, settings, NullLogger<CulqiPaymentGateway>.Instance), handler);
    }

    [Fact]
    public async Task Culqi_SendsTheChargeInTheDocumentedFormat()
    {
        var (gateway, handler) = Culqi(HttpStatusCode.Created, """{"object":"charge","id":"chr_test_abc"}""");

        var result = await gateway.ChargeAsync(Request());

        Assert.Equal(ChargeResult.Approved("chr_test_abc"), result);
        var sent = handler.Request!;
        Assert.Equal(HttpMethod.Post, sent.Method);
        Assert.Equal("https://api.culqi.com/v2/charges", sent.RequestUri!.ToString());
        Assert.Equal("Bearer", sent.Headers.Authorization!.Scheme);
        Assert.Equal(FakeSecretKey, sent.Headers.Authorization.Parameter);

        using var body = JsonDocument.Parse(handler.Body!);
        var root = body.RootElement;
        Assert.Equal(JsonValueKind.Number, root.GetProperty("amount").ValueKind);
        Assert.Equal(1990, root.GetProperty("amount").GetInt32());
        Assert.Equal("PEN", root.GetProperty("currency_code").GetString());
        Assert.Equal("andrea@vitalita.test", root.GetProperty("email").GetString());
        Assert.Equal("tkn_test_0CjjdWhFpEAZlxlz", root.GetProperty("source_id").GetString());
        Assert.Equal("7", root.GetProperty("metadata").GetProperty("subscription_id").GetString());
    }

    [Fact]
    public async Task Culqi_CardError_IsDeclinedWithTheUserMessage()
    {
        var (gateway, _) = Culqi(HttpStatusCode.PaymentRequired, """
            {"object":"error","type":"card_error","charge_id":"chr_test_x","code":"card_declined",
             "decline_code":"insufficient_funds","merchant_message":"Fondos insuficientes.",
             "user_message":"Su tarjeta no tiene fondos suficientes."}
            """);

        var result = await gateway.ChargeAsync(Request());

        Assert.Equal(ChargeOutcome.Declined, result.Outcome);
        Assert.Equal("chr_test_x", result.TransactionId);
        Assert.Equal("Su tarjeta no tiene fondos suficientes.", result.UserMessage);
        Assert.Equal("insufficient_funds", result.Code);
    }

    [Fact]
    public async Task Culqi_InvalidToken_IsDeclinedWithoutCharge()
    {
        var (gateway, _) = Culqi(HttpStatusCode.BadRequest, """
            {"object":"error","type":"parameter_error","code":"invalid_token",
             "merchant_message":"El token ya fue usado.","user_message":"Vuelve a ingresar los datos de tu tarjeta."}
            """);

        var result = await gateway.ChargeAsync(Request());

        Assert.Equal(ChargeOutcome.Declined, result.Outcome);
        Assert.Null(result.TransactionId);
        Assert.Equal("invalid_token", result.Code);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, """{"object":"error","type":"authentication_error"}""")]
    [InlineData(HttpStatusCode.InternalServerError, "oops")]
    [InlineData(HttpStatusCode.Created, "{}")]
    [InlineData(HttpStatusCode.BadRequest, "not json")]
    public async Task Culqi_TechnicalFailures_AreUnavailable(HttpStatusCode status, string body)
    {
        var (gateway, _) = Culqi(status, body);

        Assert.Equal(ChargeOutcome.Unavailable, (await gateway.ChargeAsync(Request())).Outcome);
    }

    [Fact]
    public async Task Culqi_3DSecureRequired_IsDeclined()
    {
        var (gateway, _) = Culqi(HttpStatusCode.OK, """{"action_code":"REVIEW"}""");

        var result = await gateway.ChargeAsync(Request());

        Assert.Equal(ChargeOutcome.Declined, result.Outcome);
        Assert.Equal("3ds_required", result.Code);
    }

    [Fact]
    public async Task Culqi_NetworkError_IsUnavailable()
    {
        var client = new HttpClient(new ThrowingHandler()) { BaseAddress = new Uri("https://api.culqi.com/v2/") };
        var gateway = new CulqiPaymentGateway(client, Options.Create(new CulqiSettings { SecretKey = FakeSecretKey }),
            NullLogger<CulqiPaymentGateway>.Instance);

        Assert.Equal(ChargeOutcome.Unavailable, (await gateway.ChargeAsync(Request())).Outcome);
    }

    [Fact]
    public async Task Simulator_ApprovesEverythingExceptTheRejectedTestCard()
    {
        var simulator = new SimulatedPaymentGateway(NullLogger<SimulatedPaymentGateway>.Instance);

        var approved = await simulator.ChargeAsync(Request("tkn_sim_4111111111111111"));
        var rejected = await simulator.ChargeAsync(Request("tkn_sim_" + SimulatedPaymentGateway.RejectedCard));

        Assert.Equal(ChargeOutcome.Approved, approved.Outcome);
        Assert.StartsWith("chr_sim_", approved.TransactionId);
        Assert.Equal(ChargeOutcome.Declined, rejected.Outcome);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("sk_test_abc", true)]
    [InlineData("sk_live_abc", true)]
    [InlineData("pk_test_abc", false)]
    [InlineData("abc", false)]
    public void Settings_AcceptOnlySecretKeys(string? key, bool valid)
    {
        Assert.Equal(valid, new CulqiSettings { SecretKey = key }.IsValid());
    }

    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }

    private sealed class ThrowingHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            throw new HttpRequestException("connection refused");
    }
}
