namespace VoxFilterApi.Models;

public record ProcessRequest(
	string JobId,
	int? DenoiseStrength = null,
	int? EchoReduction = null,
	int? HighpassHz = null,
	int? LowpassHz = null
);
