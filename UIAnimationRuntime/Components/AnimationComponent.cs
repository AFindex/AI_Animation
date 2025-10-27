using System;
using System.Collections.Generic;
using UIAnimationRuntime.Tracks;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Groups;

namespace UIAnimationRuntime.Components
{
    /// <summary>
    /// 动画组件基类
    /// 提供高级API让AI更容易创建动画
    /// </summary>
    public abstract class AnimationComponent
    {
        /// <summary>
        /// 组件名称
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// 持续时间
        /// </summary>
        public abstract double Duration { get; }

        /// <summary>
        /// 创建轨道组
        /// </summary>
        public abstract TrackGroup CreateTrackGroup();
    }

    /// <summary>
    /// 位置动画组件
    /// 创建从起点到终点的位置动画
    /// </summary>
    public class PositionAnimation : AnimationComponent
    {
        public override string Name => "Position";
        public override double Duration { get; }

        private readonly Vector2 _startPosition;
        private readonly Vector2 _endPosition;
        private readonly EasingFunction _easing;
        private readonly double _duration;

        public PositionAnimation(Vector2 startPosition, Vector2 endPosition, double duration, EasingFunction? easing = null)
        {
            _startPosition = startPosition;
            _endPosition = endPosition;
            _duration = duration;
            _easing = easing ?? Easing.EaseInOutQuad;
            Duration = duration;
        }

        public override TrackGroup CreateTrackGroup()
        {
            var group = new TrackGroup("Position_Animation");
            var track = new VectorTrack("Position", _startPosition);

            track.AddKeyframe(0, _startPosition);
            track.AddKeyframe(_duration, _endPosition, _easing);

            group.AddTrack(track);
            return group;
        }

        /// <summary>
        /// 创建弹跳位置动画
        /// </summary>
        public static PositionAnimation CreateBounce(Vector2 start, Vector2 end, double duration)
        {
            return new PositionAnimation(start, end, duration, Easing.EaseOutBounce);
        }

        /// <summary>
        /// 创建弹性位置动画
        /// </summary>
        public static PositionAnimation CreateElastic(Vector2 start, Vector2 end, double duration)
        {
            return new PositionAnimation(start, end, duration, Easing.EaseOutElastic);
        }

        /// <summary>
        /// 创建弹性回退动画（先过冲再回到目标）
        /// </summary>
        public static PositionAnimation CreateBack(Vector2 start, Vector2 end, double duration)
        {
            // 这里可以自定义一个Back缓动
            return new PositionAnimation(start, end, duration, Easing.EaseOutQuad);
        }
    }

    /// <summary>
    /// 缩放动画组件
    /// </summary>
    public class ScaleAnimation : AnimationComponent
    {
        public override string Name => "Scale";
        public override double Duration { get; }

        private readonly Vector2 _startScale;
        private readonly Vector2 _endScale;
        private readonly EasingFunction _easing;
        private readonly double _duration;

        public ScaleAnimation(Vector2 startScale, Vector2 endScale, double duration, EasingFunction? easing = null)
        {
            _startScale = startScale;
            _endScale = endScale;
            _duration = duration;
            _easing = easing ?? Easing.EaseInOutQuad;
            Duration = duration;
        }

        public override TrackGroup CreateTrackGroup()
        {
            var group = new TrackGroup("Scale_Animation");
            var track = new VectorTrack("Scale", _startScale);

            track.AddKeyframe(0, _startScale);
            track.AddKeyframe(_duration, _endScale, _easing);

            group.AddTrack(track);
            return group;
        }

        /// <summary>
        /// 创建脉冲缩放动画（放大到目标然后回到1倍）
        /// </summary>
        public static ScaleAnimation CreatePulse(Vector2 startScale, Vector2 endScale, double duration, EasingFunction? easing = null)
        {
            var group = new TrackGroup("Scale_Pulse");
            var track = new VectorTrack("Scale", startScale);

            // 脉冲动画：0 -> start, start -> end, end -> start
            track.AddKeyframe(0, startScale);
            track.AddKeyframe(duration / 2, endScale, easing ?? Easing.EaseOutElastic);
            track.AddKeyframe(duration, startScale, easing ?? Easing.EaseInElastic);

            return new ScaleAnimation(startScale, startScale, duration, null)
            {
                _customGroup = group
            };
        }

        private TrackGroup? _customGroup;
    }

