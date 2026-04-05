using System.Diagnostics;
using System.Globalization;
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

        // Denoise + gate tail attenuation to reduce room echo while preserving voice clarity.
        var strength = Math.Clamp(request.DenoiseStrength ?? 35, 0, 100);
        var echoReduction = Math.Clamp(request.EchoReduction ?? 55, 0, 100);
        var highpass = Math.Clamp(request.HighpassHz ?? 70, 20, 400);
        var lowpass = Math.Clamp(request.LowpassHz ?? 12000, 4500, 18000);

        var denoiseS = 0.4 + (strength * 0.026); // 0 -> 0.4, 100 -> 3.0
        var denoiseP = 0.004 + (strength * 0.00008); // 0 -> 0.004, 100 -> 0.012
        var gateThreshold = -50.0 + (echoReduction * 0.2); // 0 -> -50 dB, 100 -> -30 dB
        var gateRatio = 2.0 + (echoReduction * 0.05); // 0 -> 2:1, 100 -> 7:1

        var denoiseSText = denoiseS.ToString("0.000", CultureInfo.InvariantCulture);
        var denoisePText = denoiseP.ToString("0.000", CultureInfo.InvariantCulture);
        var gateThresholdText = gateThreshold.ToString("0.0", CultureInfo.InvariantCulture);
        var gateRatioText = gateRatio.ToString("0.0", CultureInfo.InvariantCulture);
        var filter =
            $"highpass=f={highpass}," +
            $"anlmdn=s={denoiseSText}:p={denoisePText}:m=11:r=15," +
            $"agate=threshold={gateThresholdText}dB:ratio={gateRatioText}:attack=15:release=220:makeup=1," +
            $"lowpass=f={lowpass}," +
            "alimiter=limit=0.95";

        var args = $"-i \"{input}\" -af \"{filter}\" -c:a libmp3lame -b:a 320k \"{output}\" -y";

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
