using FrioTrack.Api.Billing.Domain;
using FrioTrack.Api.Iam.Domain;
using FrioTrack.Api.Shared.Application;

namespace FrioTrack.Api.Iam.Application;

public static class CompanyRegistration {
    public static void Validate(string password, bool consent, string planId) {
        if (password.Length is < 12 or > 128) throw new ApiError("invalidPassword");
        if (!consent) throw new ApiError("requiredConsent");
        PlanCatalog.Find(planId);
    }

    public static Organization NewOrganization(string name) => new() {
        Id = "organization-" + Guid.NewGuid(),
        Name = FrioTrack.Api.Shared.Domain.Rules.Text(name, 100, "invalidProfile")
    };
}
