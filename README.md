<p align="center">
  <img src="Brand/LumaRecode.svg" width="104" height="104" alt="LumaRecode 图标" />
</p>
<h1 align="center">映码 · LumaRecode WBNEXT</h1>

简体中文 | [English](docs/readme/en.md) | [日本語](docs/readme/ja.md) | [Español](docs/readme/es.md)

Windows 与 macOS 上的视频转码与色彩转换工具。规则、参数与色彩决策集中在一个 Rust 核心，两个原生前端各自负责自己的界面：Windows 是 WinUI 3，macOS 是 SwiftUI 应用加命令行。编解码全部交给 FFmpeg。

> **WBNEXT 是重构版，不是上游的正式版本。** 基线为 [LumaRecode 4.4.3](https://github.com/MIKU552/LumaRecode)，219 个提交已合并到 `main`，标签 `v5.1.1`。重构由 WorkBuddy 协助完成；发布包见 [Releases](https://github.com/MIKU552/LumaRecode-WBNEXT/releases)，逐阶段记录见[实施记录](docs/refactor/README.md)。

[下载](https://github.com/MIKU552/LumaRecode-WBNEXT/releases/latest) · [文档](docs/README.md) · [命令行](docs/cli/zh-CN.md) · [更新记录](CHANGELOG.md)

## 重构了什么

上游只有 Windows 一套实现。现在同一份规则被两个宿主共用：

- **一个核心**：`native/` 用 Rust 写规则、参数与色彩决策，经 C ABI 暴露给 .NET 与 Swift。两边的数字由 1881 项对照检查逐条钉住，任一侧漂移即失败。
- **macOS 获得了完整应用**：预览、时间轴、导出、共享，以及终端入口 `convert`、`doctor`、`motionphoto`、`hdr10plus`。
- **Windows 保持不变**：QSV 快速分享、Apx 目标、预设与界面行为按原样保留，重构没有借机改动产品决策。

## 功能

- **预览与播放**：时间轴可拖动、可播放暂停、可按帧步进；起止帧与动态照片范围就地设定。代价与边界见[预览与播放](docs/preview.md)。
- **转码**：HEVC / AV1 / H.264，MP4 / MKV；快速分享走硬件，软件归档走 CPU。
- **色彩**：DJI D-Log M、Samsung Log、Mi-Log、Apple Log 与 Apple Log 2 转 HLG HDR 或 Rec.709 SDR，HLG / PQ 转 SDR；ProRes RAW 按相机白平衡、矩阵与增益显影。
- **HDR 细节**：Dolby Vision（单层 5、8.1、8.4、10.1、10.4）与 HDR10+ 识别，软件编码时保留动态元数据。
- **图片与动态照片**：HDR AVIF、Ultra HDR JPEG、SDR JPEG / PNG；JPEG 可封装 Android 动态照片视频。
- **素材感知**：读取分辨率、帧率、位深、色彩标签与音轨，据此设置默认值；色度采样、Limited / Full 范围、FLAC 无损音频均可调。
- **两个平台各自贴合系统**：Windows 用 Mica、强调色与系统通知；macOS 用原生窗口与共享面板。
- **四语界面**：简体中文、English、日本語、Español；Windows 与 macOS 各自跟随系统语言与主题。
- **命令行**：Windows 侧支持批量、配置文件、参数预演与 JSON 事件；macOS 侧提供转换、探测与两个专用命令。

## 下载与安装

每个架构两个包：普通包要求自备 FFmpeg，`-full` 包已内嵌。程序自带运行时，不需要先装 .NET 或 Rust。

| 下载文件 | 平台 | FFmpeg |
| --- | --- | --- |
| `LumaRecode-<版本>-winx64.zip` | Windows 11 x64 | 自备 |
| `LumaRecode-<版本>-winx64-full.zip` | Windows 11 x64 | 内嵌 |
| `LumaRecode-<版本>-winarm64.zip` | Windows 11 ARM64 | 自备 |
| `LumaRecode-<版本>-winarm64-full.zip` | Windows 11 ARM64 | 内嵌 |
| `LumaRecode-<版本>-arm64.zip` | macOS 27 及以上，Apple 芯片 | 自备 |
| `LumaRecode-<版本>-arm64-full.zip` | macOS 27 及以上，Apple 芯片 | 内嵌（含 libplacebo 所需的 MoltenVK） |

自备 FFmpeg 时，程序首次运行从 `PATH` 查找 `ffmpeg` 与 `ffprobe`，也可在设置中指定路径；需要 `zscale`、`lut3d`，HDR / Log 转 SDR 还需要 `libplacebo` 与 Vulkan。

## 快速开始

1. 按上表下载对应包，解压后直接运行，无需安装。
2. 首次运行先确认 FFmpeg：`-full` 包无需操作；普通包若未找到，会在设置里给出提示。
3. 拖入视频或选择文件，程序读出参数并给出默认输出。
4. 需要裁剪或挑选画面时打开预览面板（见下节）。
5. 确认保存位置与预设，点击“开始转换”。

macOS 版解压得到 `LumaRecode.app`；首次打开需在“系统设置 → 隐私与安全性”中选择“仍要打开”（见[签名与许可](#签名与许可)）。

## 预览与播放

“预览与逐帧裁剪”是一个覆盖窗口的面板：上方画面随窗口缩放，下方时间轴紧贴其下。

- 拖动时间轴即时出图；点“播放”可连续播放（默认直接把原文件交给系统播放器），播放中也能拖动跳转。
- “上一帧 / 下一帧”在暂停状态下逐帧步进；帧号框接受帧号，也接受 `00:01:23.12`。
- “设为起始帧 / 设为末尾帧”把当前帧写进范围，每个边界旁还能直接输入时刻；动态照片的范围用的是同一个面板。
- 播放显示原片本色，暂停切回转换后的精确静帧。

为什么拖动不等于逐帧解码、代理何时生成、各条路径要多久，都写在[预览与播放](docs/preview.md)里。

## 编码与色彩

| 用途 | 编码器 | 默认封装 | 默认音频 |
| --- | --- | --- | --- |
| 快速分享 | 硬件：QSV（Windows）/ VideoToolbox（macOS）；HEVC / AV1 / H.264 | MP4 | HEVC、H.264 用 AAC；AV1 用 Opus |
| 软件归档 | x265 / SVT-AV1 / x264 | MKV | 复制原音轨 |

封装、采样、位深、色彩范围与音频可单独选择。快速分享默认 SDR 8 位、HDR 10 位；软件归档默认保留原片位深，按编码器上限选择（HEVC 8 / 10 / 12 位，AVC 与 AV1 8 / 10 位）。

软件归档默认保持原采样与 Limited / Full 范围；RGB 输入转 4:4:4 YCbCr，AV1 与快速分享使用 4:2:0。采样与位深可在原片上限内向下选择。FLAC 用于可确认的整数 PCM 与无损音轨，使用 MKV 封装。

SDR 输出 SDR，HLG / PQ 默认保留 HDR，已识别曲线的 Log 默认转 HLG；可在“输入解释”和“相机曲线”中手动指定。完整参数见 [recommended-presets.json](Assets/recommended-presets.json)，测试结果见[编码预设测试](docs/benchmarks/encoding-benchmark.md#简体中文)，处理流程见[色彩转换](docs/color-conversion.md)。

## 命令行

Windows 版是可执行文件本身，PowerShell 7 中建议先设定输出编码：

```powershell
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
./LumaRecode.exe probe clip.mp4 --json | ConvertFrom-Json
./LumaRecode.exe convert clip.mp4 --preset archive-hevc
./LumaRecode.exe convert dlog.mp4 --input-kind log --profile pocket3 --range hdr
```

macOS 版只有四个命令，转换行为与界面一致：

```bash
LumaRecode.app/Contents/MacOS/LumaRecode convert clip.mp4 -o out.mkv \
  --purpose archive --codec hevc --input-kind sdr
LumaRecode.app/Contents/MacOS/LumaRecode doctor
```

全部命令、批量用法、退出码与 JSON 结构见[命令行文档](docs/cli/zh-CN.md)。

## 从源码构建

需要 .NET SDK 11.0.100（`global.json` 钉死）、Rust 1.90 或更新；macOS 另需 Xcode 27 与 Swift 6。

```powershell
git clone https://github.com/MIKU552/LumaRecode-WBNEXT.git
cd LumaRecode-WBNEXT
./tools/Build-Native.ps1 -Configuration Release -Target X64   # 编 Rust 核心
./build.ps1 -Target X64                                       # 出 Windows 单文件
```

```bash
# macOS：核心、Swift 包、.app 与归档一次做完
./app-macos/scripts/build-macos.sh --skip-dmg --test
```

`build.ps1` 默认 JIT，`-Compilation Aot` 走发布时编译，`-Target` 可取 `Native`、`X64`、`Arm64`、`Apx`。`./tools/Check-Source.ps1` 跑源码级检查，`qa/` 下的检查覆盖对照、性能与内存。

## 项目结构

```text
native/     Rust 核心：规则、参数、色彩决策与 C ABI
Core/       .NET 侧：素材探测、计划构建、FFmpeg 调用
Interop/    共享核心的托管绑定
App/        Windows 界面（WinUI 3）
Bundle/     Windows 单文件打包
Packaging/  Windows 构建与发布入口、FFmpeg 版本钉
app-macos/  macOS 应用（SwiftUI）、命令行入口与打包脚本
Assets/     LUT、编码预设与资源来源记录
tools/      构建、许可收集与本地化表生成
qa/         对照检查、性能与内存采样
docs/       使用说明、开发文档与重构记录
licenses/   第三方许可、声明与来源清单
```

## 签名与许可

Windows 包**不签名**，这是项目的明确决定，不申请代码签名证书；发布页给出 `SHA256SUMS.txt` 供核对，首次运行的 SmartScreen 提示属预期，无需关闭系统防护。

macOS 包使用免费 ad-hoc 签名，不使用 Apple Developer ID，也未公证；首次打开需在“系统设置 → 隐私与安全性”中选择“仍要打开”，无需关闭 Gatekeeper。

`-full` 包内嵌的 FFmpeg 是**独立程序**，按 GPL-3.0 分发：许可证与源码清单随包放在 `Licenses/` 与 `SOURCES.txt`，应用本身仍是 MIT。两者通过子进程协作，不链接，各自保持自己的许可证。

程序不含遥测，不自动上传诊断或素材；只有你主动打开外部链接或使用系统共享时才联网。程序也不代为下载 FFmpeg。

## 开发协助与许可

WBNEXT 重构由 WorkBuddy（DeepSeek-V4.1-Flash-1017，极高推理，1M 上下文）协助完成；上游 4.4.3 由 Windows 版 Codex 使用 GPT-6.1 Sol 完成。**[MIKU552](https://github.com/MIKU552)** 负责需求、设备与素材，并做真机核验。

自主代码、文档、图形与项目生成的相机 Log LUT 采用 **[MIT License](LICENSE)**。第三方 LUT、字体与运行时的许可和来源见 [NOTICE](NOTICE) 与[第三方组件](Assets/THIRD_PARTY.md)。

## 文档

- [预览与播放](docs/preview.md)
- [命令行](docs/cli/zh-CN.md)
- [色彩转换](docs/color-conversion.md)
- [开发与分发](docs/dependencies.md)
- [性能优化](docs/performance.md)
- [编码预设测试](docs/benchmarks/encoding-benchmark.md#简体中文)
- [重构实施记录](docs/refactor/README.md)
- [更新记录](CHANGELOG.md)
