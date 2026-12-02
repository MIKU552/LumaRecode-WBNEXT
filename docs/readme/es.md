<p align="center">
  <img src="../../Brand/LumaRecode.svg" width="104" height="104" alt="Icono de LumaRecode" />
</p>
<h1 align="center">LumaRecode WBNEXT</h1>

[简体中文](../../README.md) | [English](en.md) | [日本語](ja.md) | Español

Herramienta de transcodificación de vídeo y conversión de color para Windows y macOS. Las reglas, los parámetros y las decisiones de color viven en un único núcleo en Rust, y cada plataforma tiene su propio front end nativo: WinUI 3 en Windows, una aplicación SwiftUI y una línea de comandos en macOS. La codificación y la decodificación son de FFmpeg.

> **WBNEXT es una reescritura, no una versión oficial del proyecto original.** Parte de [LumaRecode 4.4.3](https://github.com/MIKU552/LumaRecode), con 219 confirmaciones fusionadas en `main` y la etiqueta `v5.1.1`. La reescritura contó con la asistencia de WorkBuddy; los paquetes están en [Releases](https://github.com/MIKU552/LumaRecode-WBNEXT/releases) y el registro por etapas en las [notas de implementación (chino e inglés)](../refactor/README.md#english).

[Descargar](https://github.com/MIKU552/LumaRecode-WBNEXT/releases/latest) · [Documentación (chino e inglés)](../README.md#english) · [Línea de comandos](../cli/es.md) · [Cambios (chino e inglés)](../../CHANGELOG.md#english)

## Qué cambió la reescritura

El proyecto original tenía una sola implementación, para Windows. Ahora un mismo conjunto de reglas sirve a dos anfitriones:

- **Un núcleo**: `native/` contiene las reglas, los parámetros y las decisiones de color en Rust, expuestos mediante una ABI de C a .NET y a Swift. 1881 comparaciones de paridad fijan los números de ambos lados: si uno se desvía, la compilación falla.
- **macOS recibió una aplicación completa**: vista previa, línea de tiempo, exportación, compartir y una entrada de terminal con `convert`, `doctor`, `motionphoto` y `hdr10plus`.
- **Windows no cambió**: la ruta rápida con QSV, el objetivo Apx, los preajustes y la interfaz se comportan como antes. La reescritura no aprovechó para cambiar decisiones de producto.

## Funciones

- **Vista previa y reproducción**: la línea de tiempo se arrastra, reproduce, pausa y avanza fotograma a fotograma; los rangos y los límites de la foto en movimiento se fijan ahí mismo. Costes y límites en [vista previa (chino e inglés)](../preview.md#english).
- **Transcodificación**: HEVC / AV1 / H.264 en MP4 / MKV; compartir usa hardware y archivar usa la CPU.
- **Color**: DJI D-Log M, Samsung Log, Mi-Log, Apple Log y Apple Log 2 a HLG HDR o Rec.709 SDR; HLG / PQ a SDR; ProRes RAW se revela con el balance de blancos, la matriz y la ganancia de la cámara.
- **Detalle HDR**: se reconocen Dolby Vision (capa única 5, 8.1, 8.4, 10.1, 10.4) y HDR10+, y la codificación por software conserva los metadatos dinámicos.
- **Imágenes y fotos en movimiento**: HDR AVIF, Ultra HDR JPEG, SDR JPEG / PNG; un JPEG puede llevar el vídeo de una foto en movimiento de Android.
- **Consciente del material**: se leen resolución, tasa de fotogramas, profundidad de bits, etiquetas de color y pistas de audio para proponer valores; el submuestreo, el rango Limitado / Completo y el FLAC sin pérdida son ajustables.
- **Cada plataforma encaja con su sistema**: Mica, colores de énfasis y notificaciones en Windows; ventanas nativas y el panel de compartir en macOS.
- **Cuatro idiomas de interfaz**: chino simplificado, inglés, japonés y español, siguiendo el idioma y el tema del sistema en cada plataforma.
- **Línea de comandos**: lotes, archivos de configuración, simulaciones y eventos JSON en Windows; conversión, sondeo y dos comandos especializados en macOS.

## Descarga e instalación

Dos paquetes por arquitectura: el normal espera FFmpeg en tu equipo y el `-full` lo incluye. El entorno de ejecución va incluido, así que no hay que instalar .NET ni Rust antes.

| Descarga | Plataforma | FFmpeg |
| --- | --- | --- |
| `LumaRecode-<versión>-winx64.zip` | Windows 11 x64 | Tuyo |
| `LumaRecode-<versión>-winx64-full.zip` | Windows 11 x64 | Incluido |
| `LumaRecode-<versión>-winarm64.zip` | Windows 11 ARM64 | Tuyo |
| `LumaRecode-<versión>-winarm64-full.zip` | Windows 11 ARM64 | Incluido |
| `LumaRecode-<versión>-arm64.zip` | macOS 27 o posterior, Apple silicon | Tuyo |
| `LumaRecode-<versión>-arm64-full.zip` | macOS 27 o posterior, Apple silicon | Incluido, con el MoltenVK que libplacebo necesita |

Con un FFmpeg propio, la aplicación busca `ffmpeg` y `ffprobe` en `PATH` la primera vez y también acepta una ruta en los ajustes; necesita `zscale` y `lut3d`, y `libplacebo` con Vulkan para pasar de HDR o Log a SDR.

## Inicio rápido

1. Descarga de la tabla el paquete del equipo y descomprímelo; no hay nada que instalar.
2. Confirma FFmpeg la primera vez: el paquete `-full` no necesita nada y el normal lo avisa en los ajustes si no lo encuentra.
3. Arrastra un vídeo o elige un archivo; se leen los parámetros y se propone una salida.
4. Abre el panel de vista previa cuando haga falta recortar o elegir un fotograma (siguiente sección).
5. Confirma el destino y el preajuste, y pulsa empezar.

El paquete de macOS se descomprime en `LumaRecode.app`; la primera apertura pide «Abrir de todos modos» en Ajustes del Sistema → Privacidad y seguridad (ver [firma y licencias](#firma-y-licencias)).

## Vista previa y reproducción

«Vista previa y recorte por fotogramas» es un panel sobre la ventana: la imagen se adapta al tamaño de la ventana y la línea de tiempo queda justo debajo.

- Arrastrar la línea de tiempo muestra un fotograma al instante; la reproducción es continua y entrega el archivo original al reproductor del sistema, y arrastrar busca mientras reproduce.
- Fotograma anterior y siguiente avanzan de uno en uno en pausa; la caja de fotograma acepta un número o un tiempo como `00:01:23.12`.
- Fijar como inicio y fijar como fin escriben el fotograma actual en el rango, cada extremo admite además un tiempo escrito y el rango de la foto en movimiento usa el mismo panel.
- La reproducción muestra el aspecto propio del material; la pausa vuelve a la imagen convertida.

Por qué arrastrar no es decodificar, cuándo aparece un proxy y cuánto cuesta cada ruta están en [vista previa (chino e inglés)](../preview.md#english).

## Codificación y color

| Uso | Codificadores | Contenedor por omisión | Audio por omisión |
| --- | --- | --- | --- |
| Compartir rápido | Hardware: QSV en Windows, VideoToolbox en macOS; HEVC / AV1 / H.264 | MP4 | AAC para HEVC y H.264, Opus para AV1 |
| Archivo por software | x265 / SVT-AV1 / x264 | MKV | La pista original, copiada |

El contenedor, el submuestreo, la profundidad, el rango de color y el audio se eligen por separado. Compartir rápido usa SDR de 8 bits y HDR de 10 bits por omisión; archivar conserva la profundidad del material dentro de lo que permite el codificador (8 / 10 / 12 bits en HEVC, 8 / 10 en AVC y AV1).

Archivar conserva el submuestreo y el rango Limitado / Completo del material; una entrada RGB pasa a 4:4:4 YCbCr, mientras AV1 y compartir rápido usan 4:2:0. El submuestreo y la profundidad pueden bajarse dentro del techo del material. FLAC cubre PCM entero y pistas sin pérdida y viaja en MKV.

SDR sigue en SDR, HLG y PQ conservan HDR, y una curva Log reconocida pasa a HLG; la entrada puede declararse a mano en interpretación de entrada y curva de cámara. Los parámetros completos están en [recommended-presets.json](../../Assets/recommended-presets.json), las mediciones en la [prueba de preajustes (chino e inglés)](../benchmarks/encoding-benchmark.md#english) y el proceso en [conversión de color (chino e inglés)](../color-conversion.md#english).

## Línea de comandos

En Windows el ejecutable es la línea de comandos; en una terminal, fija primero la codificación de salida:

```powershell
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
./LumaRecode.exe probe clip.mp4 --json | ConvertFrom-Json
./LumaRecode.exe convert clip.mp4 --preset archive-hevc
./LumaRecode.exe convert dlog.mp4 --input-kind log --profile pocket3 --range hdr
```

En macOS hay cuatro comandos y la conversión se comporta como la interfaz:

```bash
LumaRecode.app/Contents/MacOS/LumaRecode convert clip.mp4 -o out.mkv \
  --purpose archive --codec hevc --input-kind sdr
LumaRecode.app/Contents/MacOS/LumaRecode doctor
```

Todos los comandos, el uso por lotes, los códigos de salida y la forma del JSON están en la [referencia de la línea de comandos](../cli/es.md).

## Compilar desde el código

Requiere .NET SDK 11.0.100 (fijado en `global.json`) y Rust 1.90 o posterior; macOS necesita además Xcode 27 y Swift 6.

```powershell
git clone https://github.com/MIKU552/LumaRecode-WBNEXT.git
cd LumaRecode-WBNEXT
./tools/Build-Native.ps1 -Configuration Release -Target X64   # el núcleo en Rust
./build.ps1 -Target X64                                       # el archivo único de Windows
```

```bash
# macOS: núcleo, paquete Swift, .app y archivo en una sola pasada
./app-macos/scripts/build-macos.sh --skip-dmg --test
```

`build.ps1` usa JIT por omisión, `-Compilation Aot` compila por adelantado y `-Target` acepta `Native`, `X64`, `Arm64` y `Apx`. `./tools/Check-Source.ps1` ejecuta las comprobaciones de código; los proyectos de `qa/` cubren paridad, rendimiento y memoria.

## Estructura del proyecto

```text
native/     Núcleo en Rust: reglas, parámetros, color y la ABI de C
Core/       Lado .NET: sondeo, construcción del plan, invocación de FFmpeg
Interop/    Enlaces administrados al núcleo compartido
App/        Interfaz de Windows (WinUI 3)
Bundle/     Empaquetado en archivo único para Windows
Packaging/  Puntos de entrada de compilación y publicación, fijación de FFmpeg
app-macos/  Aplicación de macOS (SwiftUI), línea de comandos y empaquetado
Assets/     LUT, preajustes de codificación y registro de origen
tools/      Compilación, recogida de licencias y generación de la tabla de textos
qa/         Comprobaciones de paridad, rendimiento y memoria
docs/       Guías, notas de desarrollo y registro de la reescritura
licenses/   Licencias de terceros, avisos y listas de origen
```

## Firma y licencias

Los paquetes de Windows van **sin firmar**. Es una decisión del proyecto y no se solicitará un certificado de firma de código; la página de publicación ofrece `SHA256SUMS.txt` para comprobar la descarga y el aviso de SmartScreen en el primer arranque es esperado, no algo que haya que desactivar.

Los paquetes de macOS llevan una firma ad-hoc gratuita, sin Apple Developer ID ni notarización; la primera apertura pide «Abrir de todos modos» en Ajustes del Sistema → Privacidad y seguridad, y Gatekeeper sigue activo.

El FFmpeg incluido en un paquete `-full` es un **programa aparte** distribuido bajo GPL-3.0: su licencia y su lista de fuentes viajan en `Licenses/` y `SOURCES.txt`, mientras la aplicación sigue siendo MIT. Se comunican por subproceso y no se enlazan, así que cada uno conserva su licencia.

No hay telemetría: nada se sube automáticamente y la aplicación solo usa la red cuando abres un enlace o el panel de compartir del sistema. Nunca descarga FFmpeg por su cuenta.

## Desarrollo y licencia

La reescritura WBNEXT contó con la asistencia de WorkBuddy (DeepSeek-V4.1-Flash-1017, razonamiento alto, contexto de 1M); la versión 4.4.3 original la escribió Codex en Windows con GPT-6.1 Sol. **[MIKU552](https://github.com/MIKU552)** define los requisitos, aporta equipos y material y verifica en hardware real.

El código propio, la documentación, los gráficos y las LUT de Log de cámara que genera el proyecto usan la **[licencia MIT (en inglés)](../../LICENSE)**. Las LUT, tipografías y entornos de ejecución de terceros figuran con su licencia en [NOTICE (en inglés)](../../NOTICE) y en [componentes de terceros (chino e inglés)](../../Assets/THIRD_PARTY.md#english).

## Documentación

- [Vista previa y reproducción (chino e inglés)](../preview.md#english)
- [Línea de comandos](../cli/es.md)
- [Conversión de color (chino e inglés)](../color-conversion.md#english)
- [Desarrollo y distribución (chino e inglés)](../dependencies.md#english)
- [Rendimiento (chino e inglés)](../performance.md#english)
- [Prueba de preajustes (chino e inglés)](../benchmarks/encoding-benchmark.md#english)
- [Registro de la reescritura (chino e inglés)](../refactor/README.md#english)
- [Cambios (chino e inglés)](../../CHANGELOG.md#english)
