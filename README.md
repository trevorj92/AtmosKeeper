# AtmosKeeper

AtmosKeeper is a small Windows 11 x64 background app that automatically loops (user supplied) `atmos.mp4` from the same directory as the executable at 0.2% software volume. It does not show a window or system tray icon.

## Build and run

Install the .NET 8 SDK, then run:

```powershell
dotnet run
```

To publish a self-contained, single-executable 64-bit Windows app:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The published files are placed under `bin\Release\net8.0-windows\win-x64\publish`.

The downloaded artifact contains only `AtmosKeeper.exe`; the app's .NET and native dependencies are bundled into it. Windows may extract native components to a temporary directory when the app starts. Place your `atmos.mp4` next to `AtmosKeeper.exe` and run the app; the media file remains separate. The process runs in the background and restarts itself after Windows resumes from sleep to reinitialize the audio session. Playback resumes a few seconds after wake. Stop it through Task Manager. If the file is missing or playback fails, the app exits and records the error in `%LOCALAPPDATA%\AtmosKeeper\AtmosKeeper.log`.

## Audio and Atmos behavior

The app lowers playback volume in software. This can require Windows to decode the encoded audio and **does not guarantee Dolby Atmos bitstream passthrough or that a soundbar will show Atmos**. Support for Dolby Atmos in an MP4 depends on the file's codec, Windows codecs/extensions, and the audio output configuration. A low app-volume setting also cannot guarantee inaudibility on every speaker setup; check the connected device's volume before playback.
