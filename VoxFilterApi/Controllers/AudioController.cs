using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VoxFilterApi.Models;

namespace VoxFilterApi.Controllers;

[ApiController]
[Route("api/audio")]
public class AudioController : ControllerBase
{
    private readonly string _uploads;
    private readonly string _outputs;

    public AudioController(IWebHostEnvironment environment)
    {
        var root = environment.ContentRootPath;
        _uploads = Path.Combine(root, "Uploads");
        _outputs = Path.Combine(root, "Outputs");
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile? file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { error = "No file uploaded." });
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not ".mp3" and not ".wav")
        {
            return BadRequest(new { error = "Only .mp3 and .wav files are supported." });
        }

        Directory.CreateDirectory(_uploads);

        var jobId = Guid.NewGuid().ToString("N");
        var path = Path.Combine(_uploads, $"{jobId}{ext}");

        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream);

        return Ok(new { jobId });
    }

    [HttpPost("process")]
    public IActionResult Process([FromBody] ProcessRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.JobId))
        {
            return BadRequest(new { error = "JobId is required." });
        }

        var inputFiles = Directory.Exists(_uploads)
            ? Directory.GetFiles(_uploads, $"{request.JobId}.*")
            : Array.Empty<string>();

        if (inputFiles.Length == 0)
        {
            return NotFound(new { error = "Input file not found for this JobId." });
        }

        Directory.CreateDirectory(_outputs);

        var input = inputFiles[0];
        var output = Path.Combine(_outputs, $"{request.JobId}_clean.mp3");
        var args = $"-i \"{input}\" -af \"highpass=f=200,lowpass=f=3000\" \"{output}\" -y";

        var processInfo = new ProcessStartInfo("ffmpeg", args)
        {
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = System.Diagnostics.Process.Start(processInfo);
        if (process is null)
        {
            return StatusCode(500, new { error = "Unable to start ffmpeg process." });
        }

        process.WaitForExit();
        var error = process.StandardError.ReadToEnd();

        if (process.ExitCode != 0)
        {
            return StatusCode(500, new { error = "ffmpeg failed.", details = error });
        }

        return Ok(new { status = "done" });
    }

    [HttpGet("result/{jobId}")]
    public IActionResult Result(string jobId)
    {
        var path = Path.Combine(_outputs, $"{jobId}_clean.mp3");
        if (!System.IO.File.Exists(path))
        {
            return NotFound(new { error = "Processed file not found." });
        }

        var stream = System.IO.File.OpenRead(path);
        return File(stream, "audio/mpeg", $"{jobId}_clean.mp3");
    }
}
