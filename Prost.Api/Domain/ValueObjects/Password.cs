using Prost.Api.Domain.ErrorOr;
using Prost.Api.Domain.Primitives;
using System.Text;

namespace Prost.Api.Domain.ValueObjects;

internal sealed partial record Password : ValueObject<string>
{
    public const int MinLength = 8;
    public const int MaxByteCount = 72;

    private Password(string value) : base(value) { }

    public static ErrorOr<Password> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Empty;
        }
        var errors = new List<Error>();

        if (value.Length < MinLength)
        {
            errors.Add(Errors.MinLength);
        }
        if (Encoding.UTF8.GetByteCount(value) > MaxByteCount)
        {
            errors.Add(Errors.MaxByteCount);
        }
        if (value.Any(char.IsWhiteSpace))
        {
            errors.Add(Errors.WhiteSpace);
        }
        if (errors.Count > 0) return errors;

        return new Password(value);
    }
}
