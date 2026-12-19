# Third-party notices

Slim Screen Recorder is licensed under the MIT License (see `LICENSE`). It uses
the following third-party components. None of them are bundled in this source
repository; the notes below describe what you need when you build or
redistribute a compiled copy.

## NAudio 2.2.1

- Project: https://github.com/naudio/NAudio
- License: MIT
- Copyright: Copyright 2020 Mark Heath
- Usage: NuGet package `NAudio` 2.2.1 (pulls in `NAudio.Core`, `NAudio.Wasapi`,
  `NAudio.WinForms`, `NAudio.Asio`, `NAudio.Midi`, `NAudio.WinMM` — all part of
  the same project and under the same license).

The MIT notice that must accompany redistributed binaries:

```
Copyright 2020 Mark Heath

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

## .NET 10 and Windows Forms

- Project: https://github.com/dotnet/runtime and https://github.com/dotnet/winforms
- License: MIT (the runtime also carries third-party notices)
- Copyright: .NET Foundation and Contributors; Microsoft Corporation

When you publish a self-contained build, the Microsoft .NET runtime is
redistributed with it. Include the `LICENSE.TXT` and `ThirdPartyNotices.txt`
from the .NET runtime you publish with (they are listed at
https://github.com/dotnet/runtime/blob/main/LICENSE.TXT and in the runtime
package).

## FFmpeg and FFprobe

- Project: https://ffmpeg.org
- License: depends on the build; GPL-enabled builds (such as gyan.dev
  "essentials" releases) are licensed under GPL v3, https://ffmpeg.org/legal.html
- Copyright: FFmpeg developers and contributors

FFmpeg is used as a separate executable invoked by the application
(`ffmpeg.exe`, and `ffprobe.exe` for native-size resume). It is not distributed
with this application and is not covered by the MIT License of Slim Screen
Recorder. Every user obtains a compatible Windows x64 build themselves and
places the executables next to `SlimScreenRecorder.exe`.

If you want to redistribute a package that includes FFmpeg, you must comply
with the license of that exact build — for a GPL build that means providing
the complete corresponding source code for the distributed binaries alongside
them. Pinning the exact version, recording the download origin and SHA-256, and
keeping the build's own license/configuration output is strongly recommended.

## NVDA Controller Client

- Project: https://github.com/nvaccess/nvda/tree/master/extras/controllerClient
- License: GNU Lesser General Public License (LGPL) version 2.1,
  https://github.com/nvaccess/nvda/blob/master/extras/controllerClient/license.txt
- Copyright: NV Access Limited and NVDA contributors

The application loads `nvdaControllerClient.dll` dynamically at runtime when it
is present next to the executable. The DLL is not distributed with this
application; without it, spoken feedback falls back to the Windows SAPI
synthesizer (and can be disabled in Settings). If you redistribute the NVDA
Controller Client DLL together with your build, keep its LGPL 2.1 license and
copyright notice, keep the exact corresponding source code available (a link to
the NVDA source at the matching version is fine), and allow the user to
replace the DLL with a compatible build.
