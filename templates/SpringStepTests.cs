using System;
using NUnit.Framework;
using UnityEngine;

/// <summary>Edit Mode tests of <see cref="SpringStep"/>. The expected values come from a fine numeric integration with <see cref="double"/>, not from the formula.</summary>
public sealed class SpringStepTests
{
    /// <summary>Damping below, near, at and above 1, also on both sides of the limits between the branches of the formula.</summary>
    private static readonly float[] Dampings = { 0f, 0.1f, 0.4f, 0.8f, 0.99f, 0.9999f, 0.99996f, 1f, 1.00004f, 1.0001f, 1.01f, 1.5f, 4f, 20f };

    /// <summary>Moves a spring in very small steps (Runge-Kutta, fourth order).</summary>
    /// <param name="hertz">Swings per second.</param>
    /// <param name="damping">The damping.</param>
    /// <param name="seconds">How long.</param>
    /// <param name="x">Distance from the target.</param>
    /// <param name="v">Speed.</param>
    /// <param name="peak">The largest distance on the way.</param>
    private static void Integrate(double hertz, double damping, double seconds, ref double x, ref double v, out double peak)
    {
        double w = 2.0 * Math.PI * hertz;
        int steps = (int)Math.Ceiling(seconds * w * (1.0 + damping) * 200.0);
        double h = seconds / steps;
        double Pull(double distance, double speed) => -w * w * distance - 2.0 * damping * w * speed;
        peak = Math.Abs(x);
        for (int i = 0; i < steps; i++)
        {
            double a1 = Pull(x, v);
            double v2 = v + 0.5 * h * a1, a2 = Pull(x + 0.5 * h * v, v2);
            double v3 = v + 0.5 * h * a2, a3 = Pull(x + 0.5 * h * v2, v3);
            double v4 = v + h * a3, a4 = Pull(x + h * v3, v4);
            x += h / 6.0 * (v + 2.0 * v2 + 2.0 * v3 + v4);
            v += h / 6.0 * (a1 + 2.0 * a2 + 2.0 * a3 + a4);
            peak = Math.Max(peak, Math.Abs(x));
        }
    }

    /// <summary>One step gives what the integration gives, for frames from 1 ms to half a second.</summary>
    /// <param name="damping">The damping.</param>
    [TestCaseSource(nameof(Dampings))]
    public void EqualsIntegration(float damping)
    {
        foreach (float hertz in new[] { 0.5f, 3f, 12f })
            foreach (float seconds in new[] { 0.001f, 1f / 60f, 0.1f, 0.5f })
            {
                float value = 7f;
                float speed = -25f;
                double x = value - 5.0;
                double v = speed;
                Integrate(hertz, damping, seconds, ref x, ref v, out _);
                new SpringStep(hertz, damping, seconds).Step(ref value, ref speed, 5f);
                string at = $"{hertz} Hz, damping {damping}, {seconds} s";
                Assert.AreEqual(5.0 + x, value, 0.002, at);
                Assert.AreEqual(v, speed, 0.002 * 2.0 * Math.PI * hertz + 0.01, at);
            }
    }

    /// <summary>A long frame ends where many short ones end.</summary>
    /// <param name="damping">The damping.</param>
    [TestCaseSource(nameof(Dampings))]
    public void OneLongStepEqualsManyShortOnes(float damping)
    {
        float longValue = 1f, longSpeed = 10f, shortValue = 1f, shortSpeed = 10f;
        new SpringStep(3f, damping, 0.2f).Step(ref longValue, ref longSpeed, 0f);
        var step = new SpringStep(3f, damping, 0.0001f);
        for (int i = 0; i < 2000; i++) step.Step(ref shortValue, ref shortSpeed, 0f);
        Assert.AreEqual(longValue, shortValue, 0.003f);
        Assert.AreEqual(longSpeed, shortSpeed, 0.05f);
    }

    /// <summary>A frame without time, or with a time that is no number, changes nothing at all.</summary>
    /// <param name="seconds">The time.</param>
    [TestCase(0f)]
    [TestCase(-0.1f)]
    [TestCase(float.NaN)]
    public void NoTimeNoChange(float seconds)
    {
        foreach (float damping in Dampings)
        {
            float value = 3f, speed = -4f;
            new SpringStep(5f, damping, seconds).Step(ref value, ref speed, 1f);
            Assert.AreEqual(3f, value);
            Assert.AreEqual(-4f, speed);
        }
    }

    /// <summary>After a hitch or with a very stiff spring the value is at the target, never infinite or NaN.</summary>
    /// <param name="damping">The damping.</param>
    [TestCaseSource(nameof(Dampings))]
    public void NeverOverflows(float damping)
    {
        foreach (float hertz in new[] { 1f, 60f, 1000f, 1e6f })
            foreach (float seconds in new[] { 1f / 60f, 1f, 30f, 3600f })
            {
                float value = 1f, speed = 0f;
                var step = new SpringStep(hertz, damping, seconds);
                for (int i = 0; i < 20; i++) step.Step(ref value, ref speed, 0f);
                string at = $"{hertz} Hz, {seconds} s: {value}, {speed}";
                Assert.IsFalse(float.IsNaN(value) || float.IsNaN(speed), at);
                Assert.LessOrEqual(Mathf.Abs(value), 1.01f, at);
                if (damping >= 0.1f && hertz * seconds > 30f) Assert.AreEqual(0f, value, 0.001f, at);
            }
    }

