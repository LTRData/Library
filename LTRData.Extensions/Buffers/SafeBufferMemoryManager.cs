#if NET46_OR_GREATER || NETSTANDARD || NETCOREAPP

using LTRData.Extensions.Compatibility;
using System;
using System.Buffers;
using System.Runtime.InteropServices;

namespace LTRData.Extensions.Buffers;

internal sealed class SafeBufferMemoryManager<T>(SafeBuffer safeBuffer, bool ownsBuffer) : MemoryManager<T> where T : unmanaged
{
    private bool _disposed;

    public unsafe int Count => (int)(safeBuffer.ByteLength / (ulong)sizeof(T));

    public override unsafe Span<T> GetSpan()
    {
        ObjectDisposedException.ThrowIf(_disposed || safeBuffer.IsClosed, this);

        return new((T*)safeBuffer.DangerousGetHandle(), Count);
    }

    public override unsafe MemoryHandle Pin(int elementIndex = 0)
    {
        ObjectDisposedException.ThrowIf(_disposed || safeBuffer.IsClosed, this);

        ArgumentOutOfRangeException.ThrowIfNegative(elementIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(elementIndex, Count);

        byte* pointer = null;

        safeBuffer.AcquirePointer(ref pointer);

        return new(pointer: ((T*)pointer) + elementIndex, handle: default, pinnable: this);
    }

    public override void Unpin()
    {
        safeBuffer.ReleasePointer();
    }

    protected override void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing && ownsBuffer)
            {
                safeBuffer.Dispose();
            }

            _disposed = true;
        }
    }

    public override unsafe string ToString()
        => $"{typeof(T).Name} 0x{safeBuffer.DangerousGetHandle():x}[{Count}]";
}

#endif
