using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>Play Mode tests of <see cref="CameraShake"/> and <see cref="GameTime"/>. Times are added up frame by frame with the same cap of 1/30 s per frame, so a slow test computer changes nothing.</summary>
public sealed class ShakeHitStopTests
{
    /// <summary>The cap of both components: a longer frame counts as this many seconds.</summary>
    private const float LongestFrame = 1f / 30f;

    /// <summary>The object that holds everything of a test.</summary>
    private GameObject _root;

    /// <summary>The object under test for hit stops, on <see cref="_root"/>.</summary>
    private GameTime _time;

    /// <summary>Time scale before the test.</summary>
    private float _oldScale;

    /// <summary>Fixed time step before the test.</summary>
    private float _oldStep;

    /// <summary>Real seconds of this frame as the components count them.</summary>
    private static float Seconds => Mathf.Min(Time.unscaledDeltaTime, LongestFrame);

    /// <summary>Notes the settings and creates the objects.</summary>
    [SetUp]
    public void Create()
    {
        _oldScale = Time.timeScale;
        _oldStep = Time.fixedDeltaTime;
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        _root = new GameObject("Test");
        _time = _root.AddComponent<GameTime>();
    }

    /// <summary>Removes the objects and restores the settings.</summary>
    [TearDown]
    public void Remove()
    {
        Object.DestroyImmediate(_root);
        Time.timeScale = _oldScale;
        Time.fixedDeltaTime = _oldStep;
    }

    /// <summary>Creates a shake that moves and turns. All that are created in one frame get the same noise, so their poses can be compared.</summary>
    /// <param name="fall">What the shake loses per second.</param>
    /// <returns>The component.</returns>
    private CameraShake Shake(float fall = 0f)
    {
        var shake = new GameObject("Shake").AddComponent<CameraShake>();
        shake.transform.SetParent(_root.transform, false);
        JsonUtility.FromJsonOverwrite("{\"_maxOffset\":{\"x\":1,\"y\":1,\"z\":1},\"_fallPerSecond\":" + fall.ToString(System.Globalization.CultureInfo.InvariantCulture) + "}", shake);
        return shake;
    }

    /// <summary>Checks over some frames that a shake is a multiple of another one.</summary>
    /// <param name="shake">The shake.</param>
    /// <param name="other">The one to compare with.</param>
    /// <param name="factor">How many times as strong it must be.</param>
    private static IEnumerator AssertRatio(CameraShake shake, CameraShake other, float factor)
    {
        float most = 0f;
        for (int i = 0; i < 20; i++)
        {
            yield return null; // the pose of the last LateUpdate
            Vector3 expected = other.transform.localPosition * factor;
            Assert.Less(Vector3.Distance(expected, shake.transform.localPosition), 1e-4f);
            most = Mathf.Max(most, expected.magnitude);
        }
        Assert.Greater(most, 0.001f, "nothing shook at all");
    }

    /// <summary>Sources add up, and the strength is the square of the sum.</summary>
    [UnityTest]
    public IEnumerator ShakesAddUp()
    {
        CameraShake twice = Shake(), sum = Shake(), half = Shake();
        twice.Add(0.3f);
        twice.Add(0.3f);
        sum.Add(0.6f);
        half.Add(0.3f);
        yield return AssertRatio(twice, sum, 1f);
        yield return AssertRatio(twice, half, 4f);
    }

    /// <summary>A row of small events stops at its ceiling, everything stops at 1, and another event goes above the ceiling.</summary>
    [UnityTest]
    public IEnumerator CeilingHolds()
    {
        CameraShake row = Shake(), ceiling = Shake(), many = Shake(), full = Shake();
        for (int i = 0; i < 10; i++) row.Add(0.15f, 0.4f);
        ceiling.Add(0.4f);
        for (int i = 0; i < 10; i++) many.Add(0.7f, 5f);
        full.Add(1f);
        yield return AssertRatio(row, ceiling, 1f);
        yield return AssertRatio(many, full, 1f);
        row.Add(0.6f);
        yield return null;
        yield return AssertRatio(row, full, 1f);
    }

    /// <summary>A small event during an explosion, also one with a low ceiling, leaves the explosion as it is or adds to it.</summary>
    [UnityTest]
    public IEnumerator SmallShakeNeverCutsABigOne()
    {
        CameraShake both = Shake(), big = Shake();
        both.Add(0.8f);
        both.Add(0.1f, 0.3f);
        both.Add(-0.5f);
        big.Add(0.8f);
        yield return AssertRatio(both, big, 1f);
    }

