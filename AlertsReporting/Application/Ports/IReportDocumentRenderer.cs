using System.Text.Json.Nodes;
namespace FrioTrack.Api.AlertsReporting.Application.Ports;
public interface IReportDocumentRenderer {
    byte[] Monthly(MonthlySummary summary,string language="es");
    byte[] Shipment(JsonObject snapshot,string language="es");
}
