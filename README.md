# Slim Screen Recorder

A small, accessible screen and window recorder for Windows, made first of all
for screen reader users and keyboard-only workflows.

No accounts, no telemetry, no internet connection, no editor, no streaming
suite — just pressing a hotkey and getting a video file.

- **Version:** 1.0.0
- **Platform:** Windows 10/11 x64
- **Stack:** C# / .NET 10, Windows Forms, NAudio 2.2.1, FFmpeg as a separate process
- **License:** MIT (see [LICENSE](LICENSE))

## Features

- Record the entire screen or a single window.
- Audio: system + microphone, system only, microphone only, or no audio.
- Global hotkeys `Ctrl+Alt+F5`–`Ctrl+Alt+F10`; F-keys are assignable or can be disabled.
- Spoken feedback through the NVDA Controller Client (when present), with the Windows SAPI synthesizer as a fallback. Optional notification sounds and speech interruption.
- Keyboard-first interface available in English, Русский, Қазақша, Українська.
- Video: MP4 or MKV; H.264 or H.265; CPU encoders (`libx264`, `libx265`) or hardware encoders (NVIDIA NVENC, Intel Quick Sync, AMD AMF — depending on your hardware); 15/24/25/30/50/60 fps; resolution: original size, 640×480, 854×480, 1280×720, 1920×1080 (default), 2560×1440, 3840×2160, aspect ratio preserved.
- Audio: AAC 48 kHz, mono or stereo (automatic mono fallback when the active microphone is mono), 96–320 kbps, one mixed track.
- Pause and resume implemented with MKV segments that are joined at the end.
- Portable: settings are stored in `settings.json` next to the executable; recordings go to Videos\Slim Screen Recorder by default.

## Default hotkeys

| Shortcut | Action |
|---|---|
| `Ctrl+Alt+F5` | Start recording |
| `Ctrl+Alt+F6` | Stop recording |
| `Ctrl+Alt+F7` | Pause / resume |
| `Ctrl+Alt+F8` | Toggle microphone |
| `Ctrl+Alt+F9` | Toggle system audio |
| `Ctrl+Alt+F10` | Announce status |

In this version `Ctrl+Alt` is fixed; `F1`–`F12` can be assigned in Settings,
and each action can be disabled. Busy or unavailable hotkeys are reported.
Status is read as speech and shown in the status line; the main window label
also exposes an accessible-name change event.

## Requirements

1. **Windows 10/11 x64.**
2. **FFmpeg and FFprobe** — separate executables placed next to
   `SlimScreenRecorder.exe`. They are not bundled. Any Windows x64 build that
   includes `gdigrab`, `libx264`, `aac` works; the program was prepared with
   FFmpeg from https://www.gyan.dev/ffmpeg/builds/ (verify the license of the
   exact build if you redistribute it — see
   [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)). `ffprobe.exe` is needed
   only to resume a recording made at the original screen size.
3. **NVDA Controller Client (optional)** — `nvdaControllerClient.dll` from the
   NVDA release package (NVDA 2024.1 or newer, x64) next to the executable.
   Without it, spoken feedback uses the installed Windows SAPI voices; you can
   also turn speech off in Settings.
4. **.NET 10** — not needed with a self-contained build; required for
   framework-dependent builds.

## Run

Put everything in one folder:

```
SlimScreenRecorder.exe        # this application
settings.json                 # created on first settings change
ffmpeg.exe                    # required
ffprobe.exe                   # required for original-size resume
nvdaControllerClient.dll      # optional, NVDA speech
```

Start `SlimScreenRecorder.exe`. Choose the microphone, what to record (system
and microphone / system only / microphone only / no audio) and the recording
mode (entire screen / window), then press **Start recording** or
`Ctrl+Alt+F5`.

Settings tabs cover: general (language, output folder, what to do when the
recorded window closes — pause or stop), video (frame rate, resolution,
encoder, quality, MP4/MKV), audio (bitrate, channels), hotkeys, notifications
(speech on/off, interrupt current speech, notification sounds, SAPI fallback),
and About (version, license notices).

## Files

- File name: `yyyy-MM-dd_HH-mm-ss` in local time, with a numeric suffix on
  collision (`_01`, `_02`, …).
- After a successful save only the video file remains in the output folder.
- Temporary segments live in `%TEMP%\SlimScreenRecorder\<session-id>` and are
  removed after a successful save. If saving fails, the segments are kept and
  the path is announced and shown in the error dialog.
- The events log is written to
  `%LOCALAPPDATA%\SlimScreenRecorder\events.log` (rotated at 1 MB).
- Nothing is deleted from older folders automatically.

## Build from source

Requires the .NET 10 SDK on Windows. From the repository root:

```powershell
dotnet restore src/SlimScreenRecorder.csproj
dotnet publish src/SlimScreenRecorder.csproj -c Release -r win-x64 --self-contained true -o publish
```

The ready-to-run portable folder is `publish`. Add `ffmpeg.exe` and
`ffprobe.exe` beside `SlimScreenRecorder.exe` (and optionally
`nvdaControllerClient.dll`). No installer is needed.

## Known limitations

- FFmpeg is a hard requirement and is not bundled; without `ffmpeg.exe` the
  program reports an error instead of recording.
- Window capture uses gdigrab: a window covered by another window or minimized
  may not be captured as expected. If a recorded window is closed, the program
  pauses or stops depending on the Settings choice.
- No separate audio tracks: microphone and system sound are mixed into one
  track.
- The executable is not code-signed, so Windows SmartScreen may warn on first
  launch.
- The source in this release has been tried in real screen recording with
  audio on Windows; other combinations (hardware encoders, every hotkey path,
  every language) are worth checking on your own hardware and reporting issues.

## License

Slim Screen Recorder is licensed under the MIT License — see [LICENSE](LICENSE).
Third-party components retain their own licenses; see
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Author

Developed by Clubgeek. Changes are described in [CHANGELOG.md](CHANGELOG.md).