    /// <summary>Half the range away a quarter of the amount arrives, at the range nothing. The player's option weakens the result.</summary>
    [UnityTest]
    public IEnumerator DistanceAndOption()
    {
        CameraShake near = Shake(), far = Shake(), quarter = Shake(), option = Shake();
        yield return null; // without a shake they switch themselves off
        near.AddAt(new Vector3(0f, 5f, 0f), 10f, 0.8f);
        far.AddAt(new Vector3(10f, 0f, 0f), 10f, 1f);
        quarter.Add(0.2f);
        option.Add(0.2f);
        option.Strength = 0.5f;
        Assert.IsFalse(far.enabled);
        yield return AssertRatio(near, quarter, 1f);
        yield return AssertRatio(option, quarter, 0.5f);
    }

    /// <summary>The shake falls at its speed, also while the game stands still, ends exactly in the rest pose and switches the component off.</summary>
    [UnityTest]
    public IEnumerator RestPoseComesBackExactly()
    {
        CameraShake shake = Shake(2f);
        _time.HitStop(10f);
        yield return null;
        yield return null;
        Assert.AreEqual(0f, Time.deltaTime);
        shake.Add(1f);
        float seconds = Seconds; // the LateUpdate of this frame is still to come
        bool hasMoved = false;
        yield return null;
        while (shake.enabled)
        {
            hasMoved |= shake.transform.localPosition != Vector3.zero && shake.transform.localRotation != Quaternion.identity;
            seconds += Seconds;
            Assert.Less(seconds, 2f, "must end");
            yield return null;
        }
        Assert.IsTrue(hasMoved);
        Assert.AreEqual(0.5f, seconds, LongestFrame + 0.001f);
        AssertRest(shake);
    }

    /// <summary>After <see cref="CameraShake.Clear"/> the next frame is at rest, and a new shake works.</summary>
    [UnityTest]
    public IEnumerator ClearEndsTheShake()
    {
        CameraShake shake = Shake();
        shake.Add(1f);
        yield return null;
        yield return null;
        Assert.IsTrue(shake.transform.localPosition != Vector3.zero);
        shake.Clear();
        yield return null;
        AssertRest(shake);
        Assert.IsFalse(shake.enabled);
        shake.Add(1f);
        yield return null;
        Assert.IsTrue(shake.enabled && shake.transform.localPosition != Vector3.zero);
    }

    /// <summary>Checks for exactly zero, without the tolerance of the operators.</summary>
    /// <param name="shake">The shake.</param>
    private static void AssertRest(CameraShake shake)
    {
        Vector3 position = shake.transform.localPosition;
        Quaternion rotation = shake.transform.localRotation;
        Assert.IsTrue(position.x == 0f && position.y == 0f && position.z == 0f, position.ToString("R"));
        Assert.IsTrue(rotation.x == 0f && rotation.y == 0f && rotation.z == 0f && rotation.w == 1f, rotation.ToString("R"));
    }

    /// <summary>Waits as long as the time scale has a value.</summary>
    /// <param name="scale">The value.</param>
    /// <param name="seconds">How long it must have it.</param>
    private static IEnumerator AssertLasts(float scale, float seconds)
    {
        float sum = 0f, last = 0f;
        Assert.AreEqual(scale, Time.timeScale, 1e-4f);
        do
        {
            yield return null;
            last = Seconds;
            sum += last;
            Assert.Less(sum, seconds + 1f, $"time scale {scale} does not end");
        }
        while (Mathf.Abs(Time.timeScale - scale) < 1e-4f);
        Assert.GreaterOrEqual(sum, seconds - 0.001f, $"time scale {scale} ended too early");
        Assert.Less(sum - last, seconds + 0.001f, $"time scale {scale} ended too late");
    }

    /// <summary>Lets some time pass.</summary>
    /// <param name="seconds">Real seconds.</param>
    private static IEnumerator Wait(float seconds)
    {
        for (float sum = 0f; sum < seconds; sum += Seconds) yield return null;
    }

    /// <summary>Of hits at the same time the longest counts, in either order, never the sum.</summary>
    /// <param name="first">Seconds of the first hit.</param>
    /// <param name="second">Seconds of the second hit.</param>
    [UnityTest]
    public IEnumerator LongestOfOverlappingStops([Values(0.1f, 0.25f)] float first, [Values(0.1f, 0.25f)] float second)
    {
        yield return null;
        _time.HitStop(first);
        _time.HitStop(second);
        yield return AssertLasts(0f, Mathf.Max(first, second));
        Assert.AreEqual(1f, Time.timeScale);
    }

    /// <summary>Shortly after a stop an equal one is ignored and a longer one counts. After the gap every stop counts again.</summary>
    [UnityTest]
    public IEnumerator GapAfterAStop()
    {
        yield return null;
        _time.HitStop(0.1f);
        yield return AssertLasts(0f, 0.1f);
        _time.HitStop(0.1f);
        Assert.AreEqual(1f, Time.timeScale, "an equal stop right after the first");
        _time.HitStop(0.12f);
        yield return AssertLasts(0f, 0.12f);
        yield return Wait(0.15f + 2f * LongestFrame);
        _time.HitStop(0.05f);
        yield return AssertLasts(0f, 0.05f);
    }