    /// <summary>The kick swings out to the asked value, in the integration and in frames of a game.</summary>
    /// <param name="damping">The damping.</param>
    [TestCaseSource(nameof(Dampings))]
    public void KickPeaksAtTheAskedValue(float damping)
    {
        const float peak = 0.4f, hertz = 6f;
        float kick = SpringStep.KickSpeed(peak, hertz, damping);
        double x = 0.0, v = kick;
        Integrate(hertz, damping, 0.5, ref x, ref v, out double highest);
        Assert.AreEqual(peak, highest, 0.001);

        float value = 0f, speed = kick, seen = 0f;
        var step = new SpringStep(hertz, damping, 1f / 2000f);
        for (int i = 0; i < 1000; i++)
        {
            step.Step(ref value, ref speed, 0f);
            seen = Mathf.Max(seen, value);
        }
        Assert.AreEqual(peak, seen, 0.001f);
    }

    /// <summary>Both vector forms move each axis like a single number.</summary>
    [Test]
    public void VectorsMoveLikeNumbers()
    {
        var step = new SpringStep(4f, 0.3f, 0.03f);
        Vector3 value3 = new Vector3(1f, -2f, 3f), speed3 = new Vector3(-5f, 6f, 7f), target = new Vector3(0.5f, 0f, -1f);
        Vector2 value2 = value3, speed2 = speed3;
        float[] values = { value3.x, value3.y, value3.z }, speeds = { speed3.x, speed3.y, speed3.z };
        for (int i = 0; i < 3; i++) step.Step(ref values[i], ref speeds[i], target[i]);
        step.Step(ref value3, ref speed3, target);
        step.Step(ref value2, ref speed2, (Vector2)target);
        for (int i = 0; i < 3; i++)
        {
            Assert.AreEqual(values[i], value3[i], 1e-5f);
            Assert.AreEqual(speeds[i], speed3[i], 1e-4f);
            if (i == 2) continue;
            Assert.AreEqual(values[i], value2[i], 1e-5f);
            Assert.AreEqual(speeds[i], speed2[i], 1e-4f);
        }
    }

    /// <summary>An angle never turns by more than half a circle, whatever range the numbers come in.</summary>
    /// <param name="from">The start angle.</param>
    /// <param name="to">The target.</param>
    /// <param name="way">The turn that is expected, in degrees.</param>
    [TestCase(350f, 10f, 20f)]
    [TestCase(10f, 350f, -20f)]
    [TestCase(-170f, 170f, -20f)]
    [TestCase(725f, 0f, -5f)]
    [TestCase(90f, 200f, 110f)]
    public void AngleGoesTheShortWay(float from, float to, float way)
    {
        var step = new SpringStep(3f, 1f, 1f / 60f);
        float degrees = from, speed = 0f, turned = 0f;
        for (int i = 0; i < 120; i++)
        {
            float before = degrees;
            step.StepAngle(ref degrees, ref speed, to);
            float turn = Mathf.DeltaAngle(before, degrees);
            Assert.GreaterOrEqual(turn * Mathf.Sign(way), -0.001f, "always in the same direction");
            turned += turn;
        }
        Assert.AreEqual(way, turned, 0.01f);
        Assert.AreEqual(to, degrees, 0.01f);
    }

    /// <summary>The turning point and the way through the target are not rest. Once at rest, the spring stays inside the limit.</summary>
    [Test]
    public void RestNeedsDistanceAndSpeed()
    {
        const float hertz = 5f, smallest = 0.01f;
        Assert.IsFalse(SpringStep.IsAtRest(0.5f, 0f, hertz, smallest), "turning point");
        Assert.IsFalse(SpringStep.IsAtRest(-0.5f, 0f, hertz, smallest), "turning point on the other side");
        Assert.IsFalse(SpringStep.IsAtRest(0f, -3f, hertz, smallest), "on its way through the target");
        Assert.IsTrue(SpringStep.IsAtRest(0f, 0f, hertz, smallest));

        var step = new SpringStep(hertz, 0.4f, 1f / 60f);
        float value = 1f, speed = 0f;
        int frames = 0;
        while (!SpringStep.IsAtRest(value, speed, hertz, smallest))
        {
            step.Step(ref value, ref speed, 0f);
            Assert.Less(++frames, 120, "must come to rest");
        }
        for (int i = 0; i < 120; i++)
        {
            step.Step(ref value, ref speed, 0f);
            Assert.LessOrEqual(Mathf.Abs(value), smallest);
        }

        foreach (float damping in Dampings) // the worst case: both just below the limit, in the same direction
        {
            double x = 0.999 * smallest, v = x * 2.0 * Math.PI * hertz;
            Assert.IsTrue(SpringStep.IsAtRest((float)x, (float)v, hertz, smallest));
            Integrate(hertz, damping, 0.5, ref x, ref v, out double highest);
            Assert.Less(highest, 1.415 * smallest);
        }
    }
}
