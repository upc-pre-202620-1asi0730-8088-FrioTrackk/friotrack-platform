using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using FrioTrack.Api.AlertsReporting.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace FrioTrack.Api.Interfaces;
[ApiController, Route("api/legal")]
public sealed class LegalController : ControllerBase {
    [HttpGet("terms.pdf"), EndpointSummary("Download the current terms and privacy conditions as PDF")]
    [ProducesResponseType(typeof(FileContentResult), 200, "application/pdf")]
    public IActionResult Terms() {
        var language = Request.Headers.AcceptLanguage.ToString().StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "es";
        var content = JsonSerializer.Deserialize<Dictionary<string, string>>(System.IO.File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Resources", "terms.json")))![language];
        var lines = Regex.Replace(content, "</(?:p|h2|section)>", "\n", RegexOptions.IgnoreCase).Split('\n').Select(line => WebUtility.HtmlDecode(Regex.Replace(line, "<[^>]+>", "")).Trim()).Where(line => line.Length > 0);
        return File(ReportPdfRenderer.Render(language == "en" ? "Terms and conditions" : "Términos y condiciones", lines), "application/pdf", "friotrack-terms-and-conditions.pdf");
    }
}
