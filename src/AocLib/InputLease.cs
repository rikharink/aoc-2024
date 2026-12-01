using System.Buffers;
using System.Text;

namespace AocLib;

/// <summary>
/// Puzzel-input als bytes in een geleende buffer uit de <see cref="ArrayPool{T}"/>.
/// Geef hem na gebruik terug met <see cref="Dispose"/>; daarna is <see cref="Span"/> ongeldig.
/// </summary>
public readonly struct InputLease : IDisposable
{
    private readonly byte[]? _buffer;
    private readonly int _length;

    private InputLease(byte[] buffer, int length)
    {
        _buffer = buffer;
        _length = length;
    }

    public ReadOnlySpan<byte> Span => _buffer.AsSpan(0, _length);

    public static InputLease FromFile(string path)
    {
        using var handle = File.OpenHandle(path);
        var length = checked((int)RandomAccess.GetLength(handle));
        var buffer = ArrayPool<byte>.Shared.Rent(length);
        var read = 0;
        while (read < length)
        {
            var n = RandomAccess.Read(handle, buffer.AsSpan(read, length - read), read);
            if (n == 0) break;
            read += n;
        }
        return new InputLease(buffer, read);
    }

    public static InputLease FromString(string input)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(input.Length));
        var length = Encoding.UTF8.GetBytes(input, buffer);
        return new InputLease(buffer, length);
    }

    public void Dispose()
    {
        if (_buffer is not null) ArrayPool<byte>.Shared.Return(_buffer);
    }
}
