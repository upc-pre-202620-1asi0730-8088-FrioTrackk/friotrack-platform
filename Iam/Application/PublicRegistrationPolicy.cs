using FrioTrack.Api.Shared.Application;

namespace FrioTrack.Api.Iam.Application;

/// <summary>
/// Rules for the anonymous registration route. Coordinator accounts are
/// provisioned by an authenticated coordinator and never by this public form.
/// </summary>
public static class PublicRegistrationPolicy {
    public const string CargoClientRole = "cargo-client";

    public static string ValidateRole(string? requestedRole) {
        if (string.IsNullOrEmpty(requestedRole) || requestedRole == CargoClientRole)
            return CargoClientRole;

        throw new ApiError("forbidden", 403);
    }
}
