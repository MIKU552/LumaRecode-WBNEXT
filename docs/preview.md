# 预览与播放 / Preview and playback

[简体中文](#简体中文) · [English](#english)

## 简体中文

预览面板要同时满足两件互相冲突的事：拖动时要立刻有画面，取帧时又必须是原画的准确一帧。这里说明两条路各自怎么走、花多少时间，以及播放为什么依赖系统解码器。

### 三层结构

| 层 | 文件 | 职责 |
| --- | --- | --- |
| 索引 | `Core/FrameTimeline.cs` | 把显示帧建成索引；渐进式编码用压缩包时间戳，其余用解码顺序 |
| 取帧 | `Core/FramePreview.cs` | 一个 ffmpeg 进程出一张 PNG，从标准输出取回 |
| 合并 | `Core/FramePreviewSession.cs` | 单个工作线程 + 最近请求优先 + 8 MB LRU 缓存 |

时间轴给出的位置是**时间戳**，不是"帧号 ÷ 帧率"：素材首帧常不从 0 开始，可变帧率也不成立。帧号输入框里的 `00:01:23.12` 因此先解析成时间，再回到索引里查最近的一帧。

### 单帧渲染

```
ffmpeg -threads:v 4 -filter_threads 2 [-noaccurate_seek] \
       -seek_timestamp 1 -ss <秒> -i <源> \
       -vf "scale=<512|1024>,<色彩链>,iccgen=..." \
       -frames:v 1 -c:v png -f image2pipe pipe:1
```

- `-ss` 放在 `-i` 之前是输入寻址，ffmpeg 跳到关键帧再向前解；
- `-noaccurate_seek` 只在拖动时加：停在关键帧，省掉"解码到精确帧"那一段；
- 缩放排在色彩链之前，512px 上做 LUT 与色调映射比 4K 便宜一个数量级；
- PNG 直接从管道取，不落临时文件。

4K 长 GOP 素材上，一次精确取帧在数百毫秒到数秒之间，取决于关键帧间隔——这就是拖动需要另一条路的原因。

### 缩略带

第一次拖动时，后台用**一次**顺序扫描生成约 120 张 360px 的静帧（`fps=总数/时长`），拖动直接换文件，因此跟手；松手后仍走单帧渲染取精确画面。

- 只占 2 个线程，避免与交互渲染抢机器；
- 生成期间状态栏不写提示，拖动本身仍可用（只是退回较慢的路径）；
- 换素材即丢弃。

### 播放

播放交给系统播放器（`MediaPlayerElement`），默认**直接把原文件交给它**——不转码、不产生临时文件。只有播放器报 `MediaFailed`（格式不受支持）时才生成代理：

1. 源本身是 H.264 8-bit SDR：**流拷贝** remux 成 MP4，几乎不耗时；
2. 其余情况：转一份 540p / `ultrafast` / CRF 26 的代理，走与静帧相同的色彩链。

能播什么由 Windows 决定：H.264 总是可以；HEVC 需要「HEVC 视频扩展」；MKV、ProRes、ProRes RAW 通常打不开。

### 两条路的代价

| 路径 | 何时用 | 典型耗时 |
| --- | --- | --- |
| 静帧（缩略带） | 拖动中，带已生成 | 即时 |
| 静帧（近似寻帧） | 拖动中，带未生成 | 0.2–0.5 s |
| 单帧（精确寻帧） | 松手、步进 | 0.5–5 s，取决于 GOP |
| 直接播放 | 按下播放 | 立即 |
| 代理播放 | 播放器拒绝该格式 | 拷贝数秒 / 转码数十秒 |

### 颜色上的取舍

播放显示的是**原片本色**：Log 素材是灰的，HLG 偏亮。暂停后切回转换后的精确静帧。这样"看动态"和"验颜色"各用各自合适的手段；若需要播放时也带转换结果，只能走代理，因为它经过同一条色彩链。

## English

The panel has to satisfy two conflicting demands: a drag needs a picture immediately, while a frame that is inspected must be the exact frame of the original. This page records how each path works, what it costs, and why playback depends on the system decoder.

### Three layers

| Layer | File | Responsibility |
| --- | --- | --- |
| Index | `Core/FrameTimeline.cs` | Builds the display-frame index; packet timestamps for progressive codecs, decoded order otherwise |
| Frame | `Core/FramePreview.cs` | One FFmpeg process per frame, PNG read back from stdout |
| Queue | `Core/FramePreviewSession.cs` | One worker, latest request wins, 8 MB LRU cache |

The timeline yields a **timestamp**, not "frame number divided by frame rate": media rarely starts at zero, and variable frame rates break the division. A value such as `00:01:23.12` in the frame box is therefore parsed into a time and looked up in the index.

### One frame

```
ffmpeg -threads:v 4 -filter_threads 2 [-noaccurate_seek] \
       -seek_timestamp 1 -ss <seconds> -i <source> \
       -vf "scale=<512|1024>,<colour chain>,iccgen=..." \
       -frames:v 1 -c:v png -f image2pipe pipe:1
```

- `-ss` before `-i` is input seeking: FFmpeg jumps to a keyframe and decodes forward;
- `-noaccurate_seek` appears only while dragging, so the nearest keyframe is enough;
- scaling precedes the colour chain, which makes a 512px LUT and tone map an order of magnitude cheaper than 4K;
- the PNG arrives through a pipe, with no temporary file.

On 4K long-GOP material an exact frame costs hundreds of milliseconds to seconds, set by the keyframe interval — which is why a drag needs another route.

### The strip

On the first drag the panel builds about 120 stills at 360px in **one** pass (`fps = count / duration`); a drag then swaps a file and follows the pointer, while the exact frame is still decoded on release.

- two threads only, so it does not compete with the interactive render;
- it writes nothing to the status line, and dragging keeps working while it builds;
- it is discarded when the source changes.

### Playback

Playback belongs to the system player (`MediaPlayerElement`), and the **original file is handed to it directly** — no transcode, no temporary file. A proxy is built only after the player reports `MediaFailed`:

1. already H.264 8-bit SDR: remuxed by stream copy, nearly free;
2. otherwise: a 540p / `ultrafast` / CRF 26 proxy through the same colour chain.

What can be played is Windows' decision: H.264 always; HEVC only with the HEVC Video Extension; MKV, ProRes and ProRes RAW usually not at all.

### What each path costs

| Path | When | Typical |
| --- | --- | --- |
| Strip still | Dragging, strip ready | Immediate |
| Approximate frame | Dragging, no strip yet | 0.2–0.5 s |
| Exact frame | Release, stepping | 0.5–5 s, by GOP |
| Direct playback | Pressing play | Immediate |
| Proxy playback | The player refused the format | Seconds to remux, tens to transcribe |

### The colour trade

Playing shows the **source as it is**: log footage looks flat, HLG looks bright. Pausing returns to the converted still. Motion is judged by playing, colour by pausing; a proxy is the only way to have both at once, because it passes through the same colour chain.
