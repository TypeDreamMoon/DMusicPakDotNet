using System;
using System.Runtime.InteropServices;
using System.Text;

namespace DMusicPakDotNet
{
    /// <summary>
    /// Error codes for DMusicPak operations
    /// </summary>
    public enum DMusicPakError
    {
        OK = 0,
        InvalidParam = -1,
        FileNotFound = -2,
        InvalidFormat = -3,
        MemoryAlloc = -4,
        IO = -5,
        NotSupported = -6,
        Corrupted = -7,
        Network = -8              /* Network error (when network support enabled) */
    }

    /// <summary>
    /// Lyrics format types
    /// </summary>
    public enum LyricFormat
    {
        None = 0,
        LrcESLyric = 1,
        LrcWordByWord = 2,
        LrcLineByLine = 3,
        SRT = 4,
        ASS = 5
    }

    /// <summary>
    /// Cover image format types
    /// </summary>
    public enum CoverFormat
    {
        None = 0,
        JPEG = 1,
        PNG = 2,
        WebP = 3,
        BMP = 4
    }

    /// <summary>
    /// Audio file format types
    /// </summary>
    public enum AudioFormat
    {
        None = 0,
        MP3 = 1,        /* MPEG Audio Layer III */
        FLAC = 2,       /* Free Lossless Audio Codec */
        WAV = 3,        /* Waveform Audio File Format */
        OGG = 4,        /* Ogg Vorbis */
        AAC = 5,        /* Advanced Audio Coding */
        M4A = 6,        /* MPEG-4 Audio */
        OPUS = 7,       /* Opus audio codec */
        WMA = 8,        /* Windows Media Audio */
        APE = 9,        /* Monkey's Audio */
        DSD = 10        /* Direct Stream Digital */
    }

    /// <summary>
    /// Music metadata
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct DMusicPakMetadataNative
    {
        public IntPtr title;
        public IntPtr artist;
        public IntPtr album;
        public IntPtr genre;
        public IntPtr year;
        public IntPtr comment;
        public uint duration_ms;
        public uint bitrate;
        public uint sample_rate;
        public ushort channels;
    }

    /// <summary>
    /// Lyrics data
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct DMusicPakLyricsNative
    {
        public LyricFormat format;
        public IntPtr data;
        public UIntPtr size;
    }

    /// <summary>
    /// Audio data
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct DMusicPakAudioNative
    {
        public AudioFormat format;     /* Audio file format */
        public IntPtr source_filename; /* Original filename */
        public IntPtr data;
        public UIntPtr size;
    }

    /// <summary>
    /// Cover image
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct DMusicPakCoverNative
    {
        public CoverFormat format;
        public IntPtr data;
        public UIntPtr size;
        public uint width;
        public uint height;
    }

    /// <summary>
    /// Fast probe info
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct DMusicPakProbeInfoNative
    {
        public uint version;
        public uint num_chunks;
        public int has_metadata;
        public int has_lyrics;
        public int has_audio;
        public int has_cover;
        public AudioFormat audio_format;
        public UIntPtr audio_offset;
        public UIntPtr audio_size;
    }

    /// <summary>
    /// Streaming callback delegate
    /// </summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate UIntPtr StreamCallback(IntPtr buffer, UIntPtr size, UIntPtr nmemb, IntPtr userdata);

    /// <summary>
    /// Native P/Invoke declarations for DMusicPak library
    /// </summary>
    internal static class DMusicPakNative
    {
        private const string DllName = "dmusicpak";

