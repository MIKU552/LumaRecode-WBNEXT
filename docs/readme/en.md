<p align="center">
  <img src="../../Brand/LumaRecode.svg" width="104" height="104" alt="LumaRecode icon" />
</p>
<h1 align="center">LumaRecode WBNEXT</h1>

[简体中文](../../README.md) | English | [日本語](ja.md) | [Español](es.md)

A video transcoding and colour conversion tool for Windows and macOS. The rules, the parameters and the colour decisions live in one Rust core, and each platform has its own native front end: WinUI 3 on Windows, a SwiftUI application plus a command line on macOS. Encoding and decoding belong to FFmpeg.

> **WBNEXT is a rewrite, not an official upstream release.** It is based on [LumaRecode 4.4.3](https://github.com/MIKU552/LumaRecode), with 219 commits merged into `main` and tag `v5.1.1`. The rewrite was assisted by WorkBuddy; packages are on [Releases](https://github.com/MIKU552/LumaRecode-WBNEXT/releases) and the stage-by-stage record is in the [implementation notes](../refactor/README.md#english).

[Download](https://github.com/MIKU552/LumaRecode-WBNEXT/releases/latest) · [Documentation](../README.md#english) · [Command line](../cli/en.md) · [Changelog](../../CHANGELOG.md#english)

## What the rewrite changed

Upstream had one Windows implementation. Now one set of rules serves two hosts:

- **One core**: `native/` holds the rules, parameters and colour decisions in Rust, exposed over a C ABI to .NET and Swift. 1881 parity comparisons pin the two sets of numbers together, and either side drifting fails the build.
- **macOS gained a full application**: preview, timeline, export, share, and a terminal entry with `convert`, `doctor`, `motionphoto` and `hdr10plus`.
- **Windows is unchanged**: the QSV quick-share path, the Apx target, the presets and the interface behave as before. The rewrite did not take the opportunity to change product decisions.

## Features

- **Preview and playback**: the timeline drags, plays, pauses and steps by frame; ranges and motion-photo bounds are set in place. Costs and limits are in [preview (Chinese and English)](../preview.md#english).
- **Transcoding**: HEVC / AV1 / H.264 in MP4 / MKV; quick share uses hardware, software archive uses the CPU.
- **Colour**: DJI D-Log M, Samsung Log, Mi-Log, Apple Log and Apple Log 2 to HLG HDR or Rec.709 SDR; HLG / PQ to SDR; ProRes RAW develops with the camera's white balance, matrix and gain.
- **HDR detail**: Dolby Vision (single layer 5, 8.1, 8.4, 10.1, 10.4) and HDR10+ are recognised, and software encoding keeps the dynamic metadata.
- **Stills and motion photos**: HDR AVIF, Ultra HDR JPEG, SDR JPEG / PNG; a JPEG can carry an Android Motion Photo video.
- **Material aware**: resolution, frame rate, bit depth, colour tags and audio tracks are read and turned into defaults; chroma sampling, Limited / Full range and lossless FLAC are adjustable.
- **Each platform fits its system**: Mica, accent colours and Windows notifications on one side; native windows and the share sheet on the other.
- **Four interface languages**: Simplified Chinese, English, Japanese and Spanish, following the system language and theme on each platform.
- **Command line**: batch work, configuration files, dry runs and JSON events on Windows; conversion, probing and two specialised commands on macOS.

## Download and install

Two packages per architecture: the plain one expects FFmpeg on your machine, the `-full` one carries it. The runtime is included, so neither .NET nor Rust has to be installed first.

| Download | Platform | FFmpeg |
| --- | --- | --- |
| `LumaRecode-<version>-winx64.zip` | Windows 11 x64 | Yours |
| `LumaRecode-<version>-winx64-full.zip` | Windows 11 x64 | Included |
| `LumaRecode-<version>-winarm64.zip` | Windows 11 ARM64 | Yours |
| `LumaRecode-<version>-winarm64-full.zip` | Windows 11 ARM64 | Included |
| `LumaRecode-<version>-arm64.zip` | macOS 27 or later, Apple silicon | Yours |
| `LumaRecode-<version>-arm64-full.zip` | macOS 27 or later, Apple silicon | Included, with the MoltenVK libplacebo needs |

With your own FFmpeg, the application looks for `ffmpeg` and `ffprobe` on `PATH` on first run and also accepts a path in settings; it needs `zscale` and `lut3d`, and `libplacebo` with Vulkan for HDR or Log to SDR.

## Quick start

1. Download the package for the machine from the table and unpack it; there is nothing to install.
2. Confirm FFmpeg on first run: the `-full` package needs nothing, a plain one says so in settings when it cannot find one.
3. Drop a video in or choose a file; the parameters are read and a default output is proposed.
4. Open the preview panel when the clip needs trimming or a frame needs choosing (next section).
5. Confirm the destination and the preset, then press start.

The macOS package unpacks to `LumaRecode.app`; the first open needs "Open Anyway" in System Settings → Privacy & Security (see [signing and licensing](#signing-and-licensing)).

## Preview and playback

"Preview and frame trimming" is a panel over the window: the picture scales with the window, and the timeline sits directly beneath it.

- Dragging the timeline shows a frame at once; play runs continuously, handing the original file to the system player by default, and dragging seeks while it runs.
- Previous frame and next frame step one frame while paused; the frame box takes a frame number or a time such as `00:01:23.12`.
- Set as start and set as end write the current frame into the range, each edge also takes a typed time, and the motion-photo range uses the same panel.
- Playing shows the source's own look; pausing returns to the converted still.

Why a drag is not a decode, when a proxy appears and what each path costs are in [preview (Chinese and English)](../preview.md#english).

## Encoding and colour

| Purpose | Encoders | Default container | Default audio |
| --- | --- | --- | --- |
| Quick share | Hardware: QSV on Windows, VideoToolbox on macOS; HEVC / AV1 / H.264 | MP4 | AAC for HEVC and H.264, Opus for AV1 |
| Software archive | x265 / SVT-AV1 / x264 | MKV | The original track, copied |

Container, sampling, bit depth, colour range and audio are chosen separately. Quick share defaults to SDR 8-bit and HDR 10-bit; software archive keeps the source depth within what the encoder allows (8 / 10 / 12-bit for HEVC, 8 / 10-bit for AVC and AV1).

Software archive keeps the source sampling and the Limited / Full range; RGB input becomes 4:4:4 YCbCr, while AV1 and quick share use 4:2:0. Sampling and depth can be reduced within the source's ceiling. FLAC covers integer PCM and lossless tracks and travels in MKV.

SDR stays SDR, HLG and PQ keep HDR, and a recognised Log curve becomes HLG; the input can be declared by hand under input interpretation and camera curve. Full parameters are in [recommended-presets.json](../../Assets/recommended-presets.json), measurements in the [encoding benchmark (Chinese and English)](../benchmarks/encoding-benchmark.md#english), and the pipeline in [colour conversion (Chinese and English)](../color-conversion.md#english).

## Command line

On Windows the executable is the command line; in a terminal, set the output encoding first:

```powershell
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
./LumaRecode.exe probe clip.mp4 --json | ConvertFrom-Json
./LumaRecode.exe convert clip.mp4 --preset archive-hevc
./LumaRecode.exe convert dlog.mp4 --input-kind log --profile pocket3 --range hdr
```

On macOS there are four commands, and conversion behaves as the interface does:

```bash
LumaRecode.app/Contents/MacOS/LumaRecode convert clip.mp4 -o out.mkv \
  --purpose archive --codec hevc --input-kind sdr
LumaRecode.app/Contents/MacOS/LumaRecode doctor
```

Every command, the batch usage, the exit codes and the JSON shape are in the [command line reference](../cli/en.md).

## Building from source

Needs .NET SDK 11.0.100 (pinned in `global.json`) and Rust 1.90 or later; macOS also needs Xcode 27 and Swift 6.

```powershell
git clone https://github.com/MIKU552/LumaRecode-WBNEXT.git
cd LumaRecode-WBNEXT
./tools/Build-Native.ps1 -Configuration Release -Target X64   # the Rust core
./build.ps1 -Target X64                                       # the Windows single file
```

```bash
# macOS: core, Swift package, .app and archive in one run
./app-macos/scripts/build-macos.sh --skip-dmg --test
```

`build.ps1` uses JIT by default, `-Compilation Aot` compiles ahead of time, and `-Target` accepts `Native`, `X64`, `Arm64` and `Apx`. `./tools/Check-Source.ps1` runs the source checks; the projects under `qa/` cover parity, performance and memory.

## Project layout

```text
native/     Rust core: rules, parameters, colour decisions and the C ABI
Core/       .NET side: probing, plan building, FFmpeg invocation
Interop/    Managed bindings for the shared core
App/        Windows interface (WinUI 3)
Bundle/     Windows single-file packaging
Packaging/  Windows build and release entry points, the FFmpeg pin
app-macos/  macOS application (SwiftUI), command line and packaging scripts
Assets/     LUTs, encoding presets and the record of where assets came from
tools/      Build, licence collection and the localisation table generator
qa/         Parity, performance and memory checks
docs/       Guides, development notes and the rewrite record
licenses/   Third-party licences, notices and source lists
```

## Signing and licensing

Windows packages are **unsigned**. That is the project's decision, and no code-signing certificate is sought; the release page publishes `SHA256SUMS.txt` for checking, and the SmartScreen prompt on first run is expected rather than something to switch off.

macOS packages carry a free ad-hoc signature, with no Apple Developer ID and no notarisation; the first open needs "Open Anyway" in System Settings → Privacy & Security, and Gatekeeper stays on.

The FFmpeg inside a `-full` package is a **separate program** distributed under GPL-3.0: its licence and source list travel in `Licenses/` and `SOURCES.txt`, while the application remains MIT. They talk over a subprocess and do not link, so each keeps its own licence.

There is no telemetry: nothing is uploaded automatically, and the application reaches the network only when you open a link or use the system share sheet. It never downloads FFmpeg on your behalf.

## Development and licence

The WBNEXT rewrite was assisted by WorkBuddy (DeepSeek-V4.1-Flash-1017, high reasoning, 1M context); upstream 4.4.3 was written by Codex on Windows with GPT-6.1 Sol. **[MIKU552](https://github.com/MIKU552)** owns the requirements, the devices and the footage, and verifies on real hardware.

First-party code, documentation, artwork and the camera Log LUTs the project generates are under the **[MIT License](../../LICENSE)**. Third-party LUTs, fonts and runtimes are listed with their licences in [NOTICE](../../NOTICE) and [third-party components](../../Assets/THIRD_PARTY.md).

## Documentation

- [Preview and playback (Chinese and English)](../preview.md#english)
- [Command line](../cli/en.md)
- [Colour conversion (Chinese and English)](../color-conversion.md#english)
- [Development and distribution (Chinese and English)](../dependencies.md#english)
- [Performance (Chinese and English)](../performance.md#english)
- [Encoding benchmark (Chinese and English)](../benchmarks/encoding-benchmark.md#english)
- [Rewrite record (Chinese and English)](../refactor/README.md#english)
- [Changelog (Chinese and English)](../../CHANGELOG.md#english)
