# Expressive Playground

The .NET 11 MAUI app lets you edit a formula, unit price, quantity and discount flag. Select **Evaluate** to inspect the result, scalar type and referenced variables. Try `[Price] * [Quantity]`, `[Quantity] > 2` or `[Ordered]`. Prices use the device number format. **Reset example** restores the discounted order.

**Run evaluation checks** exercises scalar dictionaries, a [source-generated](../Expressive.Generators/README.md) order model, short-circuiting, missing variables, numeric operations and the legacy API. The old WPF editor is available in Git history.

## Headless verification

The .NET 10 headless target shares the same project and checks with MAUI. It runs without the MAUI workload and roots the Expressive assembly for Native AOT analysis. Use the platform RID for your machine. From the repository root on Apple Silicon, run

```sh
dotnet publish Source/Expressive.Playground -c Release -r osx-arm64 \
  -p:Headless=true -p:GeneratePackageOnBuild=false \
  -o /tmp/expressive-playground
/tmp/expressive-playground/Expressive.Playground --verify
```

For a fully trimmed, self-contained managed build, use the same project with `TrimmedPlayground=true`.

```sh
dotnet publish Source/Expressive.Playground -c Release -r osx-arm64 \
  -p:Headless=true -p:TrimmedPlayground=true -p:GeneratePackageOnBuild=false \
  -o /tmp/expressive-trimmed
/tmp/expressive-trimmed/Expressive.Playground --verify
```

The managed build lets the linker remove unreachable code. The Native AOT build roots Expressive so analysis includes APIs outside the checks. Both builds treat linker and compiler warnings as errors. CI publishes and runs both on Linux x64.

The library targets .NET Standard 2.0 and .NET 10. The .NET 10 build enables `IsAotCompatible` and treats trimming, single-file and Native AOT diagnostics as errors. Build both targets with `dotnet build Source/Expressive -c Release`.

A failed check returns a nonzero exit code. Pass a quoted expression instead of `--verify` for a single evaluation, or omit arguments for an interactive prompt.

## Native Mac Catalyst app

With the .NET 11 MAUI workload and matching Xcode installed, publish the app and run its checks before starting the UI.

```sh
dotnet publish Source/Expressive.Playground -c Release -f net11.0-maccatalyst \
  -r maccatalyst-arm64 -p:NativePlayground=true -p:CreatePackage=false \
  -p:GeneratePackageOnBuild=false
"Source/Expressive.Playground/bin/Release/net11.0-maccatalyst/maccatalyst-arm64/Expressive Playground.app/Contents/MacOS/Expressive.Playground" --verify
```

The NativePlayground switch scopes PublishAot to the app so the library keeps its own target settings. Launch the app normally to use the button. The project also includes Android, iOS and Windows targets.
