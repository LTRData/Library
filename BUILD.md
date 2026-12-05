# Building and testing LTRData Library

Install Git and the .NET 10 and 11 SDKs used in [CI](.github/workflows/build-test.yml). The solution is [Library.slnx](Library.slnx). Shared [Directory.Build.props](Directory.Build.props) defines broad multi-targeting (including .NET Framework 3.5–4.8, .NET Standard 2.0/2.1 and .NET 8–11); project files define exceptions and extra dependencies. Older runtime tests and platform-specific APIs require suitable hosts.

From the root:

```sh
git fetch --tags
dotnet restore Library.slnx
dotnet build Library.slnx -c Release --no-restore
```

CI builds on Windows, Ubuntu and macOS. Run all applicable tests on Windows:

```sh
dotnet test Library.slnx -c Release --no-build --no-restore
```

For the cross-platform runtime matrix:

```sh
dotnet test Library.slnx -c Release --no-build --no-restore -f net10.0
dotnet test Library.slnx -c Release --no-build --no-restore -f net11.0
```

[Tests](Tests) and [Rendering.Tests](Rendering.Tests) cover general libraries and rendering respectively. Use test filters for focused work; consult [rendering deployment notes](docs/math-expression-redesign/rendering-slice.md) for native Skia assets and fonts. A successful build of a platform-specific API is not runtime verification.

Release builds generate NuGet packages as configured in project files and shared properties, with output controlled by `LocalNuGetPath` if set. Package versions are independent. See [publish-nuget.yml](.github/workflows/publish-nuget.yml) for authorized release automation. Local development does not require publishing credentials or changes to signing policy.

When reporting verification, include OS, SDK, target frameworks, test commands, failures and any skipped platform-dependent checks.
