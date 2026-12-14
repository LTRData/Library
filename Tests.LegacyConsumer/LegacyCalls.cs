using LTRData.Extensions.Async;
using LTRData.Extensions.Buffers;
using LTRData.Extensions.Compatibility;
using LTRData.Extensions.IO;
using LTRData.Extensions.Split;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
#if NETSTANDARD
using System.Net.Http;
#endif
using System.Threading;
using System.Threading.Tasks;

namespace LTRData.Extensions.Tests;

// Compile calls here so that the test host cannot bind them to newer framework APIs.
internal static class LegacyCalls
{
    internal static int Length(string? input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.Length;
    }

    internal static unsafe void CheckPointer(void* pointer) => ArgumentNullException.ThrowIfNull(pointer);

    internal static void RequireText(string? text)
    {
        ArgumentException.ThrowIfNullOrEmpty(text);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
    }

    internal static void CheckIndex(int index, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, count);
    }

    internal static void CheckBounds(int value)
    {
        ArgumentOutOfRangeException.ThrowIfZero(value);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, -3);
        ArgumentOutOfRangeException.ThrowIfLessThan(value, -1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1, "upper");
    }

    internal static void CheckSign<T>(T value) where T : struct, IComparable<T>
        => ArgumentOutOfRangeException.ThrowIfNegative(value);

    internal static void CheckDisposed(bool disposed, object instance)
        => ObjectDisposedException.ThrowIf(disposed, instance);

    internal static void CheckDisposed(bool disposed, Type type)
        => ObjectDisposedException.ThrowIf(disposed, type);

    internal static int[] Surround(IEnumerable<int> source) => source.Prepend(1).Append(3).ToArray();

    internal static int Minimum(IEnumerable<int> source) => source.MinBy(i => i);

    internal static string Trim(string text) => text.AsMemory().Trim("xy".AsSpan()).ToString();

#pragma warning disable CS0618 // This alias is the binary contract being exercised.
    internal static string FirstToken(string text) => text.AsMemory().Split(',').First().ToString();
#pragma warning restore CS0618

    internal static Task<string?> ReadLine(TextReader reader, CancellationToken token)
        => reader.ReadLineAsync(token).WaitAsync(token);

#if NETSTANDARD
    internal static async Task<string> ReadContent(string text)
    {
        using var content = new StringContent(text);
        return await content.ReadAsStringAsync(CancellationToken.None).ConfigureAwait(false);
    }
#endif
}
