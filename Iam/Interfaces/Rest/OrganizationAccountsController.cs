using FrioTrack.Api.Iam.Application.CommandServices;
using FrioTrack.Api.Iam.Application.QueryServices;
using FrioTrack.Api.Interfaces;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
namespace FrioTrack.Api.Iam.Interfaces.Rest;
public sealed record AccountAccessResource(string Role,bool Enabled);
public sealed record AccountCreateResource(
    [Required, StringLength(90, MinimumLength=1)] string Name,
    [Required, EmailAddress, StringLength(140)] string Email,
    [Required, StringLength(100, MinimumLength=1)] string Organization,
    [Required, StringLength(128, MinimumLength=12)] string Password,
    [Required, RegularExpression("^(coordinator|cargo-client)$")] string Role="cargo-client");
[ApiController,Route("api/accounts")]
public sealed class OrganizationAccountsController(IAccountAccessCommandService commands,IAccountAccessQueryService queries):ControllerBase {
    [EndpointSummary("List accounts in the coordinator's organization")]
    [EndpointDescription("The coordinator receives account names, contact emails, roles and enabled status for their organization. Session tokens and credentials are excluded.")]
    [HttpGet,ProducesResponseType(typeof(OrganizationAccount[]),200),ProducesResponseType(typeof(ErrorResponse),401),ProducesResponseType(typeof(ErrorResponse),403)]
    public async Task<IActionResult> List()=>Ok(await queries.List(Request.Headers.Authorization.ToString()));
    [EndpointSummary("Read an account in the coordinator's organization")]
    [HttpGet("{id}"),ProducesResponseType(typeof(OrganizationAccount),200),ProducesResponseType(typeof(ErrorResponse),401),ProducesResponseType(typeof(ErrorResponse),403),ProducesResponseType(typeof(ErrorResponse),404)]
    public async Task<IActionResult> Get(string id){var account=await queries.Find(Request.Headers.Authorization.ToString(),id);return account is null?NotFound(new ErrorResponse("notFound","The requested account was not found.")):Ok(account);}
    [EndpointSummary("Create an account in the coordinator's organization")]
    [EndpointDescription("Only a coordinator may create a cargo-client or coordinator account. The new account stays in the coordinator's organization and receives no session until it signs in.")]
    [HttpPost,ProducesResponseType(typeof(OrganizationAccount),201),ProducesResponseType(typeof(ErrorResponse),400),ProducesResponseType(typeof(ErrorResponse),401),ProducesResponseType(typeof(ErrorResponse),403),ProducesResponseType(typeof(ErrorResponse),409)]
    public async Task<IActionResult> Create(AccountCreateResource resource){var account=await commands.Create(Request.Headers.Authorization.ToString(),resource.Name,resource.Email,resource.Organization,resource.Password,resource.Role);return Created($"/api/accounts/{account.Id}",account);}
    [EndpointSummary("Change role or enabled status for an organization account")]
    [EndpointDescription("Only a coordinator may set coordinator or cargo-client in the same organization. A change revokes the account's sessions. Self-lockout returns selfAccessChange, and promoting a client with assigned shipments returns assignedClientRole.")]
    [HttpPut("{id}/access"),ProducesResponseType(204),ProducesResponseType(typeof(ErrorResponse),400),ProducesResponseType(typeof(ErrorResponse),401),ProducesResponseType(typeof(ErrorResponse),403),ProducesResponseType(typeof(ErrorResponse),404),ProducesResponseType(typeof(ErrorResponse),409)]
    public async Task<IActionResult> Update(string id,AccountAccessResource resource){await commands.Update(Request.Headers.Authorization.ToString(),id,resource.Role,resource.Enabled);return NoContent();}
}
