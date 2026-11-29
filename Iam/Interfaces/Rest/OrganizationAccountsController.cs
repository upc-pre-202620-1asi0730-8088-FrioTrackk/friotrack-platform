using FrioTrack.Api.Iam.Application.CommandServices;
using FrioTrack.Api.Iam.Application.QueryServices;
using FrioTrack.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace FrioTrack.Api.Iam.Interfaces.Rest;
public sealed record AccountAccessResource(string Role,bool Enabled);
[ApiController,Route("api/accounts")]
public sealed class OrganizationAccountsController(IAccountAccessCommandService commands,IAccountAccessQueryService queries):ControllerBase {
    [EndpointSummary("List accounts in the coordinator's organization")]
    [EndpointDescription("The coordinator receives account names, contact emails, roles and enabled status for their organization. Session tokens and credentials are excluded.")]
    [HttpGet,ProducesResponseType(typeof(OrganizationAccount[]),200),ProducesResponseType(typeof(ErrorResponse),401),ProducesResponseType(typeof(ErrorResponse),403)]
    public async Task<IActionResult> List()=>Ok(await queries.List(Request.Headers.Authorization.ToString()));
    [EndpointSummary("Change role or enabled status for an organization account")]
    [EndpointDescription("Only a coordinator may set coordinator or cargo-client in the same organization. A change revokes the account's sessions. Self-lockout returns selfAccessChange, and promoting a client with assigned shipments returns assignedClientRole.")]
    [HttpPut("{id}/access"),ProducesResponseType(204),ProducesResponseType(typeof(ErrorResponse),400),ProducesResponseType(typeof(ErrorResponse),401),ProducesResponseType(typeof(ErrorResponse),403),ProducesResponseType(typeof(ErrorResponse),404),ProducesResponseType(typeof(ErrorResponse),409)]
    public async Task<IActionResult> Update(string id,AccountAccessResource resource){await commands.Update(Request.Headers.Authorization.ToString(),id,resource.Role,resource.Enabled);return NoContent();}
}
