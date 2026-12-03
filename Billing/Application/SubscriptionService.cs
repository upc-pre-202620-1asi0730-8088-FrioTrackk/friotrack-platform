using FrioTrack.Api.Billing.Domain;
using FrioTrack.Api.Shared.Application;
using FrioTrack.Api.Shared.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace FrioTrack.Api.Billing.Application;

public sealed class SubscriptionService(FrioTrackDbContext db, RelationalWorkspaceService workspace) {
    async Task<FrioTrack.Api.Iam.Domain.UserAccount> Coordinator(string authorization) {
        var actor = await workspace.Account(authorization);
        if (actor.Role != "coordinator") throw new ApiError("forbidden", 403);
        return actor;
    }
    public async Task<SubscriptionOrder[]> List(string authorization) {
        var actor = await Coordinator(authorization);
        return await db.SubscriptionOrders.AsNoTracking().Where(o => o.OrganizationId == actor.OrganizationId).OrderByDescending(o => o.CreatedAt).Take(50).ToArrayAsync();
    }
    public async Task<SubscriptionOrder> Create(string authorization, string planId, string method, string period = "month") {
        var actor = await Coordinator(authorization);
        var order = new SubscriptionOrder(actor.OrganizationId, actor.Id, planId, method, DateTimeOffset.UtcNow, period);
        db.SubscriptionOrders.Add(order); await db.SaveChangesAsync(); return order;
    }
    public async Task<SubscriptionOrder> Find(string authorization, string id) {
        var actor = await Coordinator(authorization);
        return await db.SubscriptionOrders.AsNoTracking().SingleOrDefaultAsync(o => o.Id == id && o.OrganizationId == actor.OrganizationId) ?? throw new ApiError("notFound", 404);
    }
    public async Task<SubscriptionOrder> Simulate(string authorization, string id, string outcome) {
        var actor = await Coordinator(authorization);
        var order = await db.SubscriptionOrders.SingleOrDefaultAsync(o => o.Id == id && o.OrganizationId == actor.OrganizationId) ?? throw new ApiError("notFound", 404);
        order.Simulate(outcome, DateTimeOffset.UtcNow);
        await db.SaveChangesAsync(); return order;
    }
    public async Task<SubscriptionOrder> Confirm(string authorization, string id) {
        var actor = await Coordinator(authorization);
        var order = await db.SubscriptionOrders.SingleOrDefaultAsync(o => o.Id == id && o.OrganizationId == actor.OrganizationId) ?? throw new ApiError("notFound",404);
        order.Confirm(DateTimeOffset.UtcNow);
        await db.SaveChangesAsync();
        return order;
    }
}
