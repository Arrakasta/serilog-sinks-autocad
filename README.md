# Serilog.Sinks.Autodesk.AutoCAD

A [Serilog](https://serilog.net/) sink that writes structured log events to the AutoCAD
command-line editor, via `Editor.WriteMessage()`. Intended for AutoCAD .NET plugins that want
their application logs to show up in the AutoCAD command window instead of (or in addition to)
a file or console.

## Requirements

- .NET 8.0, Windows, x64
- Targets the AutoCAD 2025 managed API, via Autodesk's official
  [`AutoCAD.NET`](https://www.nuget.org/packages/AutoCAD.NET) NuGet package — no local AutoCAD
  installation is needed to build. AutoCAD itself is only required at runtime, to load and run
  the plugin that references this sink.

## Installation

Not yet published to NuGet. Add a project reference from your AutoCAD plugin to this library:

```
dotnet add reference path/to/Serilog.Sinks.Autodesk.AutoCAD/Serilog.Sinks.Autodesk.AutoCAD.csproj
```

No `netload` or registry setup is required — the sink is loaded as part of your plugin DLL.

## Usage

```csharp
// In IExtensionApplication.Initialize() or any AutoCAD plugin entry point:
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.AutoCAD()                          // default template
    .WriteTo.AutoCAD(                           // custom template
        restrictedToMinimumLevel: LogEventLevel.Warning,
        outputTemplate: "[{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

// Then anywhere in the plugin:
Log.Information("Feature {FeatureId} loaded", feature.Id);
Log.Error(ex, "Failed to update feature");
```

### Configuration options

| Parameter | Default | Description |
|---|---|---|
| `restrictedToMinimumLevel` | `LogEventLevel.Verbose` | Minimum level passed through to the sink. Ignored when `levelSwitch` is supplied. |
| `outputTemplate` | `"[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"` | Message template used to format each log event. |
| `formatProvider` | `null` | Culture-specific formatting provider. |
| `levelSwitch` | `null` | A `LoggingLevelSwitch` allowing the minimum level to be changed at runtime. |

## Behavior notes

- The sink resolves `Application.DocumentManager.MdiActiveDocument?.Editor` on every log event.
  If there is no active document, the event is silently dropped.
- Each message is prefixed with a newline so it starts on its own line in the AutoCAD command
  window, separate from whatever the user is currently typing.

## Contributing

See [CONTRIBUTING.md](./CONTRIBUTING.md).

## License

[MIT](./LICENSE.txt)
