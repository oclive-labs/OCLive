using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace OCLive.Infrastructure.Persistence;

internal sealed class UuidBinaryConverter : ValueConverter<Guid, byte[]>
{
    public static UuidBinaryConverter Instance { get; } = new();

    private UuidBinaryConverter()
        : base(
            id => Convert.FromHexString(id.ToString("N")),
            bytes => Guid.ParseExact(Convert.ToHexString(bytes), "N")
        ) { }
}
