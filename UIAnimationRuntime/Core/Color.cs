using System;
using System.Globalization;

namespace UIAnimationRuntime.Core
{
    /// <summary>
    /// 颜色结构
    /// 包含RGBA通道，支持颜色插值
    /// </summary>
    public readonly struct Color : IEquatable<Color>
    {
        public float R { get; }  // 0-1
        public float G { get; }  // 0-1
        public float B { get; }  // 0-1
        public float A { get; }  // 0-1

        public Color(float r, float g, float b, float a = 1f)
        {
            R = Clamp01(r);
            G = Clamp01(g);
            B = Clamp01(b);
            A = Clamp01(a);
        }

        private static float Clamp01(float value) => Math.Max(0, Math.Min(1, value));

        public static Color FromRGB(float r, float g, float b, float a = 1f) => new(r, g, b, a);
        public static Color FromRGBA(float r, float g, float b, float a) => new(r, g, b, a);
        public static Color Transparent => new(0, 0, 0, 0);
        public static Color White => new(1, 1, 1, 1);
        public static Color Black => new(0, 0, 0, 1);

        public static Color Lerp(Color a, Color b, float t)
        {
            t = Clamp01(t);
            return new(
                a.R + (b.R - a.R) * t,
                a.G + (b.G - a.G) * t,
                a.B + (b.B - a.B) * t,
                a.A + (b.A - a.A) * t
            );
        }

        public bool Equals(Color other) =>
            R.Equals(other.R) && G.Equals(other.G) &&
            B.Equals(other.B) && A.Equals(other.A);

        public override bool Equals(object? obj) => obj is Color other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(R, G, B, A);

        public static bool operator ==(Color left, Color right) => left.Equals(right);
        public static bool operator !=(Color left, Color right) => !left.Equals(right);

        public override string ToString() =>
            $"#{A:X2}{R:X2}{G:X2}{B:X2}";

        public string ToRGBString() =>
            $"RGB({R:F2}, {G:F2}, {B:F2})";
    }
}
