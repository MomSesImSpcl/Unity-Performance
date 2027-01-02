# Save slots: list of saves, picture, play time, overwrite, delete

Detail page of [save data](save-data.md). For a menu in which the player chooses between saves.

- **File name: a number or a GUID** and an ending of its own (`3.sav`), never the text the player typed: it can hold `/`, `..`, `CON` or 300 letters. Title, date and play time stand in the file.
- **The menu reads only the front of each file**: one block with title, date, play time and picture, with its own checksum, before the world. 100 slots of 1 MB: 19 / 7.6 ms instead of 72 / 30 ms for the whole files (in the file cache, IL2CPP / CoreCLR) ([numbers](../../numbers/save-data.md#slots)). Read on a worker.
- **Show a damaged slot, do not hide it**: with its number and the date of the file, and offer the backup (`.bak`). A slot that is missing from the list looks like a deleted game.
- **Overwrite with the normal swap** (`SaveFile.Write`), after a question; never delete first.
- **Delete**: ask, then rename to an ending the list does not show and delete old ones later, or delete the file, `.bak` and `.tmp`: `SaveFile.Read` would otherwise bring the backup back.
- Autosave and quick save have slots of their own, two or three in turn, so that an autosave in a hopeless place does not cost the last good one.
- Date in UTC, shown in local time; the list is sorted by it. Which of two copies of **one** slot is newer (backup, cloud) is decided by the counter in the header, because clocks are changed.

## The slot files in code

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Collections;

/// What the slot menu shows. It lies in front of the payload: the menu reads the first KB of each file, not the world behind them.
public sealed class SlotInfo
{
    public string Path, Title = "";
    public DateTime SavedAt;                                         // UTC
    public float PlayTime;                                           // seconds
    public byte[] Picture = Array.Empty<byte>();                     // JPG
    public bool Damaged;                                             // show it, offer the backup, never hide it

    const int MaxSize = 64 * 1024;

    // Right behind SaveFile.HeaderSize, before everything else.
    public void Write(SaveWriter w)
    {
        int start = w.Position;
        w.Int(0); w.Int(0);                                          // size and checksum of this block alone
        byte[] title = Encoding.UTF8.GetBytes(Title);
        w.Int(title.Length); w.Bytes(title);
        w.Int((int)(SavedAt.Ticks >> 32)); w.Int((int)SavedAt.Ticks);
        w.Float(PlayTime);
        bool fits = Picture.Length + title.Length < MaxSize - 64;     // a picture that is too large must not stop the save
        w.Int(fits ? Picture.Length : 0);
        if (fits) w.Bytes(Picture);
        int size = w.Position - start - 8;
        w.IntAt(start, size);
        w.IntAt(start + 4, Check(w.Buffer, start + 8, size));
    }

    // On a worker. Every slot of the folder, the newest first. After the load of a damaged slot only its .bak may be left.
    public static List<SlotInfo> List(string folder)
    {
        var slots = new List<SlotInfo>();
        var buffer = new byte[SaveFile.HeaderSize + 8 + MaxSize];
        Directory.CreateDirectory(folder);
        var paths = new HashSet<string>(Directory.GetFiles(folder, "*.sav"));
        foreach (string backup in Directory.GetFiles(folder, "*.sav.bak")) paths.Add(backup.Substring(0, backup.Length - 4));
        foreach (string path in paths)
        {
            var slot = new SlotInfo { Path = path };
            try { slot.Damaged = !slot.Read(buffer); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { slot.Damaged = true; }
            slots.Add(slot);
        }
        slots.Sort((a, b) => b.SavedAt.CompareTo(a.SavedAt));
        return slots;
    }

    bool Read(byte[] buffer)
    {
        int got = 0;
        using (var s = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1))
            for (int n; (n = s.Read(buffer, got, buffer.Length - got)) > 0;) got += n;
        if (got < SaveFile.HeaderSize + 8) return false;
        var r = new SaveReader(new ReadOnlySpan<byte>(buffer, SaveFile.HeaderSize, got - SaveFile.HeaderSize), SaveFile.Version(buffer));
        int size = r.Int(0, MaxSize), check = r.Int();
        if (r.Failed || SaveFile.HeaderSize + 8 + size > got || Check(buffer, SaveFile.HeaderSize + 8, size) != check) return false;
        Title = Encoding.UTF8.GetString(r.Bytes(r.Int()));
        long ticks = (long)r.Int() << 32 | (uint)r.Int();
        if (ticks < 0 || ticks > DateTime.MaxValue.Ticks) return false;   // else one wrong file throws and hides all slots
        SavedAt = new DateTime(ticks, DateTimeKind.Utc);
        PlayTime = r.Float();
        Picture = r.Bytes(r.Int()).ToArray();
        return !r.Failed;
    }

    static unsafe int Check(byte[] b, int start, int size) { fixed (byte* p = b) return (int)xxHash3.Hash64(p + start, size).x; }
}
```

A capture is then: `info.Write(w)`, after it the world with the same `SaveWriter`. The loader skips the block: its first `int` is its size without the 8 bytes in front.

## Picture of the slot

A 320 x 180 JPG, about 10 to 20 KB. The GPU makes the frame small, the copy arrives some frames later, and the encoder runs on a worker. The main thread is held for 0.031 / 0.040 ms by the request and for 0.045 / 0.12 ms when the copy arrives. `ReadPixels` with `EncodeToPNG` at full size: 37 ms at 1280 x 720 ([numbers](../../numbers/save-data.md#slots)).

- Take it when the player opens the menu, before the menu shows, not when the save is written.
- `ImageConversion.EncodeArrayToJPG` with a `byte[]` may run on a worker; the `NativeArray` form only on the main thread, says its page.

```csharp
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

public static class SlotPicture
{
    const int Width = 320, Height = 180;
    const GraphicsFormat Format = GraphicsFormat.R8G8B8A8_SRGB;

    // Call after WaitForEndOfFrame, with the menu hidden. done runs on the main thread, null after an error.
    public static void Take(Action<byte[]> done)
    {
        var full = RenderTexture.GetTemporary(new RenderTextureDescriptor(Screen.width, Screen.height, Format, 0) { useMipMap = true, autoGenerateMips = false });
        full.filterMode = FilterMode.Trilinear;                       // the smaller picture reads a fitting mip, no flicker of single pixels
        var small = RenderTexture.GetTemporary(Width, Height, 0, Format);
        ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
        full.GenerateMips();
        bool flip = SystemInfo.graphicsUVStartsAtTop;
        Graphics.Blit(full, small, new Vector2(1, flip ? -1 : 1), new Vector2(0, flip ? 1 : 0));
        RenderTexture.ReleaseTemporary(full);
        AsyncGPUReadback.Request(small, 0, GraphicsFormat.R8G8B8A8_SRGB, async request =>
        {
            RenderTexture.ReleaseTemporary(small);
            if (request.hasError) { done(null); return; }
            byte[] pixels = request.GetData<byte>().ToArray();
            byte[] Encode() => ImageConversion.EncodeArrayToJPG(pixels, Format, Width, Height, 0, 80);
            byte[] jpg = null;
#if UNITY_WEBGL && !UNITY_EDITOR
            jpg = Encode();                                           // no workers there
#else
            try { jpg = await Task.Run(Encode); } catch (Exception e) { Debug.LogException(e); }
#endif
            done(jpg);
        });
    }
}
```
