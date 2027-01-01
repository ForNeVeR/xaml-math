using System;
using System.Diagnostics;
using Avalonia;

namespace AvaloniaMath.Example;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
#if DEBUG
        Trace.Listeners.Add(new ConsoleTraceListener());
#endif
        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        var builder = AppBuilder.Configure<App>()
            .UsePlatformDetect();
#if DEBUG
        builder = builder.LogToTrace();
#endif
        return builder;
    }
}
