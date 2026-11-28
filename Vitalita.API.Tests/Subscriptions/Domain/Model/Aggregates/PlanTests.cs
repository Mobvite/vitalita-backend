using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace Vitalita.API.Tests.Subscriptions.Domain.Model.Aggregates;

public class PlanTests
{
    [Theory]
    [InlineData("0", 0)]
    [InlineData("19.90", 1990)]
    [InlineData("59.90", 5990)]
    [InlineData("199", 19900)]
    [InlineData("599", 59900)]
    public void AmountInCents_IsThePriceInCentimos(string text, int cents)
    {
        var price = decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
        var plan = new Plan(9, "Test", PlanType.Pro, price, BillingPeriod.Monthly, 1, 1, 1, false, false);

        Assert.Equal(cents, plan.AmountInCents);
        Assert.Equal(price == 0, plan.IsFree);
    }

    [Fact]
    public void PeriodEndFrom_AddsOneCalendarMonthOrYear()
    {
        var monthly = new Plan(9, "M", PlanType.Pro, 1, BillingPeriod.Monthly, 1, 1, 1, false, false);
        var annual = new Plan(10, "A", PlanType.Pro, 1, BillingPeriod.Annual, 1, 1, 1, false, false);
        var start = new DateTime(2026, 1, 31, 10, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateTime(2026, 2, 28, 10, 0, 0, DateTimeKind.Utc), monthly.PeriodEndFrom(start));
        Assert.Equal(new DateTime(2027, 1, 31, 10, 0, 0, DateTimeKind.Utc), annual.PeriodEndFrom(start));
    }

    [Fact]
    public void Constructor_RejectsNegativeValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Plan(9, "X", PlanType.Pro, -1, BillingPeriod.Monthly, 1, 1, 1, false, false));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Plan(9, "X", PlanType.Pro, 1, BillingPeriod.Monthly, 1, -1, 1, false, false));
        Assert.Throws<ArgumentException>(() =>
            new Plan(9, " ", PlanType.Pro, 1, BillingPeriod.Monthly, 1, 1, 1, false, false));
    }

    [Fact]
    public void SeedPlans_MatchTheFrontendCatalog()
    {
        var plans = ModelBuilderExtensions.SeedPlans;

        Assert.Equal([1, 2, 3, 4, 5], plans.Select(plan => plan.Id));
        Assert.Equal([0m, 19.90m, 199m, 59.90m, 599m], plans.Select(plan => plan.Price));
        Assert.Equal(
            [BillingPeriod.Monthly, BillingPeriod.Monthly, BillingPeriod.Annual, BillingPeriod.Monthly, BillingPeriod.Annual],
            plans.Select(plan => plan.BillingPeriod));
        Assert.Equal([2, 5, 5, null, null], plans.Select(plan => plan.MaxFamilyMembers));
        Assert.All(plans, plan => Assert.True(plan.Active));
    }
}
