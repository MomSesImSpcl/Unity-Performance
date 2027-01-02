// Autosave: writes the state into memory on the main thread, and the file on one worker. Never two writes at once. Needs SaveFile.cs.
//
//   public sealed class GameSave : AutoSave
//   {
//       protected override int Version => 3;
//       protected override int Capture(ref byte[] buffer) { ... }                 // with SaveWriter of SaveParts.cs, or your own writer
//   }
//
//   after loading:  save.Init(path, SaveFile.Counter(file));                      // path from Application.persistentDataPath
//   at checkpoints: save.Request();
//   on screen:      "saved" when Saving turns false and Error is null
using System;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Saves one slot when asked, when the game quits and when a phone sends it to the background. One component per slot, in the scene that
/// stays loaded: <b>a second one on the same path would write the same temp file.</b>
/// </summary>
public abstract class AutoSave : MonoBehaviour
{
    /// <summary>Header and payload. Kept, so that a save makes no garbage of its size.</summary>
    private byte[] _buffer = new byte[64 * 1024];

    /// <summary>The save.</summary>
    private string _path;

    /// <summary>Number of the last save.</summary>
    private uint _counter;

    /// <summary>A save was asked for and has not begun.</summary>
    private bool _isWanted;

    /// <summary>The save that runs, or <see langword="null"/> if there is nothing to wait for or to look at.</summary>
    private Task _running;

    /// <summary>
    /// <see langword="true"/> while the state must not be saved: until <see cref="Init"/>, during a load, while the state is half changed.
    /// Requests wait. <i>Not <c>enabled = false</c>: a disabled component still gets <c>OnApplicationQuit</c>.</i>
    /// </summary>
    public bool Hold { get; set; } = true;

    /// <summary><see langword="true"/> while a save is wanted or runs, <see langword="false"/> otherwise.</summary>
    public bool Saving => _isWanted || _running != null;

    /// <summary>What went wrong in the last save, or <see langword="null"/> if it is on the disk. Tell the player; the next request tries again.</summary>
    public Exception Error { get; private set; }

    /// <summary>Version of the payload's format. Raise it with each change of the format: it makes an older game refuse a newer save.</summary>
    protected abstract int Version { get; }

    /// <summary>Writes the state behind <see cref="SaveFile.HeaderSize"/>. Main thread, in one go: the written bytes are the snapshot.</summary>
    /// <param name="buffer">The buffer. Replace it by a longer one if it is too short.</param>
    /// <returns>The length of the payload in bytes, without the header.</returns>
    protected abstract int Capture(ref byte[] buffer);

    /// <summary>Ends <see cref="Hold"/>. Call it when the loaded or new state is complete.</summary>
    /// <param name="path">The save, in a folder that exists.</param>
    /// <param name="counter"><see cref="SaveFile.Counter"/> of the loaded file, 0 for a new game.</param>
    public void Init(string path, uint counter)
    {
        _path = path;
        _counter = counter;
        Hold = false;
    }

    /// <summary>Asks for a save. Requests during a running save become one save after it.</summary>
    public void Request() => _isWanted = true;

    /// <summary>Looks after the running save and begins the next one.</summary>
    private void Update()
    {
        if (_running != null && _running.IsCompleted) Finish();
        if (_running == null && _isWanted && !Hold) Save(onWorker: true);
    }

    /// <summary>Saves when a phone sends the game to the background: the last call there that is certain.</summary>
    /// <param name="isPaused">Whether the game goes to the background.</param>
    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused && Application.isMobilePlatform) SaveNow();
    }

    /// <summary>Saves before the game ends.</summary>
    private void OnApplicationQuit() => SaveNow();

    /// <summary>Saves and waits until the file is on the disk. Does nothing during <see cref="Hold"/>, except waiting for a running save.</summary>
    private void SaveNow()
    {
        if (_running != null) Finish();
        if (Hold) return;
        Save(onWorker: false);
        Finish();
    }

    /// <summary>Takes the snapshot and writes it.</summary>
    /// <param name="onWorker">Whether to write on a worker. Always here on the Web, which has no managed threads.</param>
    private void Save(bool onWorker)
    {
        int payload = Capture(ref _buffer);
        _isWanted = false;
        byte[] buffer = _buffer;
        string path = _path;
        int version = Version;
        uint counter = ++_counter;
        Action write = () => SaveFile.Write(path, buffer, payload, version, counter);
#if UNITY_WEBGL && !UNITY_EDITOR
        onWorker = false;
#endif
        _running = onWorker ? Task.Run(write) : RunHere(write);
    }

    /// <summary>Runs the write on this thread, with the same result as a task on a worker.</summary>
    /// <param name="write">The write.</param>
    /// <returns>A finished task.</returns>
    private static Task RunHere(Action write)
    {
        try
        {
            write();
            return Task.CompletedTask;
        }
        catch (Exception e)
        {
            return Task.FromException(e);
        }
    }

    /// <summary>Takes the result of the running save, and waits for it if it still runs.</summary>
    private void Finish()
    {
        Error = null;
        try { _running.Wait(); }
        catch (AggregateException e)
        {
            Error = e.InnerException;
            Debug.LogException(Error);
        }
        _running = null;
    }
}
