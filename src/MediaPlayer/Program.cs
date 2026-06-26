using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using LibVLCSharp.Shared;

namespace MediaPlayer;

internal static class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things
    // aren't initialized yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // Locate and load the native libVLC binaries before anything uses them.
        InitializeLibVlc();

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    private static void InitializeLibVlc()
    {
        // On macOS, libVLC comes from a system VLC install: the macOS NuGet
        // native package is an outdated x86_64-only build that cannot load in
        // an Apple Silicon (arm64) process, so we point LibVLCSharp at the
        // system VLC instead. On Windows the bundled NuGet package is used, and
        // on Linux libVLC is resolved from the system loader path.
        if (OperatingSystem.IsMacOS())
        {
            var libDir = MacLibVlcDirectories()
                .FirstOrDefault(dir => File.Exists(Path.Combine(dir, "libvlc.dylib")));

            if (libDir is null)
            {
                throw new InvalidOperationException(
                    "libVLC was not found. Install VLC and try again, e.g. `brew install --cask vlc`.");
            }

            SetMacPluginPath(libDir);
            Core.Initialize(libDir);
            return;
        }

        Core.Initialize();
    }

    private static IEnumerable<string> MacLibVlcDirectories()
    {
        yield return "/Applications/VLC.app/Contents/MacOS/lib";
        yield return "/opt/homebrew/lib"; // Homebrew on Apple Silicon
        yield return "/usr/local/lib";    // Homebrew on Intel
    }

    private static void SetMacPluginPath(string libDir)
    {
        // libVLC needs VLC_PLUGIN_PATH to find its codec/output plugins. The
        // layout differs between VLC.app (../plugins) and Homebrew (vlc/plugins).
        foreach (var candidate in new[]
                 {
                     Path.GetFullPath(Path.Combine(libDir, "..", "plugins")),
                     Path.Combine(libDir, "vlc", "plugins"),
                 })
        {
            if (Directory.Exists(candidate))
            {
                // Use libc setenv: on Unix, Environment.SetEnvironmentVariable
                // only updates the managed cache, so native getenv() inside
                // libVLC would not see the value.
                setenv("VLC_PLUGIN_PATH", candidate, 1);
                return;
            }
        }
    }

    [DllImport("libc", SetLastError = true)]
    private static extern int setenv(string name, string value, int overwrite);

    // Avalonia configuration, don't remove; also used by the visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
