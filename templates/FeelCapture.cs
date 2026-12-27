using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Records consecutive frames in Play mode as one contact sheet (PNG, pictures numbered from 0) and their times as text: delay after an
/// input, peak, end, overlap. Any render pipeline. Works in the Editor and in builds whose managed code variant includes instrumentation;
/// other builds drop every call. Needs the built-in module Screen Capture, which new projects have.<br/>
/// Do not put it in an Editor folder. Keep the Game view in front and focused.<br/>
/// Batch mode has no Game view and no end of frame: a camera is recorded, late in LateUpdate, after the cameras have moved.
/// </summary>
[AddComponentMenu("")]
[DefaultExecutionOrder(32000)]
public sealed class FeelCapture : MonoBehaviour
{
    /// <summary>Starts a recording; picture 0 is the frame of this call. Ignored while one runs, so the call may stand in an event that repeats.</summary>
    /// <param name="frames">Number of pictures, up to 120.</param>
    /// <param name="path">PNG to write, for example Logs/hit.png (in a build below Application.persistentDataPath). The times go beside it as .txt.</param>
    /// <param name="camera">Null: the Game view with its UI, in batch mode Camera.main. A camera: only its picture, without Overlay UI.</param>
    /// <param name="fps">Frame rate to hold while recording, for example 30, 60 or 120: game time moves on by exactly 1 / fps per picture, also when a frame takes longer. 0 leaves the project's setting.</param>
    [Conditional("UNITY_INCLUDE_INSTRUMENTATION")]
    public static void Begin(int frames, string path, Camera camera = null, int fps = 60)
    {
#if UNITY_INCLUDE_INSTRUMENTATION
        if (_running) return;
        if (Application.isBatchMode && !camera) camera = Camera.main;
        _running = new GameObject(nameof(FeelCapture)).AddComponent<FeelCapture>();
        DontDestroyOnLoad(_running.gameObject);
        IEnumerator record = _running.Record(Mathf.Clamp(frames, 1, 120), path, camera, fps);
        if (!Application.isBatchMode) _running.StartCoroutine(record);
        else
        {
            _running._batchRecord = record;
            record.MoveNext(); // prepares the buffers; LateUpdate takes the pictures
        }
#endif
    }

    /// <summary>Notes something at the current picture ("input", "hit"): its number turns yellow and the note stands in the text file.</summary>
    [Conditional("UNITY_INCLUDE_INSTRUMENTATION")]
    public static void Mark(string note)
    {
#if UNITY_INCLUDE_INSTRUMENTATION
        if (_running && _running._count < _running._notes.Length) _running._notes[_running._count] += note + " ";
#endif
    }

#if UNITY_INCLUDE_INSTRUMENTATION
    /// <summary>Longer side of one picture, and size of one dot of the numbers, in pixels.</summary>
    const int Cell = 480, Dot = 4;
    /// <summary>Digits 0 to 9: five rows each, every row three dots as one octal digit.</summary>
    const string Digits = "75557262277174771717557117471774757711117575775717";
    /// <summary>The running recording. A destroyed one equals null, so nothing is left for the next Play session.</summary>
    static FeelCapture _running;
    /// <summary>The pictures, and a buffer of twice their size: shrinking in two steps keeps thin sparks and lines.</summary>
    RenderTexture[] _cells = Array.Empty<RenderTexture>();
    RenderTexture _half;
    /// <summary>Per picture: game time since the start in seconds, and real milliseconds since the frame before.</summary>
    Vector2[] _times;
    string[] _notes = Array.Empty<string>();
    int _count, _oldFps, _oldVSync;
    float _oldCapture;
    /// <summary>The recording in batch mode, where no coroutine reaches the end of a frame.</summary>
    IEnumerator _batchRecord;

    /// <summary>Takes one picture per frame in batch mode.</summary>
    void LateUpdate() => _batchRecord?.MoveNext();

