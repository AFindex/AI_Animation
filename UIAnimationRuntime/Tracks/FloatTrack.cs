using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Core;

namespace UIAnimationRuntime.Tracks
{
    /// <summary>
    /// 浮点数动画轨道
    /// 支持位置、透明度、缩放等连续值动画
    /// </summary>
    public class FloatTrack : ITrack<float>
    {
        public string Name { get; }
        public double Duration { get; private set; }
        public float DefaultValue { get; set; }

        private readonly List<Keyframe<float>> _keyframes = new();

        public FloatTrack(string name, float defaultValue = 0f)
        {
            Name = name;
            DefaultValue = defaultValue;
            Duration = 0;
        }

        public void AddKeyframe(double time, float value, EasingFunction? easing = null)
        {
            if (time < 0) throw new ArgumentException("时间不能为负", nameof(time));

            var keyframe = new Keyframe<float>(time, value, easing);
            _keyframes.Add(keyframe);
            _keyframes.Sort((a, b) => a.Time.CompareTo(b.Time));

            if (time > Duration)
                Duration = time;
        }

        public float GetValue(double time)
        {
            if (_keyframes.Count == 0)
                return DefaultValue;

            if (time <= _keyframes[0].Time)
                return _keyframes[0].Value;

            if (time >= _keyframes[^1].Time)
                return _keyframes[^1].Value;

            // 查找相邻关键帧
            for (int i = 0; i < _keyframes.Count - 1; i++)
            {
                var current = _keyframes[i];
                var next = _keyframes[i + 1];

                if (time >= current.Time && time <= next.Time)
                {
                    var progress = (time - current.Time) / (next.Time - current.Time);
                    var easing = current.Easing ?? Easing.Linear;
                    progress = easing(progress);

                    return (float)(current.Value + (next.Value - current.Value) * progress);
                }
            }

            return DefaultValue;
        }

        public IReadOnlyList<Keyframe<float>> GetKeyframes() => _keyframes;
    }
}
