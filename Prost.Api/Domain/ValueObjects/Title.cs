using Prost.Api.Domain.ErrorOr;
using Prost.Api.Domain.Primitives;
using System.Text.RegularExpressions;

namespace Prost.Api.Domain.ValueObjects;

internal sealed partial record Title : ValueObject<string>
{
    public const int MaxLength = 256;

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpaceRegex { get; }

    private Title(string value) : base(value) { }

    public static ErrorOr<Title> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Empty;
        }
        value = WhiteSpaceRegex.Replace(value.Trim(), " ");

        if (value.Length > MaxLength)
        {
            return Errors.MaxLength;
        }
        return new Title(value);
    }
}
