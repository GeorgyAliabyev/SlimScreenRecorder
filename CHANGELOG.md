# Changelog

All notable changes to Slim Screen Recorder are documented in this file.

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
