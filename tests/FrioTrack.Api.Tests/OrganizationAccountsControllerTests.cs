using FrioTrack.Api.Iam.Application.CommandServices;
using FrioTrack.Api.Iam.Application.QueryServices;
using FrioTrack.Api.Iam.Interfaces.Rest;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class OrganizationAccountsControllerTests {
    [Fact]
    public void Account_creation_resource_rejects_short_password_and_unknown_role() {
        var resource = new AccountCreateResource("Name", "person@example.test", "Organization", "short", "administrator");
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllers();
        using var provider = services.BuildServiceProvider();
        var context = new ActionContext(new DefaultHttpContext { RequestServices = provider }, new RouteData(), new ActionDescriptor());
        provider.GetRequiredService<IObjectModelValidator>().Validate(context, null, "", resource);

        Assert.False(context.ModelState.IsValid);
        Assert.Contains(nameof(AccountCreateResource.Password), context.ModelState.Keys);
        Assert.Contains(nameof(AccountCreateResource.Role), context.ModelState.Keys);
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
        public Task<OrganizationAccount?> Find(string authorization,string id) => Task.FromResult<OrganizationAccount?>(null);
    }
}
