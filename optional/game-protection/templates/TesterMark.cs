// Shows the number of a tester across the picture of a playtest build, and writes it into the log and the crash report.
// It tells you which copy leaked. It does not stop a leak, and a tester who changes the files can remove it.
//
// Set-up: put this file and TesterMark.asmdef into a folder of their own. Only builds with the symbol PLAYTEST contain it: set the symbol in the
// build profile of the playtest, or as BuildPlayerOptions.extraScriptingDefines. Release builds do not compile it.
//
// Where the number comes from:
//   Testers sign in (one build for all):  #if PLAYTEST || UNITY_EDITOR
//                                         TesterMark.Show(numberFromYourServer);
//                                         #endif
//   A copy per person (desktop):          build once, then put a file tester-number.txt with the number into the StreamingAssets folder of each
//                                         finished copy. Never into the project, or a release gets it too.
//
// Numbers are digits only, so that no name ends up in a picture. Draw them at random with 6 digits, do not count up: then nobody can guess the
// number of somebody else. The list of numbers and people stays outside the project. Tell the testers before they start that the build is marked.
using System.IO;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.CrashReportHandler;

/// <summary>The visible number of a tester. Exists only in playtest builds and in the Editor.</summary>
public sealed class TesterMark : MonoBehaviour
{
    /// <summary>File with the number in the <c>StreamingAssets</c> folder of a finished copy.</summary>
    public const string FileName = "tester-number.txt";

    /// <summary>Shown until there is a valid number, so that an unmarked build is noticed before it goes out.</summary>
    public const string NoNumber = "NO NUMBER";

    /// <summary>Numbers across and down. With 3, every cutout of half the width and half the height contains a whole number.</summary>
    public const int PerAxis = 3;

    /// <summary>Width of a bold digit with its edge, as a share of the font size, rounded up.</summary>
    public const float DigitWidth = 0.65f;

    /// <summary>Seconds until a number has moved to the place of the next one. So no corner stays free of it and no still picture can cover it.</summary>
    private const float DriftSeconds = 60f;

    /// <summary>How strongly the number covers the game. Lower disturbs less and is harder to read in a compressed video: test both.</summary>
    private const float Opacity = 0.3f;

    /// <summary>The mark of this session. After Play Mode it is a destroyed object, which counts as <c>null</c>, so it needs no reset.</summary>
    [NoAutoStaticsCleanup] private static TesterMark _mark;

    /// <summary>The text on the screen.</summary>
    private string _text;

    /// <summary>One number with the empty space around it. It is repeated over the picture, because IMGUI makes 40 bytes of garbage for each text it draws.</summary>
    private RenderTexture _tile;

    /// <summary>Shows the number of the file, or that there is none yet. Not in the Editor.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void StartInPlayer()
    {
        if (Application.isEditor) return;
        // shortcut: on Android and Web this folder cannot be read as files; there use the number of the account.
        string path = Path.Combine(Application.streamingAssetsPath, FileName);
        Show(File.Exists(path) ? File.ReadAllText(path).Trim() : null);
    }

    /// <summary>Shows a number from now on. Call it on the main thread.</summary>
    /// <param name="number">4 to 9 digits. Anything else shows <see cref="NoNumber"/>.</param>
    public static void Show(string number)
    {
        string text = IsNumber(number) ? number : NoNumber;
        if (_mark == null)
        {
            _mark = new GameObject(nameof(TesterMark)).AddComponent<TesterMark>();
            DontDestroyOnLoad(_mark.gameObject);
        }
        _mark._text = text;
        _mark.ReleaseTile();
        Debug.Log($"Tester number: {text}");
        CrashReportHandler.SetUserMetadata("tester", text);
    }

    /// <summary>Tells whether a text can be a tester number.</summary>
    /// <param name="text">The text, may be <c>null</c>.</param>
    /// <returns><c>true</c> for 4 to 9 digits.</returns>
    public static bool IsNumber(string text) => text is { Length: >= 4 and <= 9 } && text.All(c => c is >= '0' and <= '9');

    /// <summary>Size of the digits: as large as fits into the picture, smaller for long numbers on a narrow screen, so that <see cref="PerAxis"/> keeps its promise.</summary>
    /// <param name="width">Width of the screen in pixels.</param>
    /// <param name="height">Height of the screen in pixels.</param>
    /// <param name="length">Number of digits.</param>
    /// <returns>The font size in pixels.</returns>
    public static int FontSize(int width, int height, int length) =>
        Mathf.Max(10, Mathf.Min(Mathf.Min(width, height) / 25, (int)((width / 2f - width / PerAxis) / (DigitWidth * length))));

    /// <summary>Switches off the layout pass, which this class does not need.</summary>
    private void Awake() => useGUILayout = false;

    /// <summary>Frees the texture.</summary>
    private void OnDestroy() => ReleaseTile();

    /// <summary>Draws over the finished picture, whatever UI the game uses. One draw call, no garbage.</summary>
    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        int width = Screen.width, height = Screen.height;
        if (_tile == null || !_tile.IsCreated() || _tile.width != width / PerAxis || _tile.height != height / PerAxis) DrawTile(width, height);
        float drift = Mathf.Repeat(Time.unscaledTime / DriftSeconds, 1f);
        GUI.depth = int.MinValue; // in front of other OnGUI code
        GUI.color = new Color(1f, 1f, 1f, Opacity);
        GUI.DrawTextureWithTexCoords(new Rect(0, 0, width, height), _tile, new Rect(-drift, drift, PerAxis, PerAxis));
    }

    /// <summary>Draws the number once: light digits with a dark edge, so that one of them stands out on any background.</summary>
    /// <param name="width">Width of the screen.</param>
    /// <param name="height">Height of the screen.</param>
    private void DrawTile(int width, int height)
    {
        ReleaseTile();
        _tile = new RenderTexture(Mathf.Max(1, width / PerAxis), Mathf.Max(1, height / PerAxis), 0) { wrapMode = TextureWrapMode.Repeat };
        var style = new GUIStyle { font = GUI.skin.font, fontStyle = FontStyle.Bold, fontSize = FontSize(width, height, _text.Length) };
        float edge = Mathf.Max(1f, style.fontSize / 16f);
        RenderTexture before = RenderTexture.active;
        RenderTexture.active = _tile;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0, _tile.width, _tile.height, 0);
        GL.Clear(false, true, Color.clear);
        style.normal.textColor = Color.black;
        style.Draw(new Rect(edge, edge, _tile.width, _tile.height), _text, false, false, false, false);
        style.normal.textColor = Color.white;
        style.Draw(new Rect(0, 0, _tile.width, _tile.height), _text, false, false, false, false);
        GL.PopMatrix();
        RenderTexture.active = before;
    }

    /// <summary>Frees the texture, so that the next frame draws it again.</summary>
    private void ReleaseTile()
    {
        if (_tile == null) return;
        _tile.Release();
        Destroy(_tile);
        _tile = null;
    }
}
