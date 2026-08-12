using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Display;

namespace Serilog.Sinks.Autodesk.AutoCAD;

/// <summary>
///     Extension methods for <see cref="LoggerSinkConfiguration" /> to add the AutoCAD sink.
/// </summary>
public static class AutoCADSinkExtensions
{
    /// <summary>
    ///     Default output template: timestamp, level, message, and exception.
    /// </summary>
    public const string DefaultOutputTemplate =
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}";

    /// <summary>
    ///     Writes log events to the AutoCAD command-line editor.
    /// </summary>
    /// <param name="sinkConfiguration">Logger sink configuration.</param>
    /// <param name="restrictedToMinimumLevel">Minimum log level. Defaults to <see cref="LogEventLevel.Verbose" />. Ignored when <paramref name="levelSwitch" /> is supplied.</param>
    /// <param name="outputTemplate">
    ///     Message template used to format each log event.
    ///     Defaults to <see cref="DefaultOutputTemplate" />.
    /// </param>
    /// <param name="formatProvider">Culture-specific formatting provider.</param>
    /// <param name="levelSwitch">
    ///     A switch allowing the pass-through minimum level to be changed at runtime.
    /// </param>
    /// <returns>Logger configuration allowing further chaining.</returns>
    public static LoggerConfiguration AutoCAD(
        this LoggerSinkConfiguration sinkConfiguration,
        LogEventLevel restrictedToMinimumLevel = LogEventLevel.Verbose,
        string outputTemplate = DefaultOutputTemplate,
        IFormatProvider? formatProvider = null,
        LoggingLevelSwitch? levelSwitch = null)
    {
        ArgumentNullException.ThrowIfNull(sinkConfiguration);

        var formatter = new MessageTemplateTextFormatter(outputTemplate, formatProvider);
        return sinkConfiguration.Sink(new AutoCADSink(formatter), restrictedToMinimumLevel, levelSwitch);
    }
}