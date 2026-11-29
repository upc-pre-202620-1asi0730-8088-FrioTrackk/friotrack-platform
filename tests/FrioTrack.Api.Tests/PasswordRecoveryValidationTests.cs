using FrioTrack.Api.Iam.Application;
using FrioTrack.Api.Shared.Application;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class PasswordRecoveryValidationTests {
    [Fact]
    public async Task Rejects_a_non_hex_token_before_accessing_persistence() {
        var service = new AccountSecurityService(null!, null!, null!, null!, null!);

        var error = await Assert.ThrowsAsync<ApiError>(() =>
            service.Reset(new string('g', 64), "example-password", CancellationToken.None));

        Assert.Equal("invalidResetToken", error.Code);
        Assert.Equal(400, error.Status);
    }
}
