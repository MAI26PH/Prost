using Prost.Api.Common.Options;

namespace Prost.Api.Data.Seeding;

internal sealed partial class AccountSeeder
{
    [Options("Account")]
    internal sealed record Options
    {
        public string? Email { get; init; }
        public string? Password { get; init; }
    }
}
