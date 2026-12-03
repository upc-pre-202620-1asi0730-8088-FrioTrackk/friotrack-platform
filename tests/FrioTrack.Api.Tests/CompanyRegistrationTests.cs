using FrioTrack.Api.Iam.Application;
using FrioTrack.Api.Shared.Application;
using FrioTrack.Api.Shared.Domain;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class CompanyRegistrationTests {
    [Fact]
    public void Identical_company_names_do_not_join_an_existing_organization() {
        var first = CompanyRegistration.NewOrganization("Cold Transport");
        var second = CompanyRegistration.NewOrganization("Cold Transport");
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(first.Name, second.Name);
    }

    [Theory, InlineData("basic"), InlineData("pro")]
    public void Catalog_plans_allow_company_registration(string plan) =>
        CompanyRegistration.Validate("a-valid-password",true,plan);

    [Fact]
    public void Unknown_plans_cannot_create_a_company() =>
        Assert.Throws<DomainRuleException>(() => CompanyRegistration.Validate("a-valid-password",true,"enterprise"));

    [Fact]
    public void Consent_is_required_before_creating_a_company() =>
        Assert.Equal("requiredConsent",Assert.Throws<ApiError>(() => CompanyRegistration.Validate("a-valid-password",false,"basic")).Code);

    [Fact]
    public void Short_passwords_cannot_create_a_company() =>
        Assert.Equal("invalidPassword",Assert.Throws<ApiError>(() => CompanyRegistration.Validate("short",true,"basic")).Code);
}
