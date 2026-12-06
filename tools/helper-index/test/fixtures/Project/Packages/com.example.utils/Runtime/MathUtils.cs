namespace Example.Utils
{
    /// <summary>Math helpers shared between projects.</summary>
    public static class MathUtils
    {
        /// <summary>Remaps a value from one range to another range, unclamped.</summary>
        public static float Remap(float value, float fromMin, float fromMax, float toMin, float toMax)
            => toMin + (value - fromMin) * (toMax - toMin) / (fromMax - fromMin);
    }
}
