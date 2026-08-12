using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting;
using AcadApplication = Autodesk.AutoCAD.ApplicationServices.Core.Application;

namespace Serilog.Sinks.Autodesk.AutoCAD;

/// <summary>
///     Serilog sink that writes log events to the AutoCAD command-line editor.
/// </summary>
public sealed class AutoCADSink : ILogEventSink
{
    private readonly ITextFormatter _formatter;

    /// <summary>
    ///     Creates a new <see cref="AutoCADSink" /> using the specified text formatter.
    /// </summary>
    /// <param name="formatter">Formatter used to convert log events to text.</param>
    public AutoCADSink(ITextFormatter formatter)
    {
        _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
    }

    /// <inheritdoc />
    public void Emit(LogEvent logEvent)
    {
        var editor = AcadApplication.DocumentManager.MdiActiveDocument?.Editor;
        if (editor is null)
            return;

        using var writer = new StringWriter();
        _formatter.Format(logEvent, writer);
        var message = writer.ToString();

        // AutoCAD command line: prefix with \n to start on a new line,
        // separated from whatever the user was typing.
        if (!message.StartsWith('\n'))
            message = "\n" + message;

        editor.WriteMessage(message);
    }
}