# Slim Screen Recorder

A small, accessible screen and window recorder for Windows, made first of all
for screen reader users and keyboard-only workflows.

No accounts, no telemetry, no editor, no streaming suite — just pressing a
hotkey and getting a video file. The program never connects to the network on
its own; only the update check you start explicitly in Slim Update Center does.

- **Version:** 1.2.1
- **Platform:** Windows 10/11 x64
- **Stack:** C# / .NET 10, Windows Forms, NAudio 2.2.1, FFmpeg as a separate process
- **License:** MIT (see [LICENSE](LICENSE))

## Download

Ready-to-run builds are attached to the
[latest release](https://github.com/GeorgyAliabyev/SlimScreenRecorder/releases/latest):

- **`SlimScreenRecorder-1.2.1-portable-win-x64.zip`** — portable package with
  everything included: self-contained .NET runtime, `ffmpeg.exe`, `ffprobe.exe`,
  `nvdaControllerClient.dll`, licenses and docs. Extract it anywhere and run
  `SlimScreenRecorder.exe`.
- **`SlimScreenRecorder-1.2.1-setup.exe`** — installer for the same package
  (Start menu shortcut, optional desktop shortcut, uninstaller).
- **`ffmpeg-9.1.tar.xz`** — corresponding source code of the bundled FFmpeg
  build (required by the GPL, see
  [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)).

The executables are not code-signed, so Windows SmartScreen may warn on first
launch.

## Features

- Record the entire screen (all monitors or one selected monitor) or a single window.
- Optional 3–2–1 countdown before recording (on by default): spoken and shown in the status line; Stop, the stop hotkey, closing the window or locking the screen cancel it.
- Auto-pause when the screen is locked with Win+L (on by default): the active recording pauses, and after unlocking a reminder tells how to resume.
- Screenshot hotkey (`Ctrl+Alt+F12` by default): saves a PNG to the `Screenshots` folder in the output folder; during window recording it captures the recorded window, otherwise the selected monitor or the whole desktop.
- «Open last recording» button opens the newest `.mp4` or `.mkv` recording from the output folder.
- «Hide to tray» button hides the window and its taskbar button; the recording, hotkeys and status keep working. Closing the program window (Alt+F4 or the close button) does the same by default — it hides the window to the tray and announces it; this can be turned off in Settings → General («Hide to tray when closing the program window»), after which closing exits as usual. The program icon stays in the notification area: double-click it or choose «Show window» in its menu to bring the window back, and «Exit» closes the program (stopping an active recording).
- Only one copy runs at a time: launching the shortcut again brings the existing window to the front.
- Audio: system + microphone, system only, microphone only, or no audio.
- Global hotkeys `Ctrl+Alt+F5`–`Ctrl+Alt+F12`; F-keys are assignable or can be disabled.
- Spoken feedback through the NVDA Controller Client (when NVDA is running), the JAWS API (`FreedomSci.JawsApi`, when JAWS is running), with the Windows SAPI synthesizer as a fallback. Optional notification sounds and speech interruption.
- Keyboard-first interface available in English, Русский, Қазақша, Українська.
- Video: MP4 or MKV; H.264 or H.265; CPU encoders (`libx264`, `libx265`) or hardware encoders (NVIDIA NVENC, Intel Quick Sync, AMD AMF — depending on your hardware); 15/24/25/30/50/60 fps; resolution: original size, 640×480, 854×480, 1280×720, 1920×1080 (default), 2560×1440, 3840×2160, aspect ratio preserved.
- Audio: AAC 48 kHz, mono or stereo (automatic mono fallback when the active microphone is mono), 96–320 kbps, one mixed track.
- Microphone and system audio volume controls on the main window (−12…+30 dB; defaults +6 dB microphone and 0 dB system); raising the gain into +18 dB or higher shows a warning once per selection because of possible distortion; a soft limiter protects against clipping.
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
| `Ctrl+Alt+F12` | Screenshot (save PNG) |

In this version `Ctrl+Alt` is fixed; `F1`–`F12` can be assigned in Settings,
and each action can be disabled. Duplicate keys are rejected, and busy or
unavailable hotkeys are reported. The screenshot hotkey saves a PNG to
`<output folder>\Screenshots\shot_yyyy-MM-dd_HH-mm-ss.png` (local time; a
`_01`, `_02`, … suffix is added if the same second occurs twice) and is
unavailable while a dialog is open or the program is busy. Status is read as
speech and shown in the status line; the main window label also exposes an
accessible-name change event.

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
   When NVDA is not running, spoken feedback goes through the JAWS API if
   JAWS is running, otherwise through the installed Windows SAPI voices if the
   fallback is enabled; you can also turn speech off in Settings.
4. **JAWS (optional)** — if JAWS is running, speech goes through the JAWS API
   (`FreedomSci.JawsApi`), which is installed with JAWS; no extra files are
   needed.
5. **.NET 10** — not needed with a self-contained build; required for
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

Start `SlimScreenRecorder.exe`. Choose the monitor (All monitors or a
specific display — entire-screen mode only), the microphone, what to record
(system and microphone / system only / microphone only / no audio) and the
recording mode (entire screen / window), then press **Start recording** or
`Ctrl+Alt+F5`. With the countdown on, recording starts after the 3–2–1
countdown; Stop, `Ctrl+Alt+F6`, closing the window or locking the screen
cancel it.

**Hide to tray** hides the main window (useful when recording several windows);
the tray icon is found with `Win+B` and has «Show window» and «Exit» in its
menu; double-clicking the icon also restores the window.

Settings tabs cover: general (language, output folder, what to do when the
recorded window closes — pause or stop, 3–2–1 countdown, auto-pause when the
screen is locked, hide to tray when closing the program window), video (frame rate, resolution, encoder, quality, MP4/MKV),
audio (bitrate, channels), hotkeys (including the screenshot hotkey),
notifications (speech on/off, interrupt current speech, notification sounds,
SAPI fallback when no screen reader is running), Contact us, and About
(version, license notices).

## Files

- File name: `yyyy-MM-dd_HH-mm-ss` in local time, with a numeric suffix on
  collision (`_01`, `_02`, …).
- After a successful save only the video file remains in the output folder.
- Screenshots are saved to a `Screenshots` subfolder of the output folder as
  `shot_yyyy-MM-dd_HH-mm-ss.png` (local time; `_01`, `_02`, … on collision).
- «Open last recording» opens the newest `.mp4` or `.mkv` file directly in
  the output folder; hidden files and subfolders (including `Screenshots`)
  are ignored.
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
7z a -tzip SlimScreenRecorder-1.2.1-portable-win-x64.zip publish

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
- Monitor selection is available only for entire-screen recording; in window
  mode the monitor list is disabled.
- The screenshot hotkey does not work while a dialog is open (Settings, window
  picker, Slim Update Center) or while the program is busy. If the recorded
  window is minimized at that moment, the screenshot captures the desktop
  instead of the window.
- Auto-pause on lock pauses the recording and does not resume it
  automatically: after unlocking, press Continue recording (or the pause
  hotkey). A manual pause or stop clears the reminder, and locking the screen
  during the countdown cancels the countdown.
- No separate audio tracks: microphone and system sound are mixed into one
  track.
- The tray icon may be tucked into the notification-area overflow on Windows
  11; `Win+B` puts focus on the notification area to reach it from the
  keyboard.
- The executable is not code-signed, so Windows SmartScreen may warn on first
  launch.
- The source in this release has been tried in real screen recording with
  audio on Windows; other combinations (hardware encoders, every hotkey path,
  every language) are worth checking on your own hardware and reporting issues.

## Code signing

Releases are currently not code-signed, so Windows SmartScreen may warn on
first launch ("More info" → "Run anyway"). Code signing is planned after the
feature roadmap is complete; the intended route is free signing for open
source projects via SignPath Foundation. Once it is set up, this section will
state the signing policy.

Privacy: this program will not transfer any information to other networked
systems unless specifically requested by the user or the person installing or
operating it. Network access happens only when the user asks for it: the Slim
Update Center checks GitHub Releases for a new version, and downloads the
release notes for the selected language.

## Translations

All interface strings live in [src/strings.json](src/strings.json) and are
compiled into the program as an embedded resource — there are no external
language files to edit after installation. The English text is the key; the
`ru`, `kk` and `uk` sections hold the translations.

To add or fix a language, copy the keys into a section with your language
code (for example `hy`), keeping placeholders such as `{0}` and any leading
or trailing spaces exactly as in the keys. A missing or empty entry falls
back to English. Send the file as a pull request or attach it to an issue.

## License

Slim Screen Recorder is licensed under the MIT License — see [LICENSE](LICENSE).
Third-party components retain their own licenses; see
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Author

Developed by Clubgeek — [@clubgeekru](https://t.me/clubgeekru). Changes are
described in [CHANGELOG.md](CHANGELOG.md).
