using FrioTrack.Api.Iam.Application.CommandServices;
using FrioTrack.Api.Iam.Application.QueryServices;
using FrioTrack.Api.Iam.Interfaces.Rest;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class OrganizationAccountsControllerTests {
    [Fact]
    public void Account_creation_resource_rejects_short_password_and_unknown_role() {
        var resource = new AccountCreateResource("Name", "person@example.test", "Organization", "short", "administrator");
        var results = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(resource, new ValidationContext(resource), results, true);

        Assert.False(valid);
        Assert.Contains(results, error => error.MemberNames.Contains(nameof(AccountCreateResource.Password)));
        Assert.Contains(results, error => error.MemberNames.Contains(nameof(AccountCreateResource.Role)));
    }

    [Fact]
    public async Task Coordinator_account_creation_returns_created_account_location() {
        var commands = new RecordingAccountCommands();
        var controller = new OrganizationAccountsController(commands, new EmptyAccountQueries()) {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        controller.Request.Headers.Authorization = "Bearer coordinator-session";

        var result = await controller.Create(new AccountCreateResource(
            "New Coordinator", "new@example.test", "Cold Chain Demo", "a-secure-password", "coordinator"));

        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal("/api/accounts/account-1", created.Location);
        Assert.Equal("coordinator", Assert.IsType<OrganizationAccount>(created.Value).Role);
        Assert.Equal(("Bearer coordinator-session", "New Coordinator", "new@example.test", "Cold Chain Demo", "a-secure-password", "coordinator"), commands.LastRequest);
    }

    sealed class RecordingAccountCommands : IAccountAccessCommandService {
        public (string Authorization, string Name, string Email, string Organization, string Password, string Role) LastRequest { get; private set; }
        public Task<OrganizationAccount> Create(string authorization, string name, string email, string organization, string password, string role) {
            LastRequest = (authorization, name, email, organization, password, role);
            return Task.FromResult(new OrganizationAccount("account-1", name, email, role, true));
        }
        public Task Update(string authorization, string id, string role, bool enabled) => Task.CompletedTask;
    }

    sealed class EmptyAccountQueries : IAccountAccessQueryService {
        public Task<OrganizationAccount[]> List(string authorization) => Task.FromResult(Array.Empty<OrganizationAccount>());
    }
}
