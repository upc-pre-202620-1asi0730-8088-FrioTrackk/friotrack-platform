using FrioTrack.Api.Shared.Domain;

namespace FrioTrack.Api.Billing.Domain;

public sealed record SubscriptionPlan(string Id, string Name, decimal MonthlyPrice, string Currency);
public static class PlanCatalog {
    public static readonly SubscriptionPlan[] All = [new("basic", "Básico", 79m, "PEN"), new("pro", "Pro", 199m, "PEN")];
    public static SubscriptionPlan Find(string id) => All.SingleOrDefault(p => p.Id == id) ?? throw new DomainRuleException("requiredFields");
}
public sealed class SubscriptionOrder {
    public string Id { get; private set; } = "";
    public string OrganizationId { get; private set; } = "";
    public string UserId { get; private set; } = "";
    public string PlanId { get; private set; } = "";
    public string Period { get; private set; } = "month";
    public string Method { get; private set; } = "";
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "PEN";
    public string Status { get; private set; } = "pending";
    public bool Simulation { get; private set; } = true;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? PaidAt { get; private set; }
    public DateTimeOffset? ValidUntil { get; private set; }
    public long Version { get; private set; } = 1;
    private SubscriptionOrder() { }
    public SubscriptionOrder(string organizationId, string userId, string planId, string method, DateTimeOffset now, string period = "month") {
        var plan = PlanCatalog.Find(planId);
        Rules.Require(method is "card" or "yape" or "transfer", "requiredFields");
        Rules.Require(period is "month" or "year", "requiredFields");
        Id = Guid.NewGuid().ToString(); OrganizationId = organizationId; UserId = userId;
        PlanId = plan.Id; Period = period; Amount = plan.MonthlyPrice * (period == "year" ? 10 : 1); Method = method; CreatedAt = now;
    }
    public void Confirm(DateTimeOffset now) => Simulate("approved", now);
    public void Simulate(string outcome, DateTimeOffset now) {
        Rules.Require(outcome is "approved" or "rejected" or "pending", "requiredFields");
        if (Status == outcome) return;
        Rules.Require(Status == "pending", "staleShipment");
        Status = outcome; Version++;
        if (outcome == "approved") { PaidAt = now; ValidUntil = Period == "year" ? now.AddYears(1) : now.AddMonths(1); }
    }
}
