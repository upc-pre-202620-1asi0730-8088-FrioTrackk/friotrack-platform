using System.ComponentModel.DataAnnotations;
using FrioTrack.Api.Billing.Application;
using FrioTrack.Api.Billing.Domain;
using Microsoft.AspNetCore.Mvc;
using FrioTrack.Api.AlertsReporting.Infrastructure;

namespace FrioTrack.Api.Billing.Interfaces.Rest;
public sealed record CheckoutRequest([Required] string PlanId, [Required] string Method, string Period = "month");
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
        var order = await service.Create(Request.Headers.Authorization.ToString(), input.PlanId, input.Method, input.Period);
        return Created("/api/billing/orders/" + order.Id, order);
    }
    [HttpPost("orders/{id}/confirmation"), EndpointSummary("Confirm a subscription for the signed-in coordinator's organization")]
    [EndpointDescription("Idempotent academic checkout. The server selects the result, amount and validity. No payment credentials or bank authorizations are collected. The persisted simulation flag remains true.")]
    public async Task<SubscriptionOrder> Confirm(string id) => await service.Confirm(Request.Headers.Authorization.ToString(), id);
    [HttpPost("orders/{id}/simulation"), EndpointSummary("Simulate an approved, rejected or pending payment")]
    [EndpointDescription("Academic simulation only. Terminal results cannot be changed. Repeated identical outcomes preserve the original validity period. Organization ownership is checked on the server.")]
    public async Task<SubscriptionOrder> Simulate(string id, SimulationRequest input) => await service.Simulate(Request.Headers.Authorization.ToString(), id, input.Outcome);
    [HttpGet("orders/{id}/receipt.pdf"), EndpointSummary("Download a clearly marked demonstration payment receipt")]
    [ProducesResponseType(typeof(FileContentResult), 200, "application/pdf")]
    public async Task<IActionResult> Receipt(string id) {
        var order = await service.Find(Request.Headers.Authorization.ToString(), id);
        var es = !Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase);
        var lines = new[] { es ? "Documento informativo de suscripción. Sin valor fiscal." : "Subscription information document. Not a tax document.",
            "ID: " + order.Id, "Plan: " + order.PlanId, (es ? "Importe del plan: " : "Plan amount: ") + order.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " PEN",
            (es ? "Periodo: " : "Period: ") + order.Period,
            (es ? "Forma de pago seleccionada: " : "Selected payment method: ") + order.Method, (es ? "Estado de suscripción: " : "Subscription status: ") + order.Status,
            (es ? "Fecha UTC: " : "UTC date: ") + order.CreatedAt.ToString("O"),
            (es ? "Vigente hasta: " : "Valid until: ") + (order.ValidUntil?.ToString("O") ?? "—") };
        return File(ReportPdfRenderer.Render(es ? "Confirmación de suscripción" : "Subscription confirmation", lines), "application/pdf", "friotrack-subscription.pdf");
    }
}
