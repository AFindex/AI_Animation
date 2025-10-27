using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Core;

namespace UIAnimationRuntime.Tracks
{
    /// <summary>
    /// Vector2动画轨道
    /// 用于位置、缩放等二维向量动画
    /// </summary>
    public class VectorTrack : ITrack<Vector2>
    {
        public string Name { get; }
        public double Duration { get; private set; }
        public Vector2 DefaultValue { get; set; }

        private readonly List<Keyframe<Vector2>> _keyframes = new();

        public VectorTrack(string name, Vector2 defaultValue = default)
        {
            Name = name;
            DefaultValue = defaultValue;
            Duration = 0;
        }

        public void AddKeyframe(double time, Vector2 value, EasingFunction? easing = null)
        {
            if (time < 0) throw new ArgumentException("时间不能为负", nameof(time));

            var keyframe = new Keyframe<Vector2>(time, value, easing);
            _keyframes.Add(keyframe);
            _keyframes.Sort((a, b) => a.Time.CompareTo(b.Time));

            if (time > Duration)
                Duration = time;
        }

        public Vector2 GetValue(double time)
        {
            if (_keyframes.Count == 0)
                return DefaultValue;

            if (time <= _keyframes[0].Time)
                return _keyframes[0].Value;

            if (time >= _keyframes[^1].Time)
                return _keyframes[^1].Value;

            for (int i = 0; i < _keyframes.Count - 1; i++)
            {
                var current = _keyframes[i];
                var next = _keyframes[i + 1];

                if (time >= current.Time && time <= next.Time)
                {
                    var progress = (time - current.Time) / (next.Time - current.Time);
                    var easing = current.Easing ?? Easing.Linear;
                    progress = easing(progress);

                    return new Vector2(
                        (float)(current.Value.X + (next.Value.X - current.Value.X) * progress),
                        (float)(current.Value.Y + (next.Value.Y - current.Value.Y) * progress)
                    );
                }
            }

            return DefaultValue;
        }

        public IReadOnlyList<Keyframe<Vector2>> GetKeyframes() => _keyframes;
    }
}
