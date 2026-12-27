# AtmosKeeper

AtmosKeeper is a small Windows 11 x64 desktop app that loops a user-selected MP4 at a deliberately low playback volume.

## Build and run

Install the .NET 8 SDK, then run:

```powershell
dotnet run
```

To publish a self-contained 64-bit Windows app:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

The published files are placed under `bin\Release\net8.0-windows\win-x64\publish`.

Choose an MP4, click **Play loop**, and adjust the playback volume between 0% and 5% (default 1%). The player uses Windows media playback, so supported codecs and Dolby extensions must be installed on the PC.

## Audio and Atmos behavior

The app lowers playback volume in software. This can require Windows to decode the encoded audio and **does not guarantee Dolby Atmos bitstream passthrough or that a soundbar will show Atmos**. Support for Dolby Atmos in an MP4 depends on the file's codec, Windows codecs/extensions, and the audio output configuration. A low app-volume setting also cannot guarantee inaudibility on every speaker setup; check the connected device's volume before playback.
