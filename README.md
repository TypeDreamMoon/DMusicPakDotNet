# DMusicPakDotNet

DMusicPakDotNet 是一个用于处理音乐包文件的 .NET 库。它提供了一个托管包装器，用于与名为 `dmusicpak` 的原生库进行交互，支持管理音乐元数据、歌词、音频数据和封面图像。

## 功能特性

- 创建、加载和保存音乐包文件
- 管理音乐元数据（标题、艺术家、专辑等）
- 支持多种歌词格式
- 音频数据处理
- 封面图像支持
- 内存和文件操作
- 流式音频访问

## 安装

由于该库依赖于原生 `dmusicpak` 库，您需要：

1. 确保您的系统上安装了 `dmusicpak` 原生库
2. 在您的 .NET 项目中引用 DMusicPakDotNet

## 使用方法

### 创建新的音乐包

```csharp
using DMusicPakDotNet;

// 创建一个新的空包
var package = new Package();

// 设置元数据
var metadata = new Metadata
{
    Title = "歌曲标题",
    Artist = "艺术家",
    Album = "专辑名",
    DurationMs = 180000 // 3分钟
};

package.SetMetadata(metadata);

// 保存到文件
package.Save("example.dmusicpak");
```

### 加载现有的音乐包

```csharp
// 从文件加载包
var package = new Package("example.dmusicpak");

// 获取元数据
var metadata = package.GetMetadata();
Console.WriteLine($"标题: {metadata.Title}");
Console.WriteLine($"艺术家: {metadata.Artist}");
```

### 处理歌词

```csharp
// 设置歌词
var lyrics = new Lyrics
{
    Format = LyricFormat.LrcESLyric,
    Data = Encoding.UTF8.GetBytes("[00:01.00]第一行歌词\n[00:05.00]第二行歌词")
};

package.SetLyrics(lyrics);

// 获取歌词
var loadedLyrics = package.GetLyrics();
Console.WriteLine($"歌词格式: {loadedLyrics.Format}");
Console.WriteLine($"歌词内容: {loadedLyrics.Text}");
```

### 处理音频数据

```csharp
// 设置音频数据
byte[] audioData = File.ReadAllBytes("song.mp3");
var audio = new Audio
{
    SourceFilename = "song.mp3",
    Data = audioData
};

package.SetAudio(audio);

// 获取音频数据
var loadedAudio = package.GetAudio();
File.WriteAllBytes("output.mp3", loadedAudio.Data);
```

### 处理封面图像

```csharp
// 设置封面
byte[] coverData = File.ReadAllBytes("cover.jpg");
var cover = new Cover
{
    Format = CoverFormat.JPEG,
    Data = coverData,
    Width = 500,
    Height = 500
};

package.SetCover(cover);

// 获取封面
var loadedCover = package.GetCover();
File.WriteAllBytes("cover_out.jpg", loadedCover.Data);
```

## API 参考

### Package 类

主要的包管理类，提供创建、加载、保存和操作音乐包的方法。

| 方法 | 描述 |
|------|------|
| `Package()` | 创建一个新的空包 |
| `Package(string filename)` | 从文件加载包 |
| `Package(byte[] data)` | 从内存数据加载包 |
| `void Save(string filename)` | 将包保存到文件 |
| `byte[] SaveToMemory()` | 将包保存到内存 |
| `void SetMetadata(Metadata metadata)` | 设置元数据 |
| `Metadata GetMetadata()` | 获取元数据 |
| `void SetLyrics(Lyrics lyrics)` | 设置歌词 |
| `Lyrics GetLyrics()` | 获取歌词 |
| `void SetAudio(Audio audio)` | 设置音频数据 |
| `Audio GetAudio()` | 获取音频数据 |
| `void SetCover(Cover cover)` | 设置封面图像 |
| `Cover GetCover()` | 获取封面图像 |

### Metadata 类

表示音乐文件的元数据信息。

| 属性 | 类型 | 描述 |
|------|------|------|
| `Title` | string | 标题 |
| `Artist` | string | 艺术家 |
| `Album` | string | 专辑 |
| `Genre` | string | 流派 |
| `Year` | string | 年份 |
| `Comment` | string | 注释 |
| `DurationMs` | uint | 持续时间（毫秒） |
| `Bitrate` | uint | 比特率 |
| `SampleRate` | uint | 采样率 |
| `Channels` | ushort | 声道数 |
| `Duration` | TimeSpan | 持续时间（计算属性） |

### Lyrics 类

表示歌词数据。

| 属性 | 类型 | 描述 |
|------|------|------|
| `Format` | LyricFormat | 歌词格式 |
| `Data` | byte[] | 歌词原始数据 |
| `Text` | string | 歌词文本（UTF-8 解码） |

### Audio 类

表示音频数据。

| 属性 | 类型 | 描述 |
|------|------|------|
| `SourceFilename` | string | 源文件名 |
| `Data` | byte[] | 音频数据 |

### Cover 类

表示封面图像。

| 属性 | 类型 | 描述 |
|------|------|------|
| `Format` | CoverFormat | 图像格式 |
| `Data` | byte[] | 图像数据 |
| `Width` | uint | 图像宽度 |
| `Height` | uint | 图像高度 |

### 枚举类型

#### LyricFormat

| 值 | 描述 |
|----|------|
| `None` | 无歌词 |
| `LrcESLyric` | ESlrc 格式 |
| `LrcWordByWord` | 逐字歌词 |
| `LrcLineByLine` | 逐行歌词 |
| `SRT` | SRT 字幕格式 |
| `ASS` | ASS 字幕格式 |

#### CoverFormat

| 值 | 描述 |
|----|------|
| `None` | 无封面 |
| `JPEG` | JPEG 格式 |
| `PNG` | PNG 格式 |
| `WebP` | WebP 格式 |
| `BMP` | BMP 格式 |

#### DMusicPakError

| 值 | 描述 |
|----|------|
| `OK` | 操作成功 |
| `InvalidParam` | 参数无效 |
| `FileNotFound` | 文件未找到 |
| `InvalidFormat` | 格式无效 |
| `MemoryAlloc` | 内存分配失败 |
| `IO` | 输入/输出错误 |
| `NotSupported` | 不支持的操作 |
| `Corrupted` | 数据损坏 |

## 异常处理

库会抛出 [DMusicPakException](./DMusicPak.cs#L315-L343) 异常来表示操作中的错误，该异常包含错误代码和描述信息。

```csharp
try
{
    package.Save("");
}
catch (DMusicPakException ex)
{
    Console.WriteLine($"错误代码: {ex.ErrorCode}");
    Console.WriteLine($"错误信息: {ex.Message}");
}
```

## 依赖项

- `DMusicPakCPP` 原生库（必须在系统路径中可用）