    /// <summary>Takes the pictures at the end of each frame, then writes the files and removes this object.</summary>
    IEnumerator Record(int frames, string path, Camera camera, int fps)
    {
        (_oldFps, _oldVSync, _oldCapture) = (Application.targetFrameRate, QualitySettings.vSyncCount, Time.captureDeltaTime);
        // Creating the pictures takes some tenths of a second. Without the fixed step the game would jump over the start of the event.
        if (fps > 0) (Application.targetFrameRate, QualitySettings.vSyncCount, Time.captureDeltaTime) = (fps, 0, 1f / fps);
        bool gameView = !camera;
        Vector2 size = gameView ? new Vector2(Screen.width, Screen.height) : new Vector2(camera.pixelWidth, camera.pixelHeight);
        Vector2Int cell = Vector2Int.RoundToInt(size * (Cell / Mathf.Max(size.x, size.y)));
        _half = RenderTexture.GetTemporary(cell.x * 2, cell.y * 2, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
        _cells = new RenderTexture[frames];
        for (int i = 0; i < frames; i++) _cells[i] = RenderTexture.GetTemporary(cell.x, cell.y, 0);
        (_times, _notes) = (new Vector2[frames], new string[frames]);
        float start = Time.time;
        double last = Time.realtimeSinceStartupAsDouble;
        var endOfFrame = new WaitForEndOfFrame();
        for (; _count < frames; _count++)
        {
            yield return endOfFrame;
            if (!gameView && !camera) break; // the camera went away with its scene
            double now = Time.realtimeSinceStartupAsDouble;
            _times[_count] = new Vector2(Time.time - start, (float)(now - last) * 1000f);
            last = now;
            RenderTexture previous = RenderTexture.active;
            if (gameView) CopyScreen(_half); else Render(camera, _half);
            Graphics.Blit(_half, _cells[_count]);
            RenderTexture.active = previous;
        }
        try { if (_count > 0) Save(Path.GetFullPath(path), cell.x, cell.y); }
        finally { Destroy(gameObject); }
    }

    /// <summary>Copies the finished Game view. By design Unity delivers it upside down on every graphics API except OpenGL.</summary>
    static void CopyScreen(RenderTexture target)
    {
        RenderTexture screen = RenderTexture.GetTemporary(Screen.width, Screen.height, 0);
        ScreenCapture.CaptureScreenshotIntoRenderTexture(screen);
        bool flip = SystemInfo.graphicsUVStartsAtTop;
        Graphics.Blit(screen, target, new Vector2(1f, flip ? -1f : 1f), new Vector2(0f, flip ? 1f : 0f));
        RenderTexture.ReleaseTemporary(screen);
    }

    /// <summary>Renders the camera once more with the active render pipeline.</summary>
    static void Render(Camera camera, RenderTexture target)
    {
        var request = new RenderPipeline.StandardRequest { destination = target };
        if (RenderPipeline.SupportsRenderRequest(camera, request)) { RenderPipeline.SubmitRenderRequest(camera, request); return; }
        RenderTexture old = camera.targetTexture;
        camera.targetTexture = target;
        camera.Render();
        camera.targetTexture = old;
    }

    /// <summary>Reads the pictures back and writes both files; only at the end, because waiting for the GPU would disturb the recording.</summary>
    void Save(string path, int w, int h)
    {
        // About as wide as high: a viewer that shrinks a tall strip makes its pictures unreadable.
        int columns = Mathf.CeilToInt(Mathf.Sqrt(_count * (float)h / w)), rows = (_count + columns - 1) / columns;
        var sheet = new Texture2D(w * columns, h * rows, TextureFormat.RGB24, false);
        var text = new StringBuilder("picture | game time s | real ms since the frame before (a slow frame shows one line later) | notes\n");
        for (int i = 0; i < _count; i++)
        {
            int left = i % columns * w, bottom = (rows - 1 - i / columns) * h;
            RenderTexture.active = _cells[i];
            sheet.ReadPixels(new Rect(0, 0, w, h), left, bottom);
            DrawNumber(sheet, i.ToString(), left, bottom + h - 1, _notes[i] == null ? Color.white : Color.yellow);
            text.AppendLine(FormattableString.Invariant($"{i} | {_times[i].x:F3} | {_times[i].y:F1} | {_notes[i]}"));
        }
        RenderTexture.active = null;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, sheet.EncodeToPNG());
        File.WriteAllText(Path.ChangeExtension(path, ".txt"), text.ToString());
        Destroy(sheet);
        UnityEngine.Debug.Log($"FeelCapture: {_count} frames in {path}");
    }

    /// <summary>Draws a number on black, to the right and downward from the given pixel.</summary>
    static void DrawNumber(Texture2D sheet, string number, int left, int top, Color color)
    {
        for (int i = 0; i < 7 * Dot * (number.Length * 4 + 1) * Dot; i++)
        {
            int x = i / (7 * Dot), y = i % (7 * Dot), column = x / Dot - 1, row = y / Dot - 1;
            bool lit = column >= 0 && column % 4 < 3 && row >= 0 && row < 5
                && (Digits[(number[column / 4] - '0') * 5 + row] - '0' >> 2 - column % 4 & 1) == 1;
            sheet.SetPixel(left + x, top - y, lit ? color : Color.black);
        }
    }

    /// <summary>Gives the frame rate and the buffers back, also when Play mode ends in the middle.</summary>
    void OnDestroy()
    {
        (Application.targetFrameRate, QualitySettings.vSyncCount, Time.captureDeltaTime) = (_oldFps, _oldVSync, _oldCapture);
        foreach (RenderTexture cell in _cells) RenderTexture.ReleaseTemporary(cell);
        RenderTexture.ReleaseTemporary(_half);
    }
#endif
}
