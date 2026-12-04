using System.ComponentModel.DataAnnotations;

namespace Prost.Api.Common.Options;

[Options("RefreshToken")]
internal sealed record RefreshTokenOptions
{
    [Range(1, int.MaxValue)]
    public int ExpirationInDays { get; init; } = 30;
}
