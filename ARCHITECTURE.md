# LTRData Library architecture

The repository is a collection of reusable .NET packages with separate consumption and version boundaries. See [README.md](README.md) for the full package map. Project references and conditional dependencies in the current checkout are the source of truth.

| Area | Projects and responsibilities |
| --- | --- |
| General utilities | [Extensions](LTRData.Extensions), [Extensions.Native](LTRData.Extensions.Native): reusable managed and native helpers. |
| Data and communication | [Data](LTRData.Data), [Xml](LTRData.Xml), [Net](LTRData.Net), [Web](LTRData.Web), [WebServerUtils](LTRData.WebServerUtils). |
| Geospatial | [Geodesy](LTRData.Geodesy), [PolyGeometry](LTRData.PolyGeometry), [Placemarks](LTRData.Placemarks). |
| Calculation and graphics | [MathExpression](LTRData.MathExpression), [FunctionPlotting](LTRData.FunctionPlotting), [Graphics](LTRData.Graphics), [Graphics.SkiaSharp](LTRData.Graphics.SkiaSharp). |
| Platform integration | [Compat.System.Management](LTRData.Compat.System.Management), [PerformanceCounters](LTRData.PerformanceCounters). |

Keep foundational utilities reusable and avoid dependencies on higher-level domains. Separate platform-native features from portable logic. Package boundaries should isolate meaningful dependencies or consumption/version requirements, not every conceptual layer.

## Mathematics and rendering

The modern expression pipeline separates lexing/parsing, immutable syntax, binding and interpreted evaluation. Function plotting consumes numerical functions independently of any expression parser. SkiaSharp rendering is an edge dependency: portable expression and plot geometry do not depend on it. Legacy parser APIs coexist with the modern APIs. See [design proposal](docs/math-expression-redesign/architecture.md) and [implemented rendering slice](docs/math-expression-redesign/rendering-slice.md); distinguish proposals from implemented behavior.

## Compatibility and verification

Shared MSBuild properties establish target defaults; each project can override them. Runtime/OS-specific dependencies and conditional paths are intentional. Preserve API semantics across targets where possible and document necessary differences. Test shared utilities and downstream consumers, including allocation/resource ownership, numerical edge cases and platform-specific behavior. See [BUILD.md](BUILD.md).