    /// <summary>
    /// 透明度动画组件
    /// </summary>
    public class FadeAnimation : AnimationComponent
    {
        public override string Name => "Fade";
        public override double Duration { get; }

        private readonly float _startAlpha;
        private readonly float _endAlpha;
        private readonly EasingFunction _easing;
        private readonly double _duration;

        public FadeAnimation(float startAlpha, float endAlpha, double duration, EasingFunction? easing = null)
        {
            _startAlpha = startAlpha;
            _endAlpha = endAlpha;
            _duration = duration;
            _easing = easing ?? Easing.EaseInOutQuad;
            Duration = duration;
        }

        public override TrackGroup CreateTrackGroup()
        {
            var group = new TrackGroup("Fade_Animation");
            var track = new FloatTrack("Alpha", _startAlpha);

            track.AddKeyframe(0, _startAlpha);
            track.AddKeyframe(_duration, _endAlpha, _easing);

            group.AddTrack(track);
            return group;
        }

        /// <summary>
        /// 创建淡入动画
        /// </summary>
        public static FadeAnimation CreateFadeIn(double duration, EasingFunction? easing = null)
        {
            return new FadeAnimation(0, 1, duration, easing ?? Easing.EaseInSine);
        }

        /// <summary>
        /// 创建淡出动画
        /// </summary>
        public static FadeAnimation CreateFadeOut(double duration, EasingFunction? easing = null)
        {
            return new FadeAnimation(1, 0, duration, easing ?? Easing.EaseOutSine);
        }
    }

    /// <summary>
    /// 颜色动画组件
    /// </summary>
    public class ColorAnimation : AnimationComponent
    {
        public override string Name => "Color";
        public override double Duration { get; }

        private readonly Color _startColor;
        private readonly Color _endColor;
        private readonly EasingFunction _easing;
        private readonly double _duration;

        public ColorAnimation(Color startColor, Color endColor, double duration, EasingFunction? easing = null)
        {
            _startColor = startColor;
            _endColor = endColor;
            _duration = duration;
            _easing = easing ?? Easing.EaseInOutQuad;
            Duration = duration;
        }

        public override TrackGroup CreateTrackGroup()
        {
            var group = new TrackGroup("Color_Animation");
            var track = new ColorTrack("Color", _startColor);

            track.AddKeyframe(0, _startColor);
            track.AddKeyframe(_duration, _endColor, _easing);

            group.AddTrack(track);
            return group;
        }

        /// <summary>
        /// 创建闪烁动画（两种颜色之间切换）
        /// </summary>
        public static TrackGroup CreateBlink(Color color1, Color color2, double duration, int blinkCount, EasingFunction? easing = null)
        {
            var group = new TrackGroup("Color_Blink");
            var track = new ColorTrack("Color", color1);

            double interval = duration / (blinkCount * 2);
            track.AddKeyframe(0, color1);

            for (int i = 1; i < blinkCount * 2; i++)
            {
                var color = i % 2 == 0 ? color1 : color2;
                track.AddKeyframe(interval * i, color, easing);
            }

            track.AddKeyframe(duration, color1);
            group.AddTrack(track);
            return group;
        }
    }

    /// <summary>
    /// 旋转动画组件
    /// </summary>
    public class RotationAnimation : AnimationComponent
    {
        public override string Name => "Rotation";
        public override double Duration { get; }

        private readonly float _startRotation;
        private readonly float _endRotation;
        private readonly EasingFunction _easing;
        private readonly double _duration;

        public RotationAnimation(float startRotation, float endRotation, double duration, EasingFunction? easing = null)
        {
            _startRotation = startRotation;
            _endRotation = endRotation;
            _duration = duration;
            _easing = easing ?? Easing.Linear;
            Duration = duration;
        }

        public override TrackGroup CreateTrackGroup()
        {
            var group = new TrackGroup("Rotation_Animation");
            var track = new FloatTrack("Rotation", _startRotation);

            track.AddKeyframe(0, _startRotation);
            track.AddKeyframe(_duration, _endRotation, _easing);

            group.AddTrack(track);
            return group;
        }

        /// <summary>
        /// 创建连续旋转动画
        /// </summary>
        public static RotationAnimation CreateSpin(float startRotation, float endRotation, double duration)
        {
            return new RotationAnimation(startRotation, endRotation, duration, Easing.Linear);
        }
    }
}
