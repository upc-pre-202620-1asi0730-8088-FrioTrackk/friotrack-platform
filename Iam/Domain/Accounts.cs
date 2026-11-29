using System.Text.RegularExpressions;
using FrioTrack.Api.Shared.Domain;
namespace FrioTrack.Api.Iam.Domain;

public sealed class Organization {
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
}
public sealed class UserAccount {
    public string Id { get; private set; } = "";
    public string OrganizationId { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string CompanyName { get; private set; } = "";
    public string Role { get; private set; } = "cargo-client";
    public string Language { get; private set; } = "en";
    public string PasswordHash { get; private set; } = "";
    public string PasswordSalt { get; private set; } = "";
    public bool Enabled { get; private set; } = true;
    private UserAccount() { }
    public UserAccount(string id, string organizationId, string name, string email, string companyName, string role, string hash, string salt) {
        Id = id; OrganizationId = organizationId; Rules.Require(role is "coordinator" or "cargo-client", "forbidden"); Role = role; PasswordHash = hash; PasswordSalt = salt; Update(name, email, companyName, "en");
    }
    public void Update(string name, string email, string companyName, string? language) {
        var updatedName = Rules.Text(name, 90, "invalidProfile");
        var updatedCompany = Rules.Text(companyName, 100, "invalidProfile");
        var updatedEmail = Rules.Text(email, 140, "invalidProfile").ToLowerInvariant();
        Rules.Require(Regex.IsMatch(updatedEmail, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"), "invalidProfile");
        Rules.Require(language is null or "en" or "es", "invalidLanguage");

        Name = updatedName;
        CompanyName = updatedCompany;
        Email = updatedEmail;
        Language = language ?? Language;
    }
    public void ChangePassword(string hash, string salt) { PasswordHash=Rules.Text(hash,256,"invalidPassword"); PasswordSalt=Rules.Text(salt,256,"invalidPassword"); }
    public void SetAccess(string role, bool enabled) { Rules.Require(role is "coordinator" or "cargo-client","forbidden"); Role=role; Enabled=enabled; }
}
public sealed class AuthSession {
    public string TokenHash { get; set; } = "";
    public string UserId { get; set; } = "";
    public DateTimeOffset ExpiresAt { get; set; }
}
public sealed class PasswordResetToken {
    public string Id { get; set; } = "";
    public string UserId { get; set; } = "";
    public string TokenHash { get; set; } = "";
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
}
