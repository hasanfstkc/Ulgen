using System.Security.Cryptography;

namespace Ulgen.Core.Domain.Utilities;

public static class SequentialGuidGenerator
{
    public static Guid Create()
    {
        Span<byte> guidBytes = stackalloc byte[16];
        RandomNumberGenerator.Fill(guidBytes);
        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        Span<byte> timestampBytes = stackalloc byte[8];
        BitConverter.TryWriteBytes(timestampBytes, timestamp);
        if (BitConverter.IsLittleEndian) timestampBytes.Reverse();
        timestampBytes.Slice(2, 6).CopyTo(guidBytes);
        return new Guid(guidBytes);
    }
}