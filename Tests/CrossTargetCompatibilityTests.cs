using LTRData.Extensions.Buffers;
using LTRData.Extensions.Compatibility;
using LTRData.Extensions.Formatting;
using LTRData.Extensions.Split;
using LTRData.Geodesy.Positions;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Xunit;

namespace LTRData.Extensions.Tests;

public class CrossTargetCompatibilityTests
{
    [Fact]
    public void GuardCallsRetainArgumentNamesAndNullableFlow()
    {
        Assert.Equal(3, LegacyCalls.Length("abc"));
        Assert.Throws<ArgumentNullException>("input", () => LegacyCalls.Length(null));
        Assert.Throws<ArgumentNullException>("text", () => LegacyCalls.RequireText(null));
        Assert.Throws<ArgumentException>("text", () => LegacyCalls.RequireText(""));
        Assert.Throws<ArgumentException>("text", () => LegacyCalls.RequireText(" \t\u2003"));
        LegacyCalls.RequireText(" x ");

        // A modern caller should select the framework guard when one exists.
        Action<object?, string?> guard = ArgumentNullException.ThrowIfNull;
#if NETCOREAPP
        Assert.Equal(typeof(ArgumentNullException), guard.Method.DeclaringType);
#else
        Assert.Equal(typeof(Compatibility.ExceptionExtensions), guard.Method.DeclaringType);
#endif
    }

    [Fact]
    public unsafe void PointerGuardRetainsParameterName()
    {
        int value = 0;
        LegacyCalls.CheckPointer(&value);
        Assert.Throws<ArgumentNullException>("pointer", () => LegacyCalls.CheckPointer(null));
    }

    [Fact]
    public void GuardCallsRetainBoundsAndActualValues()
    {
        LegacyCalls.CheckIndex(0, 1);
        Assert.Throws<ArgumentOutOfRangeException>("count", () => LegacyCalls.CheckIndex(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>("index", () => LegacyCalls.CheckIndex(-1, 3));
        Assert.Throws<ArgumentOutOfRangeException>("index", () => LegacyCalls.CheckIndex(3, 3));
        LegacyCalls.CheckBounds(-1);
        LegacyCalls.CheckBounds(1);
        Assert.Throws<ArgumentOutOfRangeException>("value", () => LegacyCalls.CheckBounds(0));
        Assert.Throws<ArgumentOutOfRangeException>("value", () => LegacyCalls.CheckBounds(-2));
        Assert.Throws<ArgumentOutOfRangeException>("value", () => LegacyCalls.CheckBounds(-3));
        var error = Assert.Throws<ArgumentOutOfRangeException>("upper", () => LegacyCalls.CheckBounds(2));
        Assert.Equal(2, error.ActualValue);
        LegacyCalls.CheckSign(ulong.MaxValue);
        LegacyCalls.CheckSign(0.0);
        LegacyCalls.CheckSign(BitConverter.Int64BitsToDouble(0x7ff8000000000000));
        Assert.Throws<ArgumentOutOfRangeException>("value", () => LegacyCalls.CheckSign(-0.0));
        Assert.Throws<ArgumentOutOfRangeException>("value", () => LegacyCalls.CheckSign(-0.0f));
        Assert.Throws<ArgumentOutOfRangeException>("value", () => LegacyCalls.CheckSign(new decimal(0, 0, 0, true, 0)));
    }

    [Fact]
    public void DisposedGuardsReportTheObjectType()
    {
        LegacyCalls.CheckDisposed(false, this);
        LegacyCalls.CheckDisposed(false, GetType());
        Assert.Equal(GetType().FullName, Assert.Throws<ObjectDisposedException>(() => LegacyCalls.CheckDisposed(true, this)).ObjectName);
        Assert.Equal(GetType().FullName, Assert.Throws<ObjectDisposedException>(() => LegacyCalls.CheckDisposed(true, GetType())).ObjectName);
    }

    [Fact]
    public void LegacyCallsAndCurrentFrameworkExtensionsCoexist()
    {
        Assert.Equal(new[] { 1, 2, 3 }, LegacyCalls.Surround([2]));
        Assert.Equal(new[] { 1, 2, 3 }, new[] { 2 }.Prepend(1).Append(3));
        Assert.Equal(0, LegacyCalls.Minimum([]));
        Assert.Equal(1, LegacyCalls.Minimum([2, 1]));
        Assert.Equal("abc", LegacyCalls.Trim("yxabcxy"));
        Assert.Equal("abc", "xabc".AsMemory().TrimStartAny(['x']).ToString());
        Assert.Equal("abc", LegacyCalls.FirstToken("abc,def"));
        Assert.Equal("ab-cd", HexExtensions.ToHexString(new List<byte> { 0xab, 0xcd }, "-"));

        var prepend = typeof(BufferExtensions).GetMethod(nameof(BufferExtensions.Prepend))!;
        Assert.False(prepend.IsDefined(typeof(ExtensionAttribute), false));
        Assert.Equal(new[] { 1, 2 }, BufferExtensions.Prepend(new[] { 2 }, 1));

#if NETCOREAPP
        Assert.Throws<InvalidOperationException>(() => Array.Empty<int>().MinBy(i => i));
        Assert.Equal("abc", "xabcx".AsMemory().Trim('x').ToString());
#endif
#if NET9_0_OR_GREATER
        var tokens = "abc,def".AsSpan().Split(',');
        Assert.True(tokens.MoveNext());
        Assert.Equal(0..3, tokens.Current);
#endif
    }

    [Fact]
    public void FrameworkCollectionLookupIsCallableOnTheHost()
    {
        var values = new NameValueCollection { { "item", "one" }, { "item", "two" } };
        Assert.Equal("one,two", WebExtensions.Get(values, "item"));
        Assert.Null(WebExtensions.Get(values, "missing"));
    }

    [Fact]
    public async Task LegacyAsyncCallsResolveOnTheHost()
    {
        using var reader = new StringReader("first\nsecond");
        Assert.Equal("first", await LegacyCalls.ReadLine(reader, CancellationToken.None));
#if NETCOREAPP
        Assert.Equal("content", await LegacyCalls.ReadContent("content"));
#endif
    }

    [Fact]
    public void LegacyPositionLoadsAndRetainsStringParsing()
    {
        Position position = new LegacyPosition();
        position.FromWKT("POINT (1 2)");
        Assert.Equal("POINT (1 2)", position.ToWKT());
#if NETCOREAPP
        position.FromWKT("POINT (3 4)".AsSpan());
        Assert.Equal("POINT (3 4)", position.ToWKT());
#endif
        Assert.Equal(-12.5, LegacyPosition.ParseMinutes("W12°30'"));
        Assert.Equal(12.75, LegacyPosition.ParseSeconds("E12°45'0\""));
        Assert.Equal(180d, LegacyPosition.Clamp(181d));
    }

#if NETCOREAPP
    [Fact]
    public void MissingWktOverrideFailsWithoutRecursiveDispatch()
    {
        var position = new PositionWithoutParser();
        Assert.Throws<NotSupportedException>(() => position.FromWKT("POINT (1 2)"));
    }

    private sealed class PositionWithoutParser : Position
    {
        public override WGS84Position ToWGS84() => throw new NotSupportedException();
        public override void FromWGS84(WGS84Position position) => throw new NotSupportedException();
        public override string ToWKT() => throw new NotSupportedException();
        public override string ToString() => nameof(PositionWithoutParser);
    }
#endif
}
