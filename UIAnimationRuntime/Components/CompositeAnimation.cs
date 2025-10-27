using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Groups;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Tracks;

namespace UIAnimationRuntime.Components
{
    /// <summary>
    /// 复合动画组件
    /// 将多个动画组件组合成复杂的动画序列
    /// AI可以通过这个类来创建更复杂的动画效果
    /// </summary>
    public class CompositeAnimation
    {
        /// <summary>
        /// 动画组件列表
        /// </summary>
        private readonly List<AnimationComponent> _components = new();

        /// <summary>
        /// 组件的起始时间（用于控制动画的顺序）
        /// </summary>
        private readonly List<double> _startTimes = new();

        /// <summary>
        /// 动画名称
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// 总持续时间
        /// </summary>
        public double Duration { get; private set; }

        public CompositeAnimation(string name)
        {
            Name = name;
            Duration = 0;
        }

        /// <summary>
        /// 添加动画组件（立即开始）
        /// </summary>
        public void AddComponent(AnimationComponent component)
        {
            AddComponent(component, 0);
        }

        /// <summary>
        /// 添加动画组件（指定开始时间）
        /// </summary>
        public void AddComponent(AnimationComponent component, double startTime)
        {
            _components.Add(component);
            _startTimes.Add(startTime);

            // 更新总持续时间
            var endTime = startTime + component.Duration;
            if (endTime > Duration)
                Duration = endTime;
        }

        /// <summary>
        /// 添加动画组件（在当前动画结束后开始）
        /// </summary>
        public void AddComponentAfter(AnimationComponent component)
        {
            AddComponent(component, Duration);
        }

        /// <summary>
        /// 添加动画组件（在指定组件之后开始）
        /// </summary>
        public void AddComponentAfter(AnimationComponent component, AnimationComponent afterComponent)
        {
            var index = _components.IndexOf(afterComponent);
            if (index >= 0)
            {
                var startTime = _startTimes[index] + _components[index].Duration;
                AddComponent(component, startTime);
            }
            else
            {
                AddComponent(component);
            }
        }

        /// <summary>
        /// 添加动画组件（在指定组件之后开始）
        /// </summary>
        public void AddComponentAfter(AnimationComponent component, string afterComponentName)
        {
            var index = _components.FindIndex(c => c.Name == afterComponentName);
            if (index >= 0)
            {
                var startTime = _startTimes[index] + _components[index].Duration;
                AddComponent(component, startTime);
            }
            else
            {
                AddComponent(component);
            }
        }

        /// <summary>
        /// 创建并返回最终的轨道组
        /// </summary>
        public TrackGroup CreateTrackGroup()
        {
            var group = new TrackGroup($"Composite_{Name}");

            for (int i = 0; i < _components.Count; i++)
            {
                var component = _components[i];
                var startTime = _startTimes[i];
                var componentGroup = component.CreateTrackGroup();

                // 将组件的轨道添加到主轨道组中
                // 注意：这里需要调整每个轨道的时间偏移
                foreach (var track in componentGroup.GetAllTracks())
                {
                    // TODO: 这里需要实现轨道的时间偏移逻辑
                    // 暂时直接添加，实际实现中需要复制轨道并调整时间
                    group.AddTrack(track);
                }
            }

            return group;
        }

        /// <summary>
        /// 序列组合：将多个动画按顺序播放
        /// </summary>
        public static CompositeAnimation CreateSequence(string name, params AnimationComponent[] components)
        {
            var composite = new CompositeAnimation(name);
            var currentTime = 0.0;

            foreach (var component in components)
            {
                composite.AddComponent(component, currentTime);
                currentTime += component.Duration;
            }

            return composite;
        }

        /// <summary>
        /// 并行组合：多个动画同时播放
        /// </summary>
        public static CompositeAnimation CreateParallel(string name, params AnimationComponent[] components)
        {
            var composite = new CompositeAnimation(name);

            foreach (var component in components)
            {
                composite.AddComponent(component, 0);
            }

            // 设置总持续时间为最长组件的持续时间
            composite.Duration = components.Length > 0 ? components.Max(c => c.Duration) : 0;

            return composite;
        }

        /// <summary>
        /// 循环组合：将动画循环播放
        /// </summary>
        public static CompositeAnimation CreateLooping(string name, AnimationComponent component, int loopCount)
        {
            var composite = new CompositeAnimation(name);

            for (int i = 0; i < loopCount; i++)
            {
                composite.AddComponent(component, i * component.Duration);
            }

            return composite;
        }

