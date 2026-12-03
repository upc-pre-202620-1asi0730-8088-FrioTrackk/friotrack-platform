using FrioTrack.Api.Billing.Domain;
using FrioTrack.Api.Shared.Domain;
using Xunit;

namespace FrioTrack.Api.Tests;
public sealed class SubscriptionOrderTests {
    static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
    [Theory, InlineData("basic", 79), InlineData("pro", 199)]
    public void Amount_is_selected_from_the_catalog(string plan, decimal amount) {
        var order = new SubscriptionOrder("org", "user", plan, "card", Now);
        Assert.Equal(amount, order.Amount); Assert.True(order.Simulation); Assert.Equal("PEN", order.Currency);
    }
    [Theory, InlineData("card"), InlineData("yape"), InlineData("transfer")]
    public void Approved_payment_grants_one_calendar_month(string method) {
        var order = new SubscriptionOrder("org", "user", "basic", method, Now);
        order.Simulate("approved", Now); order.Simulate("approved", Now.AddDays(5));
        Assert.Equal(Now.AddMonths(1), order.ValidUntil); Assert.Equal(Now, order.PaidAt);
    }
    [Fact] public void Rejection_cannot_be_changed_to_approval() {
        var order = new SubscriptionOrder("org", "user", "basic", "card", Now);
        order.Simulate("rejected", Now);
        Assert.Null(order.ValidUntil); Assert.Throws<DomainRuleException>(() => order.Simulate("approved", Now));
    }
    [Theory, InlineData("unknown", "card"), InlineData("basic", "cash")]
    public void Invalid_catalog_values_are_rejected(string plan, string method) => Assert.Throws<DomainRuleException>(() => new SubscriptionOrder("org", "user", plan, method, Now));
    [Fact] public void Pending_order_does_not_grant_a_subscription() {
        var order = new SubscriptionOrder("org", "user", "pro", "yape", Now);
        order.Simulate("pending", Now); Assert.Null(order.ValidUntil);
        Assert.Throws<DomainRuleException>(() => order.Simulate("paid", Now));
    }
    [Fact] public void Annual_checkout_charges_ten_months_and_grants_a_calendar_year() {
        var order = new SubscriptionOrder("org","user","pro","yape",Now,"year");
        order.Confirm(Now);
        order.Confirm(Now.AddDays(2));
        Assert.Equal(1990m,order.Amount);
        Assert.Equal(Now.AddYears(1),order.ValidUntil);
        Assert.Equal(Now,order.PaidAt);
        Assert.Equal(2,order.Version);
        Assert.True(order.Simulation);
    }
    [Fact] public void Invalid_period_does_not_create_an_order() =>
        Assert.Throws<DomainRuleException>(() => new SubscriptionOrder("org","user","basic","card",Now,"week"));
}
