using System.ComponentModel.DataAnnotations;
using FrioTrack.Api.Billing.Application;
using FrioTrack.Api.Billing.Domain;
using Microsoft.AspNetCore.Mvc;
using FrioTrack.Api.AlertsReporting.Infrastructure;

namespace FrioTrack.Api.Billing.Interfaces.Rest;
public sealed record CheckoutRequest([Required] string PlanId, [Required] string Method);
public sealed record SimulationRequest([Required] string Outcome);

[ApiController, Route("api/billing")]
public sealed class SubscriptionsController(SubscriptionService service) : ControllerBase {
    [HttpGet("plans"), EndpointSummary("List monthly demonstration subscription plans in PEN")]
    public object Plans() => new { simulation = true, period = "month", plans = PlanCatalog.All, methods = new[] { "card", "yape", "transfer" } };
    [HttpGet("orders"), EndpointSummary("List the coordinator organization's demonstration orders")]
    public async Task<SubscriptionOrder[]> Orders() => await service.List(Request.Headers.Authorization.ToString());
    [HttpGet("orders/{id}"), EndpointSummary("Read a demonstration order in the coordinator organization")]
    public async Task<SubscriptionOrder> Find(string id) => await service.Find(Request.Headers.Authorization.ToString(), id);
    [HttpPost("orders"), EndpointSummary("Create a demonstration order with a server-calculated price")]
    [EndpointDescription("Coordinator only. No charge is made and no payment credentials are collected. Choose basic/pro and card/yape/transfer.")]
    public async Task<IActionResult> Create(CheckoutRequest input) {
        var order = await service.Create(Request.Headers.Authorization.ToString(), input.PlanId, input.Method);
        return Created("/api/billing/orders/" + order.Id, order);
    }
    [HttpPost("orders/{id}/simulation"), EndpointSummary("Simulate an approved, rejected or pending payment")]
    [EndpointDescription("Academic simulation only. Terminal results cannot be changed. Repeated identical outcomes preserve the original validity period. Organization ownership is checked on the server.")]
    public async Task<SubscriptionOrder> Simulate(string id, SimulationRequest input) => await service.Simulate(Request.Headers.Authorization.ToString(), id, input.Outcome);
    [HttpGet("orders/{id}/receipt.pdf"), EndpointSummary("Download a clearly marked demonstration payment receipt")]
    [ProducesResponseType(typeof(FileContentResult), 200, "application/pdf")]
    public async Task<IActionResult> Receipt(string id) {
        var order = await service.Find(Request.Headers.Authorization.ToString(), id);
        var es = !Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase);
        var lines = new[] { es ? "SIMULACIÓN ACADÉMICA - SIN VALOR FISCAL - NO SE REALIZÓ NINGÚN COBRO" : "ACADEMIC SIMULATION - NOT A TAX DOCUMENT - NO CHARGE WAS MADE",
            "ID: " + order.Id, "Plan: " + order.PlanId, (es ? "Importe de prueba: " : "Test amount: ") + order.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " PEN",
            (es ? "Medio simulado: " : "Simulated method: ") + order.Method, (es ? "Resultado: " : "Outcome: ") + order.Status,
            (es ? "Fecha UTC: " : "UTC date: ") + order.CreatedAt.ToString("O"),
            (es ? "Vigencia de prueba hasta: " : "Test validity until: ") + (order.ValidUntil?.ToString("O") ?? "—") };
        return File(ReportPdfRenderer.Render(es ? "Comprobante de demostración" : "Demonstration receipt", lines), "application/pdf", "friotrack-demo-receipt.pdf");
    }
}
