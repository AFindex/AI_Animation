using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Core;

namespace UIAnimationRuntime.Tracks
{
    /// <summary>
    /// 颜色动画轨道
    /// 支持RGB和Alpha通道的动画
    /// </summary>
    public class ColorTrack : ITrack<Color>
    {
        public string Name { get; }
        public double Duration { get; private set; }
        public Color DefaultValue { get; set; }

        private readonly List<Keyframe<Color>> _keyframes = new();

        public ColorTrack(string name, Color defaultValue = default)
        {
            Name = name;
            DefaultValue = defaultValue;
            Duration = 0;
        }

        public void AddKeyframe(double time, Color value, EasingFunction? easing = null)
        {
            if (time < 0) throw new ArgumentException("时间不能为负", nameof(time));

            var keyframe = new Keyframe<Color>(time, value, easing);
            _keyframes.Add(keyframe);
            _keyframes.Sort((a, b) => a.Time.CompareTo(b.Time));

            if (time > Duration)
                Duration = time;
        }

        public Color GetValue(double time)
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

                    return Color.Lerp(current.Value, next.Value, (float)progress);
                }
            }

            return DefaultValue;
        }

        public IReadOnlyList<Keyframe<Color>> GetKeyframes() => _keyframes;
    }
}