        // NOTE: The new API uses C++ namespace (dmusicpak::), so function names may be mangled.
        // If you get "unable to find entry point" error, check actual exports using:
        //   dumpbin /exports dmusicpak.dll
        //   or
        //   objdump -T dmusicpak.dll (on Linux)
        // Then update EntryPoint with the actual exported name.
        // 
        // If the DLL uses extern "C" linkage, function names may still be "dmusicpak_*" format.
        // In that case, remove the EntryPoint parameter and use the function name directly.

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_version")]
        public static extern IntPtr version();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_error_string")]
        public static extern IntPtr error_string(DMusicPakError error);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_audio_format_ffmpeg_demuxer")]
        public static extern IntPtr audio_format_ffmpeg_demuxer(AudioFormat format);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_create")]
        public static extern IntPtr create();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dmusicpak_load")]
        public static extern IntPtr load([MarshalAs(UnmanagedType.LPStr)] string filename);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_load_memory")]
        public static extern IntPtr load_memory(IntPtr data, UIntPtr size);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dmusicpak_probe")]
        public static extern DMusicPakError probe([MarshalAs(UnmanagedType.LPStr)] string filename, out DMusicPakProbeInfoNative info);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_probe_memory")]
        public static extern DMusicPakError probe_memory(IntPtr data, UIntPtr size, out DMusicPakProbeInfoNative info);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dmusicpak_load_header_only")]
        public static extern IntPtr load_header_only([MarshalAs(UnmanagedType.LPStr)] string filename);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_load_memory_header_only")]
        public static extern IntPtr load_memory_header_only(IntPtr data, UIntPtr size);

#if DMUSICPAK_ENABLE_NETWORK
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dmusicpak_load_url")]
        public static extern IntPtr load_url([MarshalAs(UnmanagedType.LPStr)] string url, uint timeout_ms);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dmusicpak_load_url_stream")]
        public static extern IntPtr load_url_stream([MarshalAs(UnmanagedType.LPStr)] string url, uint timeout_ms, UIntPtr chunk_size);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dmusicpak_get_audio_chunk_url")]
        public static extern long get_audio_chunk_url(
            [MarshalAs(UnmanagedType.LPStr)] string url,
            UIntPtr offset,
            UIntPtr size,
            IntPtr buffer,
            uint timeout_ms);
#endif

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "dmusicpak_save")]
        public static extern DMusicPakError save(IntPtr package, [MarshalAs(UnmanagedType.LPStr)] string filename);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_save_memory")]
        public static extern DMusicPakError save_memory(IntPtr package, out IntPtr buffer, out UIntPtr size);

        // NOTE: If the new API doesn't export this function, you may need to use standard C free() or
        // check the actual DLL exports to find the correct function name
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_free_memory")]
        public static extern void free_memory(IntPtr buffer);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_free")]
        public static extern void free(IntPtr package);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_set_metadata")]
        public static extern DMusicPakError set_metadata(IntPtr package, ref DMusicPakMetadataNative metadata);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_get_metadata")]
        public static extern DMusicPakError get_metadata(IntPtr package, out DMusicPakMetadataNative metadata);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_set_lyrics")]
        public static extern DMusicPakError set_lyrics(IntPtr package, ref DMusicPakLyricsNative lyrics);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_get_lyrics")]
        public static extern DMusicPakError get_lyrics(IntPtr package, out DMusicPakLyricsNative lyrics);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_set_audio")]
        public static extern DMusicPakError set_audio(IntPtr package, ref DMusicPakAudioNative audio);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_get_audio")]
        public static extern DMusicPakError get_audio(IntPtr package, out DMusicPakAudioNative audio);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_set_cover")]
        public static extern DMusicPakError set_cover(IntPtr package, ref DMusicPakCoverNative cover);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_get_cover")]
        public static extern DMusicPakError get_cover(IntPtr package, out DMusicPakCoverNative cover);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_stream_audio")]
        public static extern DMusicPakError stream_audio(IntPtr package, StreamCallback callback, IntPtr userdata);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_get_audio_chunk")]
        public static extern long get_audio_chunk(IntPtr package, UIntPtr offset, UIntPtr size, IntPtr buffer);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_get_audio_location")]
        public static extern DMusicPakError get_audio_location(
            IntPtr package,
            out UIntPtr offset,
            out UIntPtr size,
            out AudioFormat format);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_free_metadata")]
        public static extern void free_metadata(ref DMusicPakMetadataNative metadata);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_free_lyrics")]
        public static extern void free_lyrics(ref DMusicPakLyricsNative lyrics);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_free_audio")]
        public static extern void free_audio(ref DMusicPakAudioNative audio);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "dmusicpak_free_cover")]
        public static extern void free_cover(ref DMusicPakCoverNative cover);
    }

    /// <summary>
    /// Managed metadata class
    /// </summary>
    public class Metadata
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string Genre { get; set; }
        public string Year { get; set; }
        public string Comment { get; set; }
        public uint DurationMs { get; set; }
        public uint Bitrate { get; set; }
        public uint SampleRate { get; set; }
        public ushort Channels { get; set; }

        public TimeSpan Duration => TimeSpan.FromMilliseconds(DurationMs);
    }

    /// <summary>
    /// Managed lyrics class
    /// </summary>
    public class Lyrics
    {
        public LyricFormat Format { get; set; }
        public byte[] Data { get; set; }

        public string Text => Data != null ? Encoding.UTF8.GetString(Data) : string.Empty;
    }

    /// <summary>
    /// Managed audio class
    /// </summary>
    public class Audio
    {
        public AudioFormat Format { get; set; }
        public string SourceFilename { get; set; }
        public byte[] Data { get; set; }
    }

    /// <summary>
    /// Managed cover class
    /// </summary>
    public class Cover
    {
        public CoverFormat Format { get; set; }
        public byte[] Data { get; set; }
        public uint Width { get; set; }
        public uint Height { get; set; }
    }

    /// <summary>
    /// Fast probe information
    /// </summary>
    public class ProbeInfo
    {
        public uint Version { get; set; }
        public uint NumChunks { get; set; }
        public bool HasMetadata { get; set; }
        public bool HasLyrics { get; set; }
        public bool HasAudio { get; set; }
        public bool HasCover { get; set; }
        public AudioFormat AudioFormat { get; set; }
        public ulong AudioOffset { get; set; }
        public ulong AudioSize { get; set; }
    }

    /// <summary>
    /// Audio payload location information
    /// </summary>
    public class AudioLocation
    {
        public ulong Offset { get; set; }
        public ulong Size { get; set; }
        public AudioFormat Format { get; set; }
    }

    /// <summary>
    /// Exception thrown by DMusicPak operations
    /// </summary>
    public class DMusicPakException : Exception
    {
        public DMusicPakError ErrorCode { get; }

        public DMusicPakException(DMusicPakError error)
            : base(GetErrorMessage(error))
        {
            ErrorCode = error;
        }

        public DMusicPakException(DMusicPakError error, string message)
            : base($"{message}: {GetErrorMessage(error)}")
        {
            ErrorCode = error;
        }

        private static string GetErrorMessage(DMusicPakError error)
        {
            IntPtr ptr = DMusicPakNative.error_string(error);
            return Marshal.PtrToStringAnsi(ptr) ?? "Unknown error";
        }
    }

    /// <summary>
    /// Main DMusicPak package class
    /// </summary>
    public class Package : IDisposable
    {
        private IntPtr _handle;
        private bool _disposed;

        /// <summary>
        /// Get the library version
        /// </summary>
        public static string Version
        {
            get
            {
                IntPtr ptr = DMusicPakNative.version();
                return Marshal.PtrToStringAnsi(ptr) ?? "Unknown";
            }
        }

        /// <summary>
        /// Map audio format to FFmpeg demuxer name
        /// </summary>
        public static string GetAudioFormatFfmpegDemuxer(AudioFormat format)
        {
            IntPtr ptr = DMusicPakNative.audio_format_ffmpeg_demuxer(format);
            return Marshal.PtrToStringAnsi(ptr) ?? string.Empty;
        }

        /// <summary>
        /// Create a new empty package
        /// </summary>
        public Package()
        {
            _handle = DMusicPakNative.create();
            if (_handle == IntPtr.Zero)
                throw new DMusicPakException(DMusicPakError.MemoryAlloc, "Failed to create package");
        }

        /// <summary>
        /// Load package from file
        /// </summary>
        public Package(string filename)
        {
            if (string.IsNullOrEmpty(filename))
                throw new ArgumentNullException(nameof(filename));

            _handle = DMusicPakNative.load(filename);
            if (_handle == IntPtr.Zero)
                throw new DMusicPakException(DMusicPakError.FileNotFound, $"Failed to load package from {filename}");
        }

        /// <summary>
        /// Load package from memory
        /// </summary>
        public Package(byte[] data)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentNullException(nameof(data));

            IntPtr dataPtr = Marshal.AllocHGlobal(data.Length);
            try
            {
                Marshal.Copy(data, 0, dataPtr, data.Length);
                _handle = DMusicPakNative.load_memory(dataPtr, new UIntPtr((ulong)data.Length));
                if (_handle == IntPtr.Zero)
                    throw new DMusicPakException(DMusicPakError.InvalidFormat, "Failed to load package from memory");
            }
            finally
            {
                Marshal.FreeHGlobal(dataPtr);
            }
        }

        /// <summary>
        /// Load package header/metadata only from file
        /// </summary>
        public static Package LoadHeaderOnly(string filename)
        {
            if (string.IsNullOrEmpty(filename))
                throw new ArgumentNullException(nameof(filename));

            IntPtr handle = DMusicPakNative.load_header_only(filename);
            if (handle == IntPtr.Zero)
                throw new DMusicPakException(DMusicPakError.FileNotFound, $"Failed to load package header from {filename}");

            return new Package(handle);
        }

        /// <summary>
        /// Load package header/metadata only from memory
        /// </summary>
        public static Package LoadHeaderOnly(byte[] data)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentNullException(nameof(data));

            IntPtr dataPtr = Marshal.AllocHGlobal(data.Length);
            try
            {
                Marshal.Copy(data, 0, dataPtr, data.Length);
                IntPtr handle = DMusicPakNative.load_memory_header_only(dataPtr, new UIntPtr((ulong)data.Length));
                if (handle == IntPtr.Zero)
                    throw new DMusicPakException(DMusicPakError.InvalidFormat, "Failed to load package header from memory");

                return new Package(handle);
            }
            finally
            {
                Marshal.FreeHGlobal(dataPtr);
            }
        }

        /// <summary>
        /// Probe package from file without loading large payload data
        /// </summary>
        public static ProbeInfo Probe(string filename)
        {
            if (string.IsNullOrEmpty(filename))
                throw new ArgumentNullException(nameof(filename));

            var result = DMusicPakNative.probe(filename, out DMusicPakProbeInfoNative native);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, $"Failed to probe package from {filename}");

            return ToProbeInfo(native);
        }

        /// <summary>
        /// Probe package from memory without loading large payload data
        /// </summary>
        public static ProbeInfo Probe(byte[] data)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentNullException(nameof(data));

            IntPtr dataPtr = Marshal.AllocHGlobal(data.Length);
            try
            {
                Marshal.Copy(data, 0, dataPtr, data.Length);
                var result = DMusicPakNative.probe_memory(dataPtr, new UIntPtr((ulong)data.Length), out DMusicPakProbeInfoNative native);
                if (result != DMusicPakError.OK)
                    throw new DMusicPakException(result, "Failed to probe package from memory");

                return ToProbeInfo(native);
            }
            finally
            {
                Marshal.FreeHGlobal(dataPtr);
            }
        }

