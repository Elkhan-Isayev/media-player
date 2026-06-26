# Media Player

A small, cross-platform desktop media player built with [.NET 10](https://dotnet.microsoft.com/),
[Avalonia UI](https://avaloniaui.net/) and [LibVLCSharp](https://github.com/videolan/libvlcsharp).
It runs on **macOS, Windows and Linux** and plays both audio and video.

> Originally a Windows-only WPF app, it was migrated to Avalonia + libVLC so it
> can run on any desktop OS on the latest .NET.

## Features

- Open and play common audio/video formats (mp4, mkv, mov, webm, mp3, flac, …)
- Play / pause / stop controls
- Seekable timeline with elapsed / total time
- Volume control

## Requirements

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) or newer
- **libVLC native runtime** (the playback engine):
  - **Windows** – bundled automatically via NuGet, nothing to install.
  - **macOS** – install VLC: `brew install --cask vlc`
    (works on both Apple Silicon and Intel; the app locates it automatically).
  - **Linux** – install libVLC from your package manager, e.g.
    `sudo apt install vlc libvlc-dev` (Debian/Ubuntu) or
    `sudo dnf install vlc` (Fedora).

## Run

```bash
git clone https://github.com/Elkhan-Isayev/media-player.git
cd media-player
dotnet run --project src/MediaPlayer
```

## Build a release

```bash
dotnet build -c Release
# or a self-contained, single-file build for your platform:
dotnet publish src/MediaPlayer -c Release -r osx-arm64   --self-contained
dotnet publish src/MediaPlayer -c Release -r win-x64     --self-contained
dotnet publish src/MediaPlayer -c Release -r linux-x64   --self-contained
```

Replace the `-r` runtime identifier with the target you need
(`osx-arm64`, `osx-x64`, `win-x64`, `linux-x64`, …).

## Project layout

| Path | Purpose |
| --- | --- |
| `src/MediaPlayer/Program.cs` | Entry point; initializes libVLC and Avalonia. |
| `src/MediaPlayer/App.axaml` | Application + theme. |
| `src/MediaPlayer/MainWindow.axaml` | UI layout (video surface + controls). |
| `src/MediaPlayer/MainWindow.axaml.cs` | Playback logic. |
| `src/MediaPlayer/img/` | Button icons and background. |

## Tech stack

- **.NET 10** target framework (`net10.0`)
- **Avalonia 11.3** – cross-platform XAML UI
- **LibVLCSharp** – .NET bindings over libVLC for media playback

## Contributing

Contributions are welcome! Open an issue or a pull request.
