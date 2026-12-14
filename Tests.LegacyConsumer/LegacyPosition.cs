using LTRData.Geodesy.Conversion;
using LTRData.Geodesy.Positions;
using System;

namespace LTRData.Extensions.Tests;

// This type must still load when Position also provides a span overload.
internal sealed class LegacyPosition : Position
{
    private string _wkt = string.Empty;

    public override void FromWKT(string wkt) => _wkt = wkt;
    public override string ToWKT() => _wkt;
    public override string ToString() => _wkt;
    public override WGS84Position ToWGS84() => throw new NotSupportedException();
    public override void FromWGS84(WGS84Position position) => throw new NotSupportedException();

    internal static double ParseMinutes(string text) => ParseValueFromDmString(text, 'W');
    internal static double ParseSeconds(string text) => ParseValueFromDmsString(text, 'W');
    internal static double Clamp(double value) => Calculations.Clamp(value, -180, 180);
}
