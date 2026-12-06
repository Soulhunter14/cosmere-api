using Cross.Security;
using Messages.Transcripcion.In;
using Messages.Transcripcion.Out;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Transcripcion;

namespace API.Controllers;

/// <summary>
/// «Transcripción» of the GM screen: what is heard on the call where the session is recorded, and the notes taken from it. A
/// script outside the app sends the lines with the GM's token while the table plays; the screen reads them every few seconds.
/// GM only.
/// </summary>
[ApiController]
[Authorize]
[Route("campaigns/{campaignId:long}/gm-screen/transcripcion")]
public class TranscripcionController(ITranscripcionService transcripcionService) : ControllerBase
{
    /// <summary>The lines after <c>despuesDe</c> (an id), oldest first; without it, the last ones.</summary>
    [HttpGet]
    public async Task<ActionResult<List<TranscriptLineResponse>>> List(long campaignId, [FromQuery] long? despuesDe)
        => Ok(await transcripcionService.ListAsync(campaignId, JwtHelper.GetUserId(User), despuesDe));

    [HttpPost]
    public async Task<ActionResult<AddTranscriptLinesResponse>> Add(long campaignId, [FromBody] AddTranscriptLinesRequest request)
        => Ok(await transcripcionService.AddAsync(campaignId, request, JwtHelper.GetUserId(User)));

    /// <summary>Changes the state of a note (taken to the log, discarded, pending again).</summary>
    [HttpPatch("{lineId:long}")]
    public async Task<ActionResult<TranscriptLineResponse>> SetEstado(long campaignId, long lineId, [FromBody] UpdateTranscriptLineRequest request)
        => Ok(await transcripcionService.SetEstadoAsync(campaignId, lineId, request, JwtHelper.GetUserId(User)));

    [HttpDelete]
    public async Task<IActionResult> Clear(long campaignId)
    {
        await transcripcionService.ClearAsync(campaignId, JwtHelper.GetUserId(User));
        return NoContent();
    }
}
