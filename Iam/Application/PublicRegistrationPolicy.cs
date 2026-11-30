using FrioTrack.Api.Shared.Application;

namespace FrioTrack.Api.Iam.Application;

public static class PublicRegistrationPolicy {
    public const string CargoClientRole = "cargo-client";

    public static string ValidateRole(string? requestedRole) {
        if (string.IsNullOrEmpty(requestedRole) || requestedRole == CargoClientRole)
            return CargoClientRole;

        throw new ApiError("forbidden", 403);
    }
}