#if DMUSICPAK_ENABLE_NETWORK
        /// <summary>
        /// Load package from URL (HTTP/HTTPS)
        /// Downloads entire file into memory before parsing
        /// </summary>
        /// <param name="url">URL to load from (must be http:// or https://)</param>
        /// <param name="timeoutMs">Timeout in milliseconds (0 for default: 30000ms)</param>
        public Package(string url, uint timeoutMs)
        {
            if (string.IsNullOrEmpty(url))
                throw new ArgumentNullException(nameof(url));

            _handle = DMusicPakNative.load_url(url, timeoutMs);
            if (_handle == IntPtr.Zero)
                throw new DMusicPakException(DMusicPakError.Network, $"Failed to load package from URL: {url}");
        }

        /// <summary>
        /// Load package from URL with streaming support
        /// Streams data and parses incrementally (more efficient for large files)
        /// </summary>
        /// <param name="url">URL to load from (must be http:// or https://)</param>
        /// <param name="timeoutMs">Timeout in milliseconds (0 for default: 30000ms)</param>
        /// <param name="chunkSize">Streaming chunk size in bytes (0 for default: 64KB)</param>
        public Package(string url, uint timeoutMs, uint chunkSize)
        {
            if (string.IsNullOrEmpty(url))
                throw new ArgumentNullException(nameof(url));

            _handle = DMusicPakNative.load_url_stream(url, timeoutMs, new UIntPtr(chunkSize));
            if (_handle == IntPtr.Zero)
                throw new DMusicPakException(DMusicPakError.Network, $"Failed to load package from URL with streaming: {url}");
        }

        /// <summary>
        /// Get audio chunk from URL using HTTP Range request
        /// Useful for streaming audio without downloading entire file
        /// </summary>
        /// <param name="url">URL to load from</param>
        /// <param name="offset">Byte offset to start reading from</param>
        /// <param name="size">Number of bytes to read</param>
        /// <param name="timeoutMs">Timeout in milliseconds (0 for default: 30000ms)</param>
        /// <returns>Byte array containing the audio chunk</returns>
        public static byte[] GetAudioChunkFromUrl(string url, uint offset, uint size, uint timeoutMs = 0)
        {
            if (string.IsNullOrEmpty(url))
                throw new ArgumentNullException(nameof(url));
            if (size == 0)
                throw new ArgumentException("Size must be greater than 0", nameof(size));

            IntPtr bufferPtr = Marshal.AllocHGlobal((int)size);
            try
            {
                long bytesRead = DMusicPakNative.get_audio_chunk_url(
                    url,
                    new UIntPtr(offset),
                    new UIntPtr(size),
                    bufferPtr,
                    timeoutMs);

                if (bytesRead < 0)
                    throw new DMusicPakException(DMusicPakError.Network, $"Failed to get audio chunk from URL: {url}");

                if (bytesRead == 0)
                    return Array.Empty<byte>();

                int managedBytesRead = checked((int)bytesRead);
                byte[] buffer = new byte[managedBytesRead];
                Marshal.Copy(bufferPtr, buffer, 0, managedBytesRead);
                return buffer;
            }
            finally
            {
                Marshal.FreeHGlobal(bufferPtr);
            }
        }
