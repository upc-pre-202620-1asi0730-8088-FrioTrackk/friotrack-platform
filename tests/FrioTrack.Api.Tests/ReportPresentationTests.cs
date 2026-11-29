using System.Text.Json.Nodes;
using FrioTrack.Api.AlertsReporting.Infrastructure;
using Xunit;
namespace FrioTrack.Api.Tests;
public sealed class ReportPresentationTests {
    static JsonObject Snapshot()=>JsonNode.Parse("""{"generatedAt":"2026-11-28T12:00:00Z","shipment":{"id":"FT-TEST","origin":"Ica","destination":"Lima","cargo":"Uva","status":"delivered","departure":"2026-11-27T10:00:00Z","arrival":"2026-11-28T10:00:00Z","minTemp":2,"maxTemp":6,"minHumidity":70,"maxHumidity":95,"readings":[],"history":[{"at":"2026-11-28T10:00:00Z","action":"correctiveAction","actor":"Coordinador","note":"Inspección del equipo"}]},"alerts":[{"at":"2026-11-27T12:00:00Z","type":"temperature","resolved":false,"acknowledged":true,"actions":[{"at":"2026-11-27T12:05:00Z","actor":"Coordinador","note":"Se revisó el equipo"}]}]}""")!.AsObject();
    [Fact] public void Traceability_summary_includes_ranges_and_distinguishes_acknowledgement_from_recovery(){var content=string.Join("\n",ReportPdfRenderer.ShipmentContent(Snapshot()));Assert.Contains("Estado: Entregado",content);Assert.Contains("2–6 °C",content);Assert.Contains("Atendida; sigue abierta",content);Assert.Contains("Se revisó el equipo",content);Assert.Contains("Sin lecturas registradas",content);Assert.DoesNotContain("correctiveAction",content);}
    [Fact] public void English_report_uses_english_operational_labels(){var content=string.Join("\n",ReportPdfRenderer.ShipmentContent(Snapshot(),"en"));Assert.Contains("Status: Delivered",content);Assert.Contains("Acknowledged; still open",content);Assert.Contains("No recorded readings",content);Assert.DoesNotContain("Estado:",content);}
}
