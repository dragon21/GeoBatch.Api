using GeoBatch.Api.Interfaces;
using GeoBatch.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GeoBatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeoController : ControllerBase
{
    private readonly IGeoService _geoService;
    private readonly IBatchQueue _batchQueue;
    private readonly LinkGenerator _links;

    public GeoController(IGeoService geoService, IBatchQueue batchQueue, LinkGenerator links)
    {
        _geoService = geoService;
        _batchQueue = batchQueue;
        _links = links;
    }

    /// <summary>
    /// Lookup a single IP via freegeoip.app
    /// </summary>
    [HttpGet("{ip}")]
    [ProducesResponseType(typeof(GeoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSingle(string ip, CancellationToken ct)
    {
        if (!IPAddress.TryParse(ip, out _))
            return BadRequest("Invalid IP.");

        var resp = await _geoService.GetSingleIPAsync(ip, ct);
        if (resp is null) return NotFound();
        return Ok(resp);
    }

    /// <summary>
    /// Start a background batch geolocation of a list of IPs.
    /// </summary>
    [HttpPost("batch")]
    [ProducesResponseType(typeof(BatchCreateResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBatch([FromBody] BatchRequest request, CancellationToken ct)
    {
        if (request?.Ips is null || request.Ips.Count == 0)
            return BadRequest("Provide a non-empty IP list.");

        var batchId = await _geoService.CreateBatchAsync(request.Ips, ct);
        _batchQueue.Enqueue(batchId);

        var statusUrl = _links.GetUriByAction(HttpContext, action: nameof(GetBatchStatus), controller: "Geo", values: new { id = batchId });
        var payload = new BatchCreateResponse(batchId, statusUrl ?? $"api/geo/batch/{batchId}");
        return Accepted(payload);
    }

    /// <summary>
    /// Get the status of a batch (progress + ETA).
    /// </summary>
    [HttpGet("batch/{id:guid}")]
    [ProducesResponseType(typeof(BatchStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBatchStatus([FromRoute] Guid id, CancellationToken ct)
    {
        var job = await _geoService.GetBatchAsync(id, ct);
        if (job is null) return NotFound();

        var (etaUtc, secondsRemaining) = _geoService.EstimateEta(job);

        var resp = new BatchStatusResponse(
            batchId: job.Id,
            status: job.Status.ToString(),
            completed: job.CompletedCount,
            total: job.TotalCount,
            failed: job.FailedCount,
            progress: $"{job.CompletedCount + job.FailedCount}/{job.TotalCount}",
            etaUtc: etaUtc,
            secondsRemaining: secondsRemaining
        );

        return Ok(resp);
    }
}
