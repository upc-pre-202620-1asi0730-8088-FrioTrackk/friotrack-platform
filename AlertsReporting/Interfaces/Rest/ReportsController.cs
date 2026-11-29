using FrioTrack.Api.AlertsReporting.Application.QueryServices;
using FrioTrack.Api.AlertsReporting.Application.Ports;
using FrioTrack.Api.Interfaces;
using FrioTrack.Api.Shared.Application;
using Microsoft.AspNetCore.Mvc;
namespace FrioTrack.Api.AlertsReporting.Interfaces.Rest;
[ApiController,Route("api/reports")]
public sealed class ReportsController(IOperationalQueryService queries,RelationalWorkspaceService workspace,IReportDocumentRenderer renderer):ControllerBase {
    string ReportLanguage=>Request.Headers.AcceptLanguage.ToString().StartsWith("en",StringComparison.OrdinalIgnoreCase)?"en":"es";
    [EndpointSummary("Download the report for an authorized UTC month")]
    [EndpointDescription("Use month=2026-10, or omit month to use the current UTC month. Counts and readings are limited to the shipments visible in the signed-in account. Use Accept-Language: en for English; Spanish is the default.")]
    [HttpGet("monthly/pdf"),ProducesResponseType(typeof(FileContentResult),200,"application/pdf"),ProducesResponseType(typeof(ErrorResponse),400,"application/json"),ProducesResponseType(typeof(ErrorResponse),401,"application/json")]
    public async Task<IActionResult> Monthly([FromQuery]string? month){var summary=await queries.Monthly(Request.Headers.Authorization.ToString(),month);return File(renderer.Monthly(summary,ReportLanguage),"application/pdf","friotrack-monthly-"+summary.Month+".pdf");}
    [EndpointSummary("Download an existing thermal traceability report")]
    [EndpointDescription("Supply the report identifier returned when the report was created. The download uses the stored snapshot and the linked shipment's current permissions. Unknown or inaccessible reports return 404.")]
    [HttpGet("{id}/pdf"),ProducesResponseType(typeof(FileContentResult),200,"application/pdf"),ProducesResponseType(typeof(ErrorResponse),401,"application/json"),ProducesResponseType(typeof(ErrorResponse),404,"application/json")]
    public async Task<IActionResult> Thermal(string id)=>File(renderer.Shipment(await workspace.ReadReport(Request.Headers.Authorization.ToString(),id),ReportLanguage),"application/pdf","friotrack-thermal-report.pdf");
}
