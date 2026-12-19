# Slim Screen Recorder

A small, accessible screen and window recorder for Windows, made first of all
for screen reader users and keyboard-only workflows.

No accounts, no telemetry, no editor, no streaming suite — just pressing a
hotkey and getting a video file. The program never connects to the network on
its own; only the update check you start explicitly in Slim Update Center does.

- **Version:** 1.1.0
- **Platform:** Windows 10/11 x64
- **Stack:** C# / .NET 10, Windows Forms, NAudio 2.2.1, FFmpeg as a separate process
- **License:** MIT (see [LICENSE](LICENSE))

## Download

Ready-to-run builds are attached to the
[latest release](https://github.com/GeorgyAliabyev/SlimScreenRecorder/releases/latest):

- **`SlimScreenRecorder-1.1.0-portable-win-x64.zip`** — portable package with
  everything included: self-contained .NET runtime, `ffmpeg.exe`, `ffprobe.exe`,
  `nvdaControllerClient.dll`, licenses and docs. Extract it anywhere and run
  `SlimScreenRecorder.exe`.
- **`SlimScreenRecorder-1.1.0-setup.exe`** — installer for the same package
  (Start menu shortcut, optional desktop shortcut, uninstaller).
- **`ffmpeg-9.1.tar.xz`** — corresponding source code of the bundled FFmpeg
  build (required by the GPL, see
  [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)).

The executables are not code-signed, so Windows SmartScreen may warn on first
launch.

## Features

- Record the entire screen or a single window.
- Only one copy runs at a time: launching the shortcut again brings the existing window to the front.
- Audio: system + microphone, system only, microphone only, or no audio.
- Global hotkeys `Ctrl+Alt+F5`–`Ctrl+Alt+F10`; F-keys are assignable or can be disabled.
- Spoken feedback through the NVDA Controller Client (when present), with the Windows SAPI synthesizer as a fallback. Optional notification sounds and speech interruption.
- Keyboard-first interface available in English, Русский, Қазақша, Українська.
- Video: MP4 or MKV; H.264 or H.265; CPU encoders (`libx264`, `libx265`) or hardware encoders (NVIDIA NVENC, Intel Quick Sync, AMD AMF — depending on your hardware); 15/24/25/30/50/60 fps; resolution: original size, 640×480, 854×480, 1280×720, 1920×1080 (default), 2560×1440, 3840×2160, aspect ratio preserved.
- Audio: AAC 48 kHz, mono or stereo (automatic mono fallback when the active microphone is mono), 96–320 kbps, one mixed track.
- Microphone and system audio volume controls on the main window (−12…+30 dB; defaults +6 dB microphone and 0 dB system); a warning is shown for boosts of +18 dB and higher because of possible distortion; a soft limiter protects against clipping.
- Pause and resume implemented with MKV segments that are joined at the end.
- Portable: settings are stored in `settings.json` next to the executable; if that folder is read-only (for example Program Files after the installer), settings go to `%LOCALAPPDATA%\SlimScreenRecorder\settings.json`. Recordings go to Videos\Slim Screen Recorder by default.
- **Slim Update Center** («Центр обновлений Slim») — a button in the main window that checks the latest GitHub release, shows its version and notes, downloads the update inside the program and installs it: the installed edition runs the setup silently and restarts, the portable edition replaces its files and restarts. The release page remains available as a separate button.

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
   `SlimScreenRecorder.exe`. They are included in the portable package and the
   installer (FFmpeg 9.1 essentials, GPL v3); when building from source,
   provide them yourself. Any Windows x64 build that includes `gdigrab`,
   `libx264`, `aac` works; the program was prepared with FFmpeg from
   https://www.gyan.dev/ffmpeg/builds/ (if you redistribute a build, follow
   its license — see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)).
   `ffprobe.exe` is needed only to resume a recording made at the original
   screen size.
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
`nvdaControllerClient.dll` and a `Licenses` folder).

To produce the release packages locally, after the publish step above copy
`ffmpeg.exe`, `ffprobe.exe`, `nvdaControllerClient.dll` and the `Licenses`
folder into `publish\`, then:

```powershell
# Portable ZIP
7z a -tzip SlimScreenRecorder-1.1.0-portable-win-x64.zip publish

# Installer (Inno Setup 6)
ISCC.exe installer\SlimScreenRecorder.iss
```

The GitHub Actions workflow `.github/workflows/build.yml` does all of this on
every `v*` tag (and on manual dispatch): it downloads the pinned FFmpeg 9.1
essentials build, NVDA Controller Client 2026.3.2 and the .NET runtime license
files, verifies their SHA-256 hashes, builds the portable ZIP and the setup
executable, and uploads them as artifacts.

## Known limitations

- FFmpeg is a hard requirement; it is included in the released packages, but a
  source build needs `ffmpeg.exe` placed manually — otherwise the program
  reports an error instead of recording.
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

## Code signing policy

Free code signing provided by [SignPath.io](https://signpath.io/), certificate
by [SignPath Foundation](https://signpath.org/).

- Committers and reviewers: [GeorgyAliabyev](https://github.com/GeorgyAliabyev)
- Approvers: [GeorgyAliabyev](https://github.com/GeorgyAliabyev)
- Privacy policy: this program will not transfer any information to other
  networked systems unless specifically requested by the user or the person
  installing or operating it. Network access happens only when the user asks
  for it: the Slim Update Center checks GitHub Releases for a new version, and
  downloads the release notes for the selected language.

Releases before signing was set up were unsigned; Windows SmartScreen may warn
about those older files.

## License

Slim Screen Recorder is licensed under the MIT License — see [LICENSE](LICENSE).
Third-party components retain their own licenses; see
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Author

Developed by Clubgeek — [@clubgeekru](https://t.me/clubgeekru). Changes are
described in [CHANGELOG.md](CHANGELOG.md).
