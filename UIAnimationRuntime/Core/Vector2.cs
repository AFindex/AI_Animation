using System;

namespace UIAnimationRuntime.Core
{
    /// <summary>
    /// 二维向量结构
    /// 兼容Unity的Vector2但在独立运行时可用
    /// </summary>
    public readonly struct Vector2 : IEquatable<Vector2>
    {
        public float X { get; }
        public float Y { get; }

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public static Vector2 Zero => new(0, 0);
        public static Vector2 One => new(1, 1);

        public Vector2 Add(Vector2 other) => new(X + other.X, Y + other.Y);
        public Vector2 Multiply(float scalar) => new(X * scalar, Y * scalar);

        public float Distance(Vector2 other)
        {
            float dx = X - other.X;
            float dy = Y - other.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public bool Equals(Vector2 other) => X.Equals(other.X) && Y.Equals(other.Y);
        public override bool Equals(object? obj) => obj is Vector2 other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y);

        public static bool operator ==(Vector2 left, Vector2 right) => left.Equals(right);
        public static bool operator !=(Vector2 left, Vector2 right) => !left.Equals(right);

        public static Vector2 operator +(Vector2 left, Vector2 right) => left.Add(right);
        public static Vector2 operator *(Vector2 vector, float scalar) => vector.Multiply(scalar);
        public static Vector2 operator *(float scalar, Vector2 vector) => vector.Multiply(scalar);

        public override string ToString() => $"({X:F2}, {Y:F2})";
    }
}