    /// <summary>With the option at 0 nothing freezes, at a half it is half as long.</summary>
    [UnityTest]
    public IEnumerator HitStopOption()
    {
        yield return null;
        _time.HitStopStrength = 0f;
        _time.HitStop(0.2f);
        Assert.AreEqual(1f, Time.timeScale);
        _time.HitStopStrength = 0.5f;
        _time.HitStop(0.2f);
        yield return AssertLasts(0f, 0.1f);
    }

    /// <summary>The end of a hit stop does not wake a paused game. The rest of the stop follows after the pause.</summary>
    [UnityTest]
    public IEnumerator PauseWinsOverTheEndOfAStop()
    {
        yield return null;
        _time.HitStop(0.1f);
        _time.IsPaused = true;
        for (float sum = 0f; sum < 0.3f; sum += Seconds)
        {
            yield return null;
            Assert.AreEqual(0f, Time.timeScale);
        }
        _time.IsPaused = false;
        yield return AssertLasts(0f, 0.1f);
        _time.IsPaused = true;
        Assert.AreEqual(0f, Time.timeScale);
        _time.IsPaused = false;
        Assert.AreEqual(1f, Time.timeScale);
    }

    /// <summary>The slowest of two counts, then the other one, then normal speed. The number of physics steps per real second stays.</summary>
    [UnityTest]
    public IEnumerator SlowMotionsOverlapAndEnd()
    {
        yield return null;
        _time.SlowMotion(0.5f, 0.4f);
        _time.SlowMotion(0.25f, 0.2f);
        Assert.AreEqual(0.005f, Time.fixedDeltaTime, 1e-5f);
        yield return AssertLasts(0.25f, 0.2f);
        Assert.AreEqual(0.5f, Time.timeScale);
        Assert.AreEqual(0.01f, Time.fixedDeltaTime, 1e-5f);
        yield return Wait(0.2f + LongestFrame);
        Assert.AreEqual(1f, Time.timeScale);
        Assert.AreEqual(0.02f, Time.fixedDeltaTime, 1e-5f);
    }

    /// <summary>A hit stop holds the time of a slow motion, which goes on afterwards with all that was left.</summary>
    [UnityTest]
    public IEnumerator HitStopInsideSlowMotion()
    {
        yield return null;
        _time.SlowMotion(0.5f, 0.2f);
        _time.HitStop(0.15f);
        Assert.AreEqual(0.01f, Time.fixedDeltaTime, 1e-5f, "a hit stop leaves the step alone");
        yield return AssertLasts(0f, 0.15f);
        yield return AssertLasts(0.5f, 0.2f);
        Assert.AreEqual(1f, Time.timeScale);
    }

    /// <summary>A slow motion down to 0 keeps the last valid physics step and ends like any other.</summary>
    [UnityTest]
    public IEnumerator SlowMotionToZeroKeepsAValidStep()
    {
        yield return null;
        _time.SlowMotion(0f, 0.1f);
        Assert.AreEqual(0.02f, Time.fixedDeltaTime, 1e-5f);
        yield return AssertLasts(0f, 0.1f);
        Assert.AreEqual(1f, Time.timeScale);
        _time.SlowMotion(0.5f, 1f);
        _time.SlowMotion(0f, 0.1f);
        Assert.AreEqual(0.01f, Time.fixedDeltaTime, 1e-5f);
        yield return AssertLasts(0f, 0.1f);
        Assert.AreEqual(0.01f, Time.fixedDeltaTime, 1e-5f);
    }

    /// <summary>When the component goes, for example with its scene, the game runs at normal speed, and nothing old comes back with it.</summary>
    [UnityTest]
    public IEnumerator DisablingRestoresTheSettings()
    {
        yield return null;
        _time.SlowMotion(0.5f, 10f);
        _time.HitStop(10f);
        _time.IsPaused = true;
        yield return null;
        Assert.AreEqual(0f, Time.timeScale);
        _time.enabled = false;
        Assert.AreEqual(1f, Time.timeScale);
        Assert.AreEqual(0.02f, Time.fixedDeltaTime, 1e-5f);
        _time.enabled = true;
        yield return null;
        yield return null;
        Assert.AreEqual(1f, Time.timeScale);
        Assert.IsFalse(_time.IsPaused);
        _time.SlowMotion(0f, 10f);
        Object.DestroyImmediate(_time);
        Assert.AreEqual(1f, Time.timeScale);
        Assert.AreEqual(0.02f, Time.fixedDeltaTime, 1e-5f);
    }
}
