using System.Globalization;
using System.Text.Json.Nodes;
using FrioTrack.Api.AlertsReporting.Application;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace FrioTrack.Api.AlertsReporting.Infrastructure;

public sealed class ReportFontResolver : IFontResolver {
    public byte[] GetFont(string faceName)=>File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Resources","Fonts","FrioTrackSans-Regular.ttf"));
    public FontResolverInfo? ResolveTypeface(string familyName,bool bold,bool italic)=>familyName=="FrioTrack Sans"?new FontResolverInfo("FrioTrackSans-Regular"):null;
}
public sealed class ReportPdfRenderer : FrioTrack.Api.AlertsReporting.Application.Ports.IReportDocumentRenderer {
    public static void ConfigureFonts()=>GlobalFontSettings.FontResolver=new ReportFontResolver();
    static string Text(bool es,string spanish,string english)=>es?spanish:english;
    static string Value(JsonNode? item,string name)=>item?[name]?.ToString()??"";
    static string Number(decimal? value,bool es)=>value?.ToString("0.##",CultureInfo.InvariantCulture)??Text(es,"Sin datos","No data");
    static string Date(string value)=>DateTimeOffset.TryParse(value,CultureInfo.InvariantCulture,DateTimeStyles.None,out var at)?at.UtcDateTime.ToString("yyyy-MM-dd HH:mm 'UTC'",CultureInfo.InvariantCulture):value;
    static string Label(string code,bool es)=>code switch {
        "scheduled"=>Text(es,"Programado","Scheduled"),"in-transit"=>Text(es,"En tránsito","In transit"),"delivered"=>Text(es,"Entregado","Delivered"),"cancelled"=>Text(es,"Cancelado","Cancelled"),
        "temperature"=>Text(es,"Temperatura","Temperature"),"humidity"=>Text(es,"Humedad","Humidity"),"signal" or "offline"=>Text(es,"Comunicación","Communication"),
        "sampleReading"=>Text(es,"Lectura de demostración registrada","Demonstration reading recorded"),"correctiveAction"=>Text(es,"Atención registrada","Response recorded"),"incident"=>Text(es,"Incidencia registrada","Incident recorded"),
        "created" or "shipmentCreated"=>Text(es,"Envío programado","Shipment scheduled"),"updated"=>Text(es,"Envío actualizado","Shipment updated"),
        _=>code
    };
    public byte[] Monthly(MonthlySummary summary,string language="es") {
        var es=language!="en";
        var lines=new List<string>{Text(es,"Mes de salida (UTC): ","Departure month (UTC): ")+summary.Month,Text(es,"Generado: ","Generated: ")+Date(summary.GeneratedAt.ToString("O")),Notice(es),"",Text(es,"RESUMEN DE OPERACIONES","OPERATIONS SUMMARY"),$"{Text(es,"Envíos","Shipments")}: {summary.Shipments} | {Text(es,"En tránsito","In transit")}: {summary.InTransit} | {Text(es,"Entregados","Delivered")}: {summary.Delivered}",$"{Text(es,"Lecturas","Readings")}: {summary.Readings} | {Text(es,"Alertas térmicas","Thermal alerts")}: {summary.ThermalAlerts} | {Text(es,"Sin señal","Communication alerts")}: {summary.SignalAlerts} | {Text(es,"Abiertas","Open")}: {summary.OpenAlerts}","",Text(es,"COMPARACIÓN DE RUTAS","ROUTE COMPARISON")};
        foreach(var route in summary.Routes){lines.Add(route.Origin+" → "+route.Destination);lines.Add($"{Text(es,"Envíos","Shipments")}: {route.Shipments} | {Text(es,"Lecturas","Readings")}: {route.Readings} | {Text(es,"Alertas","Alerts")}: {route.Alerts} | {Text(es,"Abiertas","Open")}: {route.OpenAlerts}");lines.Add($"{Text(es,"Temperatura: mínimo / promedio / máximo","Temperature: minimum / average / maximum")}: {Number(route.MinimumTemperature,es)} / {Number(route.AverageTemperature,es)} / {Number(route.MaximumTemperature,es)} °C");lines.Add("");}
        if(summary.Routes.Length==0)lines.Add(Text(es,"No existen envíos asignados con salida en este mes.","No assigned shipments depart in this month."));
        lines.Add(Text(es,"Las métricas incluyen las lecturas e incidencias de los envíos con salida en ese mes. Los promedios no estiman intervalos sin datos.","Metrics include recorded readings and incidents for shipments departing in this month. Averages do not estimate periods without data."));
        return Render(Text(es,"Informe ejecutivo mensual","Monthly executive report"),lines);
    }
    static string Notice(bool es)=>Text(es,OperationalReporting.Notice,"Demonstration readings. Missing readings or alerts do not establish cold-chain compliance.");
    public static string[] ShipmentContent(JsonObject snapshot,string language="es") {
        var es=language!="en";var shipment=snapshot["shipment"]!.AsObject();
        var lines=new List<string>{Text(es,"Envío: ","Shipment: ")+Value(shipment,"id"),Text(es,"Ruta: ","Route: ")+Value(shipment,"origin")+" → "+Value(shipment,"destination"),Text(es,"Carga: ","Cargo: ")+Value(shipment,"cargo"),Text(es,"Estado: ","Status: ")+Label(Value(shipment,"status"),es),Text(es,"Salida prevista: ","Scheduled departure: ")+Date(Value(shipment,"departure")),Text(es,"Llegada prevista: ","Scheduled arrival: ")+Date(Value(shipment,"arrival")),Text(es,"Generado: ","Generated: ")+Date(Value(snapshot,"generatedAt")),Notice(es),"",Text(es,"RANGOS CONFIGURADOS","CONFIGURED RANGES"),$"{Text(es,"Temperatura","Temperature")}: {Value(shipment,"minTemp")}–{Value(shipment,"maxTemp")} °C | {Text(es,"Humedad","Humidity")}: {Value(shipment,"minHumidity")}–{Value(shipment,"maxHumidity")} %","",Text(es,"LECTURAS REGISTRADAS","RECORDED READINGS")};
        foreach(var reading in shipment["readings"]!.AsArray())lines.Add($"{Date(Value(reading,"at"))} | {Value(reading,"temperature")} °C | {Value(reading,"humidity")} % HR");
        if(shipment["readings"]!.AsArray().Count==0)lines.Add(Text(es,"Sin lecturas registradas.","No recorded readings."));
        lines.Add("");lines.Add(Text(es,"ALERTAS Y ATENCIÓN","ALERTS AND RESPONSES"));
        var alerts=snapshot["alerts"]?.AsArray()??[];
        foreach(var alert in alerts){
            var resolved=alert!["resolved"]?.GetValue<bool>()==true;var acknowledged=alert["acknowledged"]?.GetValue<bool>()==true;
            lines.Add($"{Date(Value(alert,"at"))} | {Label(Value(alert,"type"),es)} | {Text(es,"Estado","Status")}: {(resolved?Text(es,"Resuelta","Resolved"):acknowledged?Text(es,"Atendida; sigue abierta","Acknowledged; still open"):Text(es,"Abierta","Open"))}");
            foreach(var action in alert["actions"]?.AsArray()??[])lines.Add($"{Date(Value(action,"at"))} | {Value(action,"actor")}: {Value(action,"note")}");
        }
        if(alerts.Count==0)lines.Add(Text(es,"Sin alertas registradas en esta copia.","No alerts recorded in this snapshot."));
        lines.Add("");lines.Add(Text(es,"HISTORIAL DEL ENVÍO","SHIPMENT HISTORY"));
        foreach(var item in shipment["history"]!.AsArray())lines.Add($"{Date(Value(item,"at"))} | {Label(Value(item,"action"),es)} | {Value(item,"actor")} | {Value(item,"note")}");
        return lines.ToArray();
    }
    public byte[] Shipment(JsonObject snapshot,string language="es")=>Render(language=="en"?"Traceability report":"Informe de trazabilidad",ShipmentContent(snapshot,language));
    static IEnumerable<string> WrapTokens(string line,XFont font,XGraphics graphics,double width) {
        foreach(var word in line.Replace('\r',' ').Replace('\n',' ').Split(' ')){
            if(graphics.MeasureString(word,font).Width<=width){yield return word;continue;}
            var fragment="";
            foreach(var symbol in word.EnumerateRunes()){
                var next=fragment+symbol;
                if(fragment.Length>0&&graphics.MeasureString(next,font).Width>width){yield return fragment;fragment=symbol.ToString();}else fragment=next;
            }
            if(fragment.Length>0)yield return fragment;
        }
    }
    public static byte[] Render(string title,IEnumerable<string> lines) {
        using var doc=new PdfDocument();doc.Info.Title="FríoTrack — "+title;doc.Info.Author="BlackStartup";
        var font=new XFont("FrioTrack Sans",10,XFontStyleEx.Regular);var heading=new XFont("FrioTrack Sans",18,XFontStyleEx.Regular);XGraphics? graphics=null;double y=0;int number=0;PdfPage page=null!;
        void NewPage(){graphics?.Dispose();page=doc.AddPage();page.Size=PdfSharp.PageSize.A4;graphics=XGraphics.FromPdfPage(page);number++;graphics.DrawString("FríoTrack",heading,XBrushes.DarkBlue,new XPoint(42,46));graphics.DrawString(title,font,XBrushes.Black,new XPoint(42,67));graphics.DrawLine(XPens.LightGray,42,80,page.Width.Point-42,80);graphics.DrawString("BlackStartup | "+number,font,XBrushes.Gray,new XPoint(42,page.Height.Point-28));y=104;}
        NewPage();
        foreach(var line in lines){
            var words=WrapTokens(line,font,graphics!,page.Width.Point-84);var current="";
            foreach(var word in words){var candidate=current.Length==0?word:current+" "+word;if(graphics!.MeasureString(candidate,font).Width>page.Width.Point-84&&current.Length>0){if(y>page.Height.Point-65)NewPage();graphics!.DrawString(current,font,XBrushes.Black,new XPoint(42,y));y+=15;current=word;}else current=candidate;}
            if(y>page.Height.Point-65)NewPage();graphics!.DrawString(current,font,XBrushes.Black,new XPoint(42,y));y+=line.Length==0?9:17;
        }
        graphics!.Dispose();using var output=new MemoryStream();doc.Save(output,false);return output.ToArray();
    }
}
