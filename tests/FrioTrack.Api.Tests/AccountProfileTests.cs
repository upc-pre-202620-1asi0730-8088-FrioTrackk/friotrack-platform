using FrioTrack.Api.Iam.Domain;
using FrioTrack.Api.Shared.Domain;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class AccountProfileTests {
    [Theory]
    [InlineData("invalid-address", "es", "invalidProfile")]
    [InlineData("new@example.test", "fr", "invalidLanguage")]
    public void Invalid_profile_update_preserves_all_values(string email, string language, string expectedCode) {
        var account = new UserAccount("user", "org", "Demo User", "demo@example.test", "Demo Company", "cargo-client", "hash", "salt");

        var error = Assert.Throws<DomainRuleException>(() => account.Update("Changed name", email, "Changed company", language));

        Assert.Equal(expectedCode, error.Code);
        Assert.Equal(("Demo User", "demo@example.test", "Demo Company", "en"),
            (account.Name, account.Email, account.CompanyName, account.Language));
    }
}
