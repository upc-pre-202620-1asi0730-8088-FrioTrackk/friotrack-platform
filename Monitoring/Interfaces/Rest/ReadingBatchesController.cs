using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Nodes;
using FrioTrack.Api.Interfaces;
using FrioTrack.Api.Shared.Application;
using Microsoft.AspNetCore.Mvc;
namespace FrioTrack.Api.Monitoring.Interfaces.Rest;
public sealed record ReadingBatchResource([Required,MinLength(1),MaxLength(100)]ReadingRequest[] Readings);
[ApiController,Route("api/shipments/{id}/readings/batch")]
public sealed class ReadingBatchesController(RelationalWorkspaceService commands):ControllerBase {
    [EndpointSummary("Record an atomic batch of demonstration readings")]
    [EndpointDescription("A coordinator can record 1–100 chronological readings for an authorized shipment in transit. If any reading is invalid the entire batch is rejected. The readings retain demonstration provenance.")]
    [HttpPost,ProducesResponseType(typeof(MutationResponse),200),ProducesResponseType(typeof(ErrorResponse),400),ProducesResponseType(typeof(ErrorResponse),401),ProducesResponseType(typeof(ErrorResponse),403),ProducesResponseType(typeof(ErrorResponse),404)]
    public Task<JsonObject> Record(string id,ReadingBatchResource resource)=>commands.Command(Request.Headers.Authorization.ToString(),"addReadings",new JsonObject{["id"]=id,["readings"]=JsonSerializer.SerializeToNode(resource.Readings,RelationalWorkspaceService.Json)});
}
