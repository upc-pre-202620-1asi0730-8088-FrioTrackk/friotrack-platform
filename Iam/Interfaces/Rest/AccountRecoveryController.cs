using System.ComponentModel.DataAnnotations;
using FrioTrack.Api.Iam.Application.CommandServices;
using FrioTrack.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace FrioTrack.Api.Iam.Interfaces.Rest;
public sealed record ForgotPasswordResource([Required,EmailAddress,MaxLength(140)]string Email);
public sealed record ResetPasswordResource([Required,MinLength(64),MaxLength(64)]string Token,[Required,MinLength(12),MaxLength(128)]string Password);
public sealed record RecoveryRequestAccepted(string Message);
[ApiController,Route("api/auth"),AllowAnonymous,EnableRateLimiting("auth")]
public sealed class AccountRecoveryController(IAccountSecurityCommandService commands):ControllerBase {
    [EndpointSummary("Request a password recovery message")]
    [EndpointDescription("Submit an email address. With recovery configured, the 202 response is identical for enabled, disabled and unknown accounts. Delivery status is not disclosed.")]
    [HttpPost("forgot-password"),ProducesResponseType(typeof(RecoveryRequestAccepted),202),ProducesResponseType(typeof(ErrorResponse),400),ProducesResponseType(typeof(ErrorResponse),503),ProducesResponseType(429)]
    public async Task<IActionResult> RequestRecovery(ForgotPasswordResource resource,CancellationToken cancellationToken){await commands.RequestReset(resource.Email,cancellationToken);return Accepted(new RecoveryRequestAccepted("If an enabled account exists, a recovery message will be sent."));}
    [EndpointSummary("Reset a password using a recovery link")]
    [EndpointDescription("Submit the 64-character hexadecimal token and a password of 12–128 characters. An expired, used or unknown token returns invalidResetToken. Success consumes the token and revokes existing sessions.")]
    [HttpPost("reset-password"),ProducesResponseType(204),ProducesResponseType(typeof(ErrorResponse),400),ProducesResponseType(429)]
    public async Task<IActionResult> Reset(ResetPasswordResource resource,CancellationToken cancellationToken){await commands.Reset(resource.Token,resource.Password,cancellationToken);return NoContent();}
}
