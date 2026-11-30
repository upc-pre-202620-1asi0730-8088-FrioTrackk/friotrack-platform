using FrioTrack.Api.Iam.Application;
using FrioTrack.Api.Shared.Application;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class PublicRegistrationPolicyTests {
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("cargo-client")]
    public void Anonymous_registration_always_resolves_to_cargo_client(string? requestedRole) {
        Assert.Equal(PublicRegistrationPolicy.CargoClientRole,
            PublicRegistrationPolicy.ValidateRole(requestedRole));
    }

    [Theory]
    [InlineData("coordinator")]
    [InlineData("admin")]
    [InlineData("Cargo-Client")]
    public void Anonymous_registration_rejects_role_escalation(string requestedRole) {
        var error = Assert.Throws<ApiError>(() => PublicRegistrationPolicy.ValidateRole(requestedRole));

        Assert.Equal("forbidden", error.Code);
        Assert.Equal(403, error.Status);
    }
}