        /// <summary>
        /// 延迟组合：先播放延迟动画，再播放主动画
        /// </summary>
        public static CompositeAnimation CreateDelayed(string name, AnimationComponent delayAnimation, AnimationComponent mainAnimation)
        {
            var composite = new CompositeAnimation(name);
            composite.AddComponent(delayAnimation, 0);
            composite.AddComponent(mainAnimation, delayAnimation.Duration);
            return composite;
        }

        /// <summary>
        /// 创建波形动画（正弦波式的缩放或位置变化）
        /// </summary>
        public static TrackGroup CreateWaveAnimation(
            string name,
            float amplitude,
            double duration,
            float frequency = 1.0f,
            EasingType easingType = EasingType.EaseInOutSine)
        {
            var group = new TrackGroup($"Wave_{name}");
            var track = new FloatTrack(name, 0);

            var points = 20; // 采样点数量
            var easing = GetEasingFunction(easingType);

            for (int i = 0; i <= points; i++)
            {
                double time = (duration / points) * i;
                float progress = (float)(time / duration);

                // 正弦波：sin(2π * frequency * t)
                float value = amplitude * (float)Math.Sin(2 * Math.PI * frequency * progress);

                // 应用缓动
                var easedProgress = easing(progress);
                float easedValue = value * (float)easedProgress;

                track.AddKeyframe(time, easedValue);
            }

            group.AddTrack(track);
            return group;
        }

        /// <summary>
        /// 创建弹跳球动画
        /// </summary>
        public static TrackGroup CreateBounceBall(
            Vector2 startPosition,
            Vector2 endPosition,
            double duration,
            int bounceCount = 3,
            float bounceHeight = 50)
        {
            var group = new TrackGroup("Bounce_Ball");
            var xTrack = new VectorTrack("Position", startPosition);
            var yTrack = new FloatTrack("Bounce", startPosition.Y);

            var bounceDuration = duration / bounceCount;

            for (int i = 0; i <= bounceCount; i++)
            {
                double time = i * bounceDuration;
                float progress = (float)(time / duration);

                // X轴线性移动
                var xPos = startPosition.X + (endPosition.X - startPosition.X) * progress;
                xTrack.AddKeyframe(time, new Vector2(xPos, startPosition.Y));

                // Y轴弹跳
                if (i == bounceCount)
                {
                    yTrack.AddKeyframe(time, endPosition.Y);
                }
                else
                {
                    // 弹跳高度逐渐降低
                    var currentBounceHeight = bounceHeight * Math.Pow(0.5, i);
                    var yPos = startPosition.Y - (float)currentBounceHeight;
                    yTrack.AddKeyframe(time, yPos, Easing.EaseOutBounce);
                }
            }

            group.AddTrack(xTrack);
            group.AddTrack(yTrack);
            return group;
        }

        /// <summary>
        /// 创建打字机效果（文本逐字显示）
        /// </summary>
        public static TrackGroup CreateTypewriter(string text, double duration, float defaultAlpha = 1.0f)
        {
            var group = new TrackGroup("Typewriter");
            var alphaTrack = new FloatTrack("Alpha", 0);
            var visibilityTrack = new FloatTrack("Visibility", 0);

            var charDuration = duration / text.Length;
            float currentAlpha = 0;

            for (int i = 0; i < text.Length; i++)
            {
                currentAlpha = Math.Min(1.0f, currentAlpha + 1.0f / text.Length);
                double time = i * charDuration;

                alphaTrack.AddKeyframe(time, currentAlpha);
                visibilityTrack.AddKeyframe(time, i + 1);
            }

            // 确保最后一个字符完全显示
            alphaTrack.AddKeyframe(duration, defaultAlpha);
            visibilityTrack.AddKeyframe(duration, text.Length);

            group.AddTrack(alphaTrack);
            group.AddTrack(visibilityTrack);
            return group;
        }

        private static EasingFunction GetEasingFunction(EasingType type)
        {
            return type switch
            {
                EasingType.Linear => Easing.Linear,
                EasingType.EaseInOutQuad => Easing.EaseInOutQuad,
                EasingType.EaseInOutSine => Easing.EaseInOutSine,
                EasingType.EaseInOutCubic => Easing.EaseInOutCubic,
                EasingType.EaseOutElastic => Easing.EaseOutElastic,
                EasingType.EaseOutBounce => Easing.EaseOutBounce,
                _ => Easing.Linear
            };
        }

        public override string ToString() => $"Composite: {Name} ({_components.Count} components, {Duration:F2}s)";
    }

    /// <summary>
    /// 缓动类型枚举
    /// </summary>
    public enum EasingType
    {
        Linear,
        EaseInOutQuad,
        EaseInOutSine,
        EaseInOutCubic,
        EaseOutElastic,
        EaseOutBounce
    }
}
