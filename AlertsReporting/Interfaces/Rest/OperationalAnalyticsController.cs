using FrioTrack.Api.AlertsReporting.Application;
using FrioTrack.Api.AlertsReporting.Application.QueryServices;
using Microsoft.AspNetCore.Mvc;
namespace FrioTrack.Api.AlertsReporting.Interfaces.Rest;
[ApiController,Route("api")]
public sealed class OperationalAnalyticsController(IOperationalQueryService queries):ControllerBase {
    [EndpointSummary("Summarize shipments by departure month")]
    [EndpointDescription("Use a UTC month in yyyy-MM format, for example 2026-10. Defaults to the current UTC month. The last supported month is 9999-11. Results are scoped to shipments visible to the current account.")]
    [HttpGet("analytics/monthly"),ProducesResponseType(typeof(MonthlySummary),200),ProducesResponseType(400),ProducesResponseType(401)]
    public Task<MonthlySummary> Monthly([FromQuery]string? month)=>queries.Monthly(Request.Headers.Authorization.ToString(),month);
    [EndpointSummary("Summarize shipments by departure quarter")]
    [EndpointDescription("Supply a year from 2000 to 2100 and a quarter from 1 to 4, for example year=2026&quarter=4. Results are scoped to shipments visible to the current account.")]
    [HttpGet("analytics/quarterly"),ProducesResponseType(typeof(QuarterlySummary),200),ProducesResponseType(400),ProducesResponseType(401)]
    public Task<QuarterlySummary> Quarterly([FromQuery]int year,[FromQuery]int quarter)=>queries.Quarterly(Request.Headers.Authorization.ToString(),year,quarter);
    [EndpointSummary("List shipment audit events")]
    [EndpointDescription("Use a UTC month or supply both from and to for a range of up to 366 days. The start is inclusive and the end is exclusive. An explicit range takes precedence over the month. The optional actor filter matches names without regard to case.")]
    [HttpGet("audit"),ProducesResponseType(typeof(AuditEntry[]),200),ProducesResponseType(400),ProducesResponseType(401)]
    public Task<AuditEntry[]> Audit([FromQuery]string? month,[FromQuery]DateTimeOffset? from,[FromQuery]DateTimeOffset? to,[FromQuery]string? actor)=>queries.Audit(Request.Headers.Authorization.ToString(),month,from,to,actor);
}
