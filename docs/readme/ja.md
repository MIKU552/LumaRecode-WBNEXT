<p align="center">
  <img src="../../Brand/LumaRecode.svg" width="104" height="104" alt="LumaRecode のアイコン" />
</p>
<h1 align="center">映码 · LumaRecode WBNEXT</h1>

[简体中文](../../README.md) | [English](en.md) | 日本語 | [Español](es.md)

Windows と macOS 向けの動画変換・色変換ツールです。規則、パラメーター、色の判断はひとつの Rust コアにまとまり、各プラットフォームが自前のネイティブ UI を持ちます。Windows は WinUI 3、macOS は SwiftUI アプリとコマンドラインです。エンコードとデコードは FFmpeg が担います。

> **WBNEXT は作り直した版であり、上流の正式リリースではありません。** [LumaRecode 4.4.3](https://github.com/MIKU552/LumaRecode) を土台に、219 のコミットを `main` に統合し、タグは `v5.1.1` です。作り直しは WorkBuddy の支援で進めました。配布物は [Releases](https://github.com/MIKU552/LumaRecode-WBNEXT/releases)、段階ごとの記録は[実施記録（中国語・英語）](../refactor/README.md#english)にあります。

[ダウンロード](https://github.com/MIKU552/LumaRecode-WBNEXT/releases/latest) · [ドキュメント（中国語・英語）](../README.md#english) · [コマンドライン](../cli/ja.md) · [変更履歴（中国語・英語）](../../CHANGELOG.md#english)

## 作り直しで変わったこと

上流は Windows 用の実装がひとつだけでした。いまは同じ規則がふたつの宿主に働きます。

- **コアはひとつ**: `native/` が規則、パラメーター、色の判断を Rust で持ち、C ABI で .NET と Swift に公開します。1881 項目の突き合わせが両者の数値を固定し、どちらかがずれればビルドが落ちます。
- **macOS に完全なアプリ**: プレビュー、タイムライン、書き出し、共有、そして `convert`、`doctor`、`motionphoto`、`hdr10plus` の端末入口。
- **Windows は変えない**: QSV のクイック共有、Apx ターゲット、プリセット、画面の挙動はこれまでどおりです。作り直しを口実に製品の判断は変えていません。

## 機能

- **プレビューと再生**: タイムラインはドラッグでき、再生、一時停止、コマ送りができます。範囲と動画付き写真の境界もその場で決められます。所要時間と制約は[プレビュー（中国語・英語）](../preview.md#english)に。
- **変換**: HEVC / AV1 / H.264、MP4 / MKV。クイック共有はハードウェア、ソフトウェア保管は CPU を使います。
- **色**: DJI D-Log M、Samsung Log、Mi-Log、Apple Log、Apple Log 2 から HLG HDR または Rec.709 SDR へ。HLG / PQ から SDR へも。ProRes RAW はカメラのホワイトバランス、行列、ゲインで現像します。
- **HDR の細部**: Dolby Vision（単層 5、8.1、8.4、10.1、10.4）と HDR10+ を判別し、ソフトウェアエンコードでは動的メタデータを保ちます。
- **静止画と動画付き写真**: HDR AVIF、Ultra HDR JPEG、SDR JPEG / PNG。JPEG には Android の動画付き写真を入れられます。
- **素材を読む**: 解像度、フレームレート、ビット深度、色タグ、音声トラックを読み、初期値を決めます。クロマ、Limited / Full、可逆 FLAC も調整できます。
- **各プラットフォームが OS に合わせる**: Windows は Mica、アクセント色、通知。macOS はネイティブのウィンドウと共有パネル。
- **4 言語の画面**: 簡体字中国語、英語、日本語、スペイン語。言語とテーマは各 OS の設定に従います。
- **コマンドライン**: Windows は一括処理、設定ファイル、事前確認、JSON イベント。macOS は変換、調査、専用コマンド 2 つ。

## ダウンロードと導入

アーキテクチャごとに 2 種類のパッケージがあります。通常版は FFmpeg を自分で用意し、`-full` 版は同梱します。実行環境は同梱されるので、.NET や Rust を先に入れる必要はありません。

| ダウンロード | プラットフォーム | FFmpeg |
| --- | --- | --- |
| `LumaRecode-<バージョン>-winx64.zip` | Windows 11 x64 | 各自で用意 |
| `LumaRecode-<バージョン>-winx64-full.zip` | Windows 11 x64 | 同梱 |
| `LumaRecode-<バージョン>-winarm64.zip` | Windows 11 ARM64 | 各自で用意 |
| `LumaRecode-<バージョン>-winarm64-full.zip` | Windows 11 ARM64 | 同梱 |
| `LumaRecode-<バージョン>-arm64.zip` | macOS 27 以降、Apple シリコン | 各自で用意 |
| `LumaRecode-<バージョン>-arm64-full.zip` | macOS 27 以降、Apple シリコン | 同梱（libplacebo に必要な MoltenVK を含む） |

FFmpeg を自分で用意する場合、初回起動時に `PATH` から `ffmpeg` と `ffprobe` を探し、設定で場所も指定できます。`zscale` と `lut3d`、HDR / Log から SDR への変換には `libplacebo` と Vulkan が必要です。

## はじめかた

1. 上の表から端末に合うパッケージをダウンロードして展開します。インストールはありません。
2. 初回起動で FFmpeg を確認します。`-full` 版はそのままで、通常版は見つからないと設定に表示されます。
3. 動画をドラッグするかファイルを選ぶと、パラメーターを読み、既定の出力を提案します。
4. 切り出しやコマ選びが必要なら、プレビューパネルを開きます（次の節）。
5. 保存先とプリセットを確認して開始します。

macOS 版は展開すると `LumaRecode.app` になります。初回は「システム設定 → プライバシーとセキュリティ」で「このまま開く」を選びます（[署名とライセンス](#署名とライセンス)）。

## プレビューと再生

「プレビューとコマ単位の切り出し」はウィンドウに重なるパネルです。上の映像はウィンドウに合わせて拡大縮小し、タイムラインはそのすぐ下に付きます。

- タイムラインをドラッグすると即座にコマが出ます。再生は連続で進み、既定では元のファイルをそのまま OS のプレーヤーに渡します。再生中もドラッグで移動できます。
- 「前のコマ / 次のコマ」は一時停止中に 1 コマずつ進みます。コマ番号の欄は番号でも `00:01:23.12` のような時刻でも受け付けます。
- 「開始に設定 / 終了に設定」は現在のコマを範囲に書き込み、境界の横には時刻も直接入力できます。動画付き写真の範囲も同じパネルです。
- 再生は素材そのものの見え方で、一時停止すると変換後の正確なコマに戻ります。

ドラッグがデコードではない理由、代理ファイルを作る条件、それぞれの経路の所要時間は[プレビュー（中国語・英語）](../preview.md#english)にまとめています。

## エンコードと色

| 用途 | エンコーダー | 既定のコンテナー | 既定の音声 |
| --- | --- | --- | --- |
| クイック共有 | ハードウェア: Windows は QSV、macOS は VideoToolbox。HEVC / AV1 / H.264 | MP4 | HEVC と H.264 は AAC、AV1 は Opus |
| ソフトウェア保管 | x265 / SVT-AV1 / x264 | MKV | 元のトラックをコピー |

コンテナー、クロマ、ビット深度、色範囲、音声は個別に選べます。クイック共有は SDR 8 ビットと HDR 10 ビットが既定で、ソフトウェア保管はエンコーダーの上限内で素材の深度を保ちます（HEVC は 8 / 10 / 12 ビット、AVC と AV1 は 8 / 10 ビット）。

ソフトウェア保管は素材のクロマと Limited / Full を保ちます。RGB 入力は 4:4:4 YCbCr になり、AV1 とクイック共有は 4:2:0 を使います。クロマと深度は素材の上限内で下げられます。FLAC は整数 PCM と可逆トラックを扱い、MKV に入ります。

SDR は SDR のまま、HLG と PQ は HDR を保ち、判別した Log は HLG になります。入力の解釈とカメラ曲線で手動指定もできます。全パラメーターは [recommended-presets.json](../../Assets/recommended-presets.json)、計測は[エンコード検証（中国語・英語）](../benchmarks/encoding-benchmark.md#english)、処理の流れは[色変換（中国語・英語）](../color-conversion.md#english)にあります。

## コマンドライン

Windows では実行ファイル自体がコマンドラインです。端末ではまず出力の符号化を設定します。

```powershell
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
./LumaRecode.exe probe clip.mp4 --json | ConvertFrom-Json
./LumaRecode.exe convert clip.mp4 --preset archive-hevc
./LumaRecode.exe convert dlog.mp4 --input-kind log --profile pocket3 --range hdr
```

macOS ではコマンドは 4 つで、変換の挙動は画面と同じです。

```bash
LumaRecode.app/Contents/MacOS/LumaRecode convert clip.mp4 -o out.mkv \
  --purpose archive --codec hevc --input-kind sdr
LumaRecode.app/Contents/MacOS/LumaRecode doctor
```

すべてのコマンド、一括処理、終了コード、JSON の形は[コマンドラインの資料](../cli/ja.md)にあります。

## ソースから作る

.NET SDK 11.0.100（`global.json` で固定）と Rust 1.90 以降が必要です。macOS では Xcode 27 と Swift 6 も要ります。

```powershell
git clone https://github.com/MIKU552/LumaRecode-WBNEXT.git
cd LumaRecode-WBNEXT
./tools/Build-Native.ps1 -Configuration Release -Target X64   # Rust コア
./build.ps1 -Target X64                                       # Windows の単一ファイル
```

```bash
# macOS: コア、Swift パッケージ、.app、書庫を一度に
./app-macos/scripts/build-macos.sh --skip-dmg --test
```

`build.ps1` は既定で JIT、`-Compilation Aot` は事前コンパイル、`-Target` は `Native`、`X64`、`Arm64`、`Apx` を受け付けます。`./tools/Check-Source.ps1` がソース検査を実行し、`qa/` の各プロジェクトが突き合わせ、性能、メモリを確認します。

## プロジェクト構成

```text
native/     Rust コア: 規則、パラメーター、色の判断、C ABI
Core/       .NET 側: 素材の調査、計画の組み立て、FFmpeg の呼び出し
Interop/    共有コアのマネージド束縛
App/        Windows の画面（WinUI 3）
Bundle/     Windows の単一ファイル化
Packaging/  Windows のビルドと配布の入口、FFmpeg の固定
app-macos/  macOS アプリ（SwiftUI）、コマンドライン、梱包スクリプト
Assets/     LUT、エンコードのプリセット、素材の出所の記録
tools/      ビルド、ライセンス収集、表示文言の生成
qa/         突き合わせ、性能、メモリの検査
docs/       利用案内、開発資料、作り直しの記録
licenses/   第三者ライセンス、告知、出所の一覧
```

## 署名とライセンス

Windows のパッケージは**署名しません**。これはプロジェクトの判断で、コード署名の証明書も取得しません。配布ページに `SHA256SUMS.txt` があり、初回起動の SmartScreen の表示は想定内で、システムの保護を切る必要はありません。

macOS のパッケージは無償の ad-hoc 署名で、Apple Developer ID も公証も使いません。初回は「システム設定 → プライバシーとセキュリティ」で「このまま開く」を選び、Gatekeeper は有効のままにします。

`-full` 版に入る FFmpeg は**独立したプログラム**で GPL-3.0 に従います。ライセンスとソースの一覧は `Licenses/` と `SOURCES.txt` に同梱し、アプリ本体は MIT のままです。両者は子プロセスで協力し、リンクしないため、それぞれが自分のライセンスを保ちます。

計測や素材を自動で送ることはありません。外部リンクを開くか OS の共有を使うときだけ通信します。FFmpeg を代わりにダウンロードすることもありません。

## 開発とライセンス

WBNEXT の作り直しは WorkBuddy（DeepSeek-V4.1-Flash-1017、高い推論、1M コンテキスト）の支援で進めました。上流の 4.4.3 は Windows 版の Codex が GPT-6.1 Sol で書いたものです。**[MIKU552](https://github.com/MIKU552)** が要件、機材、素材を担い、実機で確認しています。

自前のコード、文書、図版、プロジェクトが生成するカメラ Log の LUT は **[MIT ライセンス（英語）](../../LICENSE)** です。第三者の LUT、書体、実行環境のライセンスと出所は [NOTICE（英語）](../../NOTICE) と[第三者コンポーネント（中国語・英語）](../../Assets/THIRD_PARTY.md#english)にあります。

## ドキュメント

- [プレビューと再生（中国語・英語）](../preview.md#english)
- [コマンドライン](../cli/ja.md)
- [色変換（中国語・英語）](../color-conversion.md#english)
- [開発と配布（中国語・英語）](../dependencies.md#english)
- [性能（中国語・英語）](../performance.md#english)
- [エンコード検証（中国語・英語）](../benchmarks/encoding-benchmark.md#english)
- [作り直しの記録（中国語・英語）](../refactor/README.md#english)
- [変更履歴（中国語・英語）](../../CHANGELOG.md#english)