#endif

        private Package(IntPtr handle)
        {
            _handle = handle;
        }

        /// <summary>
        /// Save package to file
        /// </summary>
        public void Save(string filename)
        {
            CheckDisposed();
            if (string.IsNullOrEmpty(filename))
                throw new ArgumentNullException(nameof(filename));

            var result = DMusicPakNative.save(_handle, filename);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, $"Failed to save package to {filename}");
        }

        /// <summary>
        /// Save package to memory
        /// </summary>
        public byte[] SaveToMemory()
        {
            CheckDisposed();

            var result = DMusicPakNative.save_memory(_handle, out IntPtr buffer, out UIntPtr size);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, "Failed to save package to memory");

            try
            {
                int length = GetNativeSizeAsManagedLength(size, nameof(size));
                byte[] data = new byte[length];
                Marshal.Copy(buffer, data, 0, length);
                return data;
            }
            finally
            {
                // Free the buffer allocated by the native library (uses malloc/free)
                if (buffer != IntPtr.Zero)
                {
                    DMusicPakNative.free_memory(buffer);
                }
            }
        }

        /// <summary>
        /// Set metadata
        /// </summary>
        public void SetMetadata(Metadata metadata)
        {
            CheckDisposed();
            if (metadata == null)
                throw new ArgumentNullException(nameof(metadata));

            DMusicPakMetadataNative native = new DMusicPakMetadataNative();
            IntPtr titlePtr = IntPtr.Zero;
            IntPtr artistPtr = IntPtr.Zero;
            IntPtr albumPtr = IntPtr.Zero;
            IntPtr genrePtr = IntPtr.Zero;
            IntPtr yearPtr = IntPtr.Zero;
            IntPtr commentPtr = IntPtr.Zero;

            try
            {
                if (!string.IsNullOrEmpty(metadata.Title))
                    titlePtr = native.title = Marshal.StringToHGlobalAnsi(metadata.Title);
                if (!string.IsNullOrEmpty(metadata.Artist))
                    artistPtr = native.artist = Marshal.StringToHGlobalAnsi(metadata.Artist);
                if (!string.IsNullOrEmpty(metadata.Album))
                    albumPtr = native.album = Marshal.StringToHGlobalAnsi(metadata.Album);
                if (!string.IsNullOrEmpty(metadata.Genre))
                    genrePtr = native.genre = Marshal.StringToHGlobalAnsi(metadata.Genre);
                if (!string.IsNullOrEmpty(metadata.Year))
                    yearPtr = native.year = Marshal.StringToHGlobalAnsi(metadata.Year);
                if (!string.IsNullOrEmpty(metadata.Comment))
                    commentPtr = native.comment = Marshal.StringToHGlobalAnsi(metadata.Comment);

                native.duration_ms = metadata.DurationMs;
                native.bitrate = metadata.Bitrate;
                native.sample_rate = metadata.SampleRate;
                native.channels = metadata.Channels;

                var result = DMusicPakNative.set_metadata(_handle, ref native);
                if (result != DMusicPakError.OK)
                    throw new DMusicPakException(result, "Failed to set metadata");
            }
            finally
            {
                if (titlePtr != IntPtr.Zero) Marshal.FreeHGlobal(titlePtr);
                if (artistPtr != IntPtr.Zero) Marshal.FreeHGlobal(artistPtr);
                if (albumPtr != IntPtr.Zero) Marshal.FreeHGlobal(albumPtr);
                if (genrePtr != IntPtr.Zero) Marshal.FreeHGlobal(genrePtr);
                if (yearPtr != IntPtr.Zero) Marshal.FreeHGlobal(yearPtr);
                if (commentPtr != IntPtr.Zero) Marshal.FreeHGlobal(commentPtr);
            }
        }

        /// <summary>
        /// Get metadata
        /// </summary>
        public Metadata GetMetadata()
        {
            CheckDisposed();

            var result = DMusicPakNative.get_metadata(_handle, out DMusicPakMetadataNative native);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, "Failed to get metadata");

            try
            {
                return new Metadata
                {
                    Title = Marshal.PtrToStringAnsi(native.title) ?? string.Empty,
                    Artist = Marshal.PtrToStringAnsi(native.artist) ?? string.Empty,
                    Album = Marshal.PtrToStringAnsi(native.album) ?? string.Empty,
                    Genre = Marshal.PtrToStringAnsi(native.genre) ?? string.Empty,
                    Year = Marshal.PtrToStringAnsi(native.year) ?? string.Empty,
                    Comment = Marshal.PtrToStringAnsi(native.comment) ?? string.Empty,
                    DurationMs = native.duration_ms,
                    Bitrate = native.bitrate,
                    SampleRate = native.sample_rate,
                    Channels = native.channels
                };
            }
            finally
            {
                DMusicPakNative.free_metadata(ref native);
            }
        }

        /// <summary>
        /// Set lyrics
        /// </summary>
        public void SetLyrics(Lyrics lyrics)
        {
            CheckDisposed();
            if (lyrics == null)
                throw new ArgumentNullException(nameof(lyrics));

            DMusicPakLyricsNative native = new DMusicPakLyricsNative();
            IntPtr dataPtr = IntPtr.Zero;

            try
            {
                native.format = lyrics.Format;
                if (lyrics.Data != null && lyrics.Data.Length > 0)
                {
                    dataPtr = Marshal.AllocHGlobal(lyrics.Data.Length);
                    Marshal.Copy(lyrics.Data, 0, dataPtr, lyrics.Data.Length);
                    native.data = dataPtr;
                    native.size = new UIntPtr((ulong)lyrics.Data.Length);
                }

                var result = DMusicPakNative.set_lyrics(_handle, ref native);
                if (result != DMusicPakError.OK)
                    throw new DMusicPakException(result, "Failed to set lyrics");
            }
            finally
            {
                if (dataPtr != IntPtr.Zero)
                    Marshal.FreeHGlobal(dataPtr);
            }
        }

        /// <summary>
        /// Get lyrics
        /// </summary>
        public Lyrics GetLyrics()
        {
            CheckDisposed();

            var result = DMusicPakNative.get_lyrics(_handle, out DMusicPakLyricsNative native);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, "Failed to get lyrics");

            try
            {
                Lyrics lyrics = new Lyrics { Format = native.format };

                int size = GetNativeSizeAsManagedLength(native.size, nameof(native.size));
                if (size > 0 && native.data != IntPtr.Zero)
                {
                    lyrics.Data = new byte[size];
                    Marshal.Copy(native.data, lyrics.Data, 0, size);
                }

                return lyrics;
            }
            finally
            {
                DMusicPakNative.free_lyrics(ref native);
            }
        }

        /// <summary>
        /// Set audio
        /// </summary>
        public void SetAudio(Audio audio)
        {
            CheckDisposed();
            if (audio == null)
                throw new ArgumentNullException(nameof(audio));

            DMusicPakAudioNative native = new DMusicPakAudioNative();
            IntPtr filenamePtr = IntPtr.Zero;
            IntPtr dataPtr = IntPtr.Zero;

            try
            {
                native.format = audio.Format;
                if (!string.IsNullOrEmpty(audio.SourceFilename))
                    filenamePtr = native.source_filename = Marshal.StringToHGlobalAnsi(audio.SourceFilename);

                if (audio.Data != null && audio.Data.Length > 0)
                {
                    dataPtr = Marshal.AllocHGlobal(audio.Data.Length);
                    Marshal.Copy(audio.Data, 0, dataPtr, audio.Data.Length);
                    native.data = dataPtr;
                    native.size = new UIntPtr((ulong)audio.Data.Length);
                }

                var result = DMusicPakNative.set_audio(_handle, ref native);
                if (result != DMusicPakError.OK)
                    throw new DMusicPakException(result, "Failed to set audio");
            }
            finally
            {
                if (filenamePtr != IntPtr.Zero) Marshal.FreeHGlobal(filenamePtr);
                if (dataPtr != IntPtr.Zero) Marshal.FreeHGlobal(dataPtr);
            }
        }

        /// <summary>
        /// Get audio
        /// </summary>
        public Audio GetAudio()
        {
            CheckDisposed();

            var result = DMusicPakNative.get_audio(_handle, out DMusicPakAudioNative native);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, "Failed to get audio");

            try
            {
                Audio audio = new Audio
                {
                    Format = native.format,
                    SourceFilename = Marshal.PtrToStringAnsi(native.source_filename) ?? string.Empty
                };

                int size = GetNativeSizeAsManagedLength(native.size, nameof(native.size));
                if (size > 0 && native.data != IntPtr.Zero)
                {
                    audio.Data = new byte[size];
                    Marshal.Copy(native.data, audio.Data, 0, size);
                }

                return audio;
            }
            finally
            {
                DMusicPakNative.free_audio(ref native);
            }
        }

        /// <summary>
        /// Set cover image
        /// </summary>
        public void SetCover(Cover cover)
        {
            CheckDisposed();
            if (cover == null)
                throw new ArgumentNullException(nameof(cover));

            DMusicPakCoverNative native = new DMusicPakCoverNative();
            IntPtr dataPtr = IntPtr.Zero;

            try
            {
                native.format = cover.Format;
                native.width = cover.Width;
                native.height = cover.Height;

                if (cover.Data != null && cover.Data.Length > 0)
                {
                    dataPtr = Marshal.AllocHGlobal(cover.Data.Length);
                    Marshal.Copy(cover.Data, 0, dataPtr, cover.Data.Length);
                    native.data = dataPtr;
                    native.size = new UIntPtr((ulong)cover.Data.Length);
                }

                var result = DMusicPakNative.set_cover(_handle, ref native);
                if (result != DMusicPakError.OK)
                    throw new DMusicPakException(result, "Failed to set cover");
            }
            finally
            {
                if (dataPtr != IntPtr.Zero)
                    Marshal.FreeHGlobal(dataPtr);
            }
        }

        /// <summary>
        /// Get cover image
        /// </summary>
        public Cover GetCover()
        {
            CheckDisposed();

            var result = DMusicPakNative.get_cover(_handle, out DMusicPakCoverNative native);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, "Failed to get cover");

            try
            {
                Cover cover = new Cover
                {
                    Format = native.format,
                    Width = native.width,
                    Height = native.height
                };

                int size = GetNativeSizeAsManagedLength(native.size, nameof(native.size));
                if (size > 0 && native.data != IntPtr.Zero)
                {
                    cover.Data = new byte[size];
                    Marshal.Copy(native.data, cover.Data, 0, size);
                }

                return cover;
            }
            finally
            {
                DMusicPakNative.free_cover(ref native);
            }
        }

        /// <summary>
        /// Get audio chunk for streaming
        /// </summary>
        public int GetAudioChunk(uint offset, byte[] buffer)
        {
            return GetAudioChunk((ulong)offset, buffer);
        }

        /// <summary>
        /// Get audio chunk for streaming
        /// </summary>
        public int GetAudioChunk(ulong offset, byte[] buffer)
        {
            CheckDisposed();
            if (buffer == null || buffer.Length == 0)
                throw new ArgumentNullException(nameof(buffer));

            IntPtr bufferPtr = Marshal.AllocHGlobal(buffer.Length);
            try
            {
                long bytesRead = DMusicPakNative.get_audio_chunk(
                    _handle,
                    new UIntPtr(offset),
                    new UIntPtr((ulong)buffer.Length),
                    bufferPtr);

                if (bytesRead < 0)
                    throw new DMusicPakException(DMusicPakError.IO, "Failed to get audio chunk");

                if (bytesRead > 0)
                    Marshal.Copy(bufferPtr, buffer, 0, (int)bytesRead);

                return (int)bytesRead;
            }
            finally
            {
                Marshal.FreeHGlobal(bufferPtr);
            }
        }

        /// <summary>
        /// Get audio payload location in original .dmusicpak byte stream
        /// </summary>
        public AudioLocation GetAudioLocation()
        {
            CheckDisposed();

            var result = DMusicPakNative.get_audio_location(_handle, out UIntPtr offset, out UIntPtr size, out AudioFormat format);
            if (result != DMusicPakError.OK)
                throw new DMusicPakException(result, "Failed to get audio location");

            return new AudioLocation
            {
                Offset = offset.ToUInt64(),
                Size = size.ToUInt64(),
                Format = format
            };
        }

        private static ProbeInfo ToProbeInfo(DMusicPakProbeInfoNative native)
        {
            return new ProbeInfo
            {
                Version = native.version,
                NumChunks = native.num_chunks,
                HasMetadata = native.has_metadata != 0,
                HasLyrics = native.has_lyrics != 0,
                HasAudio = native.has_audio != 0,
                HasCover = native.has_cover != 0,
                AudioFormat = native.audio_format,
                AudioOffset = native.audio_offset.ToUInt64(),
                AudioSize = native.audio_size.ToUInt64()
            };
        }

        private static int GetNativeSizeAsManagedLength(UIntPtr nativeSize, string paramName)
        {
            ulong size64 = nativeSize.ToUInt64();
            if (size64 > int.MaxValue)
                throw new DMusicPakException(DMusicPakError.NotSupported, $"Buffer is too large for managed array: {paramName}");

            return (int)size64;
        }

        private void CheckDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(Package));
        }

        /// <summary>
        /// Dispose the package
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (_handle != IntPtr.Zero)
                {
                    DMusicPakNative.free(_handle);
                    _handle = IntPtr.Zero;
                }

                _disposed = true;
            }
        }

        ~Package()
        {
            Dispose(false);
        }
    }
}
