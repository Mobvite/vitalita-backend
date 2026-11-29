using System.Net;
using Vitalita.API.IntegrationTests.Infrastructure;

namespace Vitalita.API.IntegrationTests;

/// <summary>Subscriptions (TS09): /subscriptions.</summary>
public sealed class SubscriptionsEndpointsTests(VitalitaApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task CreateSubscription_WithAPlanThatDoesNotExist_Returns404()
    {
        var caregiver = await Given.CaregiverAsync("subs-caregiver");

        var response = (await Api.PostAsync("/subscriptions", new { planId = 999 }, caregiver.Token))
            .ShouldBe(HttpStatusCode.NotFound);

        Assert.Equal("The plan was not found.", response.Str("message"));
    }
}
