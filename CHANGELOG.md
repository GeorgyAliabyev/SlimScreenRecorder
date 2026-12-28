# Changelog

All notable changes to Slim Screen Recorder are documented in this file.

## 1.2.1

- Keyboard navigation fix: Tab and Shift+Tab now walk the main window controls in the order they appear on screen, and the controls of the Settings, Choose window and Slim Update Center dialogs in the same way. While an action is being processed (starting, pausing or stopping a recording), focus no longer jumps away and Tab no longer loops between «Open recordings folder» and «Hide to tray».

## 1.2.0

- Hide to tray: the new «Hide to tray» button hides the main window and its
  taskbar button while recording, hotkeys and status keep working. Closing the
  window (Alt+F4 or the close button) now also hides it to the tray and
  announces it; this can be turned off in Settings → General («Hide to tray
  when closing the program window»), then closing exits as before. The tray
  icon stays in the notification area: double-click it or pick «Show window»
  to restore the window, «Exit» closes the program. The announcement tells
  about Win+B.
- Recording starts with a 3–2–1 countdown (on by default; can be turned off
  in Settings → General). The countdown is spoken with short words ("Three",
  "Two", "One") and shown in the status line; Stop, the stop hotkey, closing
  the window or locking the screen cancel it.
- Monitor selection: in entire-screen mode you can record all monitors or one
  specific monitor (list under Recording mode). The choice is saved; if the
  monitor is disconnected, recording falls back to all monitors.
- Auto-pause on screen lock (Win+L, on by default; Settings → General): when
  the screen is locked, an active recording is paused; after unlocking, a
  reminder says the recording is paused and how to continue. Manual pause or
  stop clears it.
- Screenshot hotkey `Ctrl+Alt+F12` (F1–F12 can be assigned or disabled in
  Settings → Hotkeys). It saves a PNG to the `Screenshots` folder in the
  output folder (`shot_yyyy-MM-dd_HH-mm-ss.png`); while recording a window
  it captures that window, otherwise the selected monitor or the whole
  desktop. The saved file name is announced.
- «Open last recording» button in the main window opens the newest `.mp4` or
  `.mkv` recording from the output folder; it is disabled while recording or
  processing and reports when there are no recordings yet.
- Spoken feedback now also works with JAWS: when NVDA is running it speaks
  through NVDA Controller Client, when JAWS is running through the JAWS API
  (FreedomSci.JawsApi, no extra files needed), otherwise through Windows SAPI
  if enabled.
- Slim Update Center: when no newer release is found it says and shows
  «No update needed.» instead of the old message.
- Volume gain warning now appears only when the gain is raised into +18 dB or
  higher and only once per selection; lowering the gain and intermediate
  arrow-key steps in an open list do not show it.
- Start/stop audio cues are spoken immediately after FFmpeg starts or the
  command is given; the recorded audio is muted while the cue plays so the
  cue does not get into the recording. The audio buffer accumulated before
  FFmpeg connects is cleared, so sound no longer runs ahead of video at start.
- Audio device initialization, FFmpeg launch and pipe setup run off the UI
  thread, so the window no longer freezes when recording starts.
- Small fixes: the Update Center dialog blocks hotkeys while open; the
  screenshot hotkey uses the monitor currently selected in the main window;
  «Open last recording» ignores hidden files; completed the Kazakh and
  Ukrainian wording of the microphone check error.

## 1.1.0

- Single instance: launching the program again brings the existing window to
  the front (restores it if minimized) instead of opening a second copy with
  busy-hotkey dialogs.
- Main window now has microphone and system audio volume controls (from −12 to
  +30 dB). Defaults: microphone +6 dB, system 0 dB. Selecting +18 dB or higher
  shows a warning that such boost can distort sound; the choice can be
  confirmed or reverted.
- Audio mixing applies the gains with a soft limiter instead of hard clipping.
- Slim Update Center downloads the update inside the program and installs it:
  the installed edition runs the setup silently, the portable edition unpacks
  the ZIP, waits for the program to exit, replaces files and restarts itself.
  The browser is no longer opened automatically.
- Settings: About tab has a «Go to our Telegram» button (channel @clubgeekru); new «Contact us» tab with a «Write to us» button that opens a direct chat with the channel. 
- Update Center shows the release notes in the program language (English, Русский, Қазақша, Українська), falling back to English when a translation is not available.
- Refactoring: source split into several files (Program, Config, MainForm,
  Recorder, UpdateForm, Speech, VideoSizes); audio-device errors localized;
  closing the window while processing is announced instead of silently ignored;
  long FFmpeg error messages are truncated in the dialog and written to
  `%LOCALAPPDATA%\SlimScreenRecorder\errors.log`; recording start waits for the
  first output data instead of a fixed 1.2 s delay; disk free space (300 MB)
  is checked before starting.

## 1.0.1

- Fix: when the program folder is read-only (installed into Program Files),
  `settings.json` is now stored in `%LOCALAPPDATA%\SlimScreenRecorder\` instead
  of failing to save and blocking recording and Settings. Portable copies keep
  `settings.json` next to the executable.
- CI: version is now read from the project file, so a release needs only a
  version bump and a `v*` tag.

## 1.0.0

- First public release. Application source is licensed under the MIT License
  (see `LICENSE`); third-party notices are collected in
  `THIRD_PARTY_NOTICES.md`.
- Documentation rewritten in English; the UI keeps all four languages
  (English, Русский, Қазақша, Українська).
- The About tab now reads the version from the build itself.
- New **Slim Update Center** («Центр обновлений Slim») button: checks the
  latest GitHub release, compares versions, speaks and shows the release
  notes, and offers to download the new installer or open the release page.
- Project metadata: Company/Publisher set to Clubgeek; MIT copyright
  «Georgy Alyabyev (Clubgeek)».
- Release packages built automatically by GitHub Actions: portable ZIP with
  self-contained .NET runtime, FFmpeg 9.1 essentials (`ffmpeg.exe`,
  `ffprobe.exe`), NVDA Controller Client 2026.3.2 and the `Licenses` folder,
  plus an Inno Setup installer. FFmpeg corresponding source
  (`ffmpeg-9.1.tar.xz`) is published with the release.
- Capture, mixing, pause segments and muxing are the same code that was
  tested on Windows in 0.1.5 Alpha.

## 0.1.5 Alpha

- Direct NVDA speech, optional Windows SAPI fallback, configurable interruption and sounds.
- Nonmodal status hotkey; unavailable commands announced.
- Local rotating events log.
- Capture and mux timing unchanged pending controlled A/V sync test.

## 0.1.4 Alpha

- Recordings named `yyyy-MM-dd_HH-mm-ss` in local time, with a numeric suffix on collision. Temporary segments moved out of the recordings folder; preserve recovery data on failure, remove session on successful save. No automatic deletion of older folders.
- Video resolution selector, including original size; original-size sessions retain the first segment dimensions after pause. FFprobe required for this resume path.
- Audio channel selector: mono or stereo with automatic mono fallback if the active microphone's Windows WASAPI mix format exposes one channel. Requested preference retained; effective channels fixed per session. Driver-reported stereo is not proof of two independent physical microphone channels.
- More readable video format/encoder labels, audio quality and frame rate labels, localized missing-FFmpeg message and source-toggle labels. Settings disabled during recording, focus on window list, contextual pause/resume button, status notifications and settings validation.
- No scripts or binaries included in source release.

## 0.1.3 Alpha

- First user-reported successful desktop recording and normal audio; other recording modes were not fully tested.
