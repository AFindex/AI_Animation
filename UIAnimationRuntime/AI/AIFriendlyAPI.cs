using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Animation;
using UIAnimationRuntime.Components;
using UIAnimationRuntime.Groups;
using UIAnimationRuntime.Runtime;
using UIAnimationRuntime.Tracks;
using UIAnimationRuntime.Core;

namespace UIAnimationRuntime.AI
{
    /// <summary>
    /// AI友好的动画创建API
    /// 提供简洁的接口让AI更容易生成动画代码
    /// </summary>
    public static class AnimationFactory
    {
        /// <summary>
        /// 创建简单的移动动画
        /// </summary>
        /// <param name="name">动画名称</param>
        /// <param name="startX">起始X坐标</param>
        /// <param name="startY">起始Y坐标</param>
        /// <param name="endX">结束X坐标</param>
        /// <param name="endY">结束Y坐标</param>
        /// <param name="duration">持续时间（秒）</param>
        /// <param name="easingName">缓动函数名称</param>
        /// <returns>动画序列</returns>
        public static AnimationSequence CreateMove(
            string name,
            float startX, float startY,
            float endX, float endY,
            double duration,
            string easingName = "EaseInOutQuad")
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Position");

            var easing = GetEasingByName(easingName);
            var track = new VectorTrack("Position", new Vector2(startX, startY));

            track.AddKeyframe(0, new Vector2(startX, startY));
            track.AddKeyframe(duration, new Vector2(endX, endY), easing);

            group.AddTrack(track);
            animation.AddTrackGroup(group);

            return animation;
        }

        /// <summary>
        /// 创建缩放动画
        /// </summary>
        public static AnimationSequence CreateScale(
            string name,
            float startScaleX, float startScaleY,
            float endScaleX, float endScaleY,
            double duration,
            string easingName = "EaseInOutQuad")
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Scale");

            var easing = GetEasingByName(easingName);
            var track = new VectorTrack("Scale", new Vector2(startScaleX, startScaleY));

            track.AddKeyframe(0, new Vector2(startScaleX, startScaleY));
            track.AddKeyframe(duration, new Vector2(endScaleX, endScaleY), easing);

            group.AddTrack(track);
            animation.AddTrackGroup(group);

            return animation;
        }

        /// <summary>
        /// 创建淡入动画
        /// </summary>
        public static AnimationSequence CreateFadeIn(
            string name,
            double duration,
            string easingName = "EaseInSine")
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Fade");

            var easing = GetEasingByName(easingName);
            var track = new FloatTrack("Alpha", 0f);

            track.AddKeyframe(0, 0f);
            track.AddKeyframe(duration, 1f, easing);

            group.AddTrack(track);
            animation.AddTrackGroup(group);

            return animation;
        }

        /// <summary>
        /// 创建淡出动画
        /// </summary>
        public static AnimationSequence CreateFadeOut(
            string name,
            double duration,
            string easingName = "EaseOutSine")
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Fade");

            var easing = GetEasingByName(easingName);
            var track = new FloatTrack("Alpha", 1f);

            track.AddKeyframe(0, 1f);
            track.AddKeyframe(duration, 0f, easing);

            group.AddTrack(track);
            animation.AddTrackGroup(group);

            return animation;
        }

        /// <summary>
        /// 创建颜色变化动画
        /// </summary>
        public static AnimationSequence CreateColorChange(
            string name,
            float startR, float startG, float startB,
            float endR, float endG, float endB,
            double duration,
            string easingName = "EaseInOutQuad")
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Color");

            var easing = GetEasingByName(easingName);
            var track = new ColorTrack("Color", Color.FromRGB(startR, startG, startB));

            track.AddKeyframe(0, Color.FromRGB(startR, startG, startB));
            track.AddKeyframe(duration, Color.FromRGB(endR, endG, endB), easing);

            group.AddTrack(track);
            animation.AddTrackGroup(group);

            return animation;
        }

        /// <summary>
        /// 创建组合动画（多个属性同时变化）
        /// </summary>
        public static AnimationSequence CreateComposite(
            string name,
            Dictionary<string, object> startValues,
            Dictionary<string, object> endValues,
            double duration,
            string easingName = "EaseInOutQuad")
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Composite");

            var easing = GetEasingByName(easingName);

            foreach (var property in endValues)
            {
                var propertyName = property.Key;
                var endValue = property.Value;

                if (startValues.TryGetValue(propertyName, out var startValue))
                {
                    switch (property.Value)
                    {
                        case float:
                        case double:
                            var floatStart = Convert.ToSingle(startValue);
                            var floatEnd = Convert.ToSingle(endValue);
                            var floatTrack = new FloatTrack(propertyName, floatStart);
                            floatTrack.AddKeyframe(0, floatStart, easing);
                            floatTrack.AddKeyframe(duration, floatEnd, easing);
                            group.AddTrack(floatTrack);
                            break;

                        case Vector2:
                            var vectorStart = (Vector2)startValue;
                            var vectorEnd = (Vector2)endValue;
                            var vectorTrack = new VectorTrack(propertyName, vectorStart);
                            vectorTrack.AddKeyframe(0, vectorStart, easing);
                            vectorTrack.AddKeyframe(duration, vectorEnd, easing);
                            group.AddTrack(vectorTrack);
                            break;

                        case Color:
                            var colorStart = (Color)startValue;
                            var colorEnd = (Color)endValue;
                            var colorTrack = new ColorTrack(propertyName, colorStart);
                            colorTrack.AddKeyframe(0, colorStart, easing);
                            colorTrack.AddKeyframe(duration, colorEnd, easing);
                            group.AddTrack(colorTrack);
                            break;
                    }
                }
            }

            animation.AddTrackGroup(group);
            return animation;
        }

        /// <summary>
        /// 创建弹跳动画
        /// </summary>
        public static AnimationSequence CreateBounce(
            string name,
            float startX, float startY,
            float bounceHeight,
            double duration,
            int bounceCount = 3)
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Bounce");

            var bounceTrack = new FloatTrack("Y", startY);
            var interval = duration / bounceCount;

            for (int i = 0; i < bounceCount; i++)
            {
                double time = i * interval;
                float bounce = bounceHeight * (float)Math.Pow(0.5, i);
                float yPos = startY - bounce;

                if (i == 0)
                    bounceTrack.AddKeyframe(time, startY);
                else
                    bounceTrack.AddKeyframe(time, yPos, Easing.EaseOutBounce);
            }

            // 最终回到地面
            bounceTrack.AddKeyframe(duration, startY, Easing.EaseOutBounce);

            group.AddTrack(bounceTrack);
            animation.AddTrackGroup(group);

            return animation;
        }

        /// <summary>
        /// 创建序列动画（多个动画按顺序播放）
        /// </summary>
        public static AnimationSequence CreateSequence(
            string name,
            params (double startTime, AnimationSequence animation)[] animations)
        {
            var sequence = new AnimationSequence(name);

            foreach (var (startTime, anim) in animations)
            {
                // 这里需要实现动画的偏移逻辑
                // 暂时直接添加所有轨道组
                foreach (var group in anim.GetTrackGroups())
                {
                    // TODO: 调整轨道的时间偏移
                    sequence.AddTrackGroup(group);
                }
            }

            return sequence;
        }

        /// <summary>
        /// 创建脉冲动画（放大缩小）
        /// </summary>
        public static AnimationSequence CreatePulse(
            string name,
            float startScale,
            float peakScale,
            double duration)
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Pulse");

            var track = new VectorTrack("Scale", Vector2.One.Multiply(startScale));

            track.AddKeyframe(0, Vector2.One.Multiply(startScale));
            track.AddKeyframe(duration / 2, Vector2.One.Multiply(peakScale), Easing.EaseOutElastic);
            track.AddKeyframe(duration, Vector2.One.Multiply(startScale), Easing.EaseInElastic);

            group.AddTrack(track);
            animation.AddTrackGroup(group);

            return animation;
        }

        /// <summary>
        /// 创建波动动画（正弦波）
        /// </summary>
        public static AnimationSequence CreateWave(
            string name,
            string property,
            float amplitude,
            double duration,
            float frequency = 1.0f)
        {
            var animation = new AnimationSequence(name);
            var group = new TrackGroup("Wave");

            var track = new FloatTrack(property, 0);
            var points = 20;

            for (int i = 0; i <= points; i++)
            {
                double time = (duration / points) * i;
                float progress = (float)(time / duration);
                float value = amplitude * (float)Math.Sin(2 * Math.PI * frequency * progress);

                track.AddKeyframe(time, value);
            }

            group.AddTrack(track);
            animation.AddTrackGroup(group);

            return animation;
        }

        private static EasingFunction GetEasingByName(string name)
        {
            return name.ToLower() switch
            {
                "linear" => Easing.Linear,
                "easein" => Easing.EaseInQuad,
                "easeout" => Easing.EaseOutQuad,
                "easeinout" or "easeinoutquad" => Easing.EaseInOutQuad,
                "easeinoutcubic" => Easing.EaseInOutCubic,
                "easeoutelastic" => Easing.EaseOutElastic,
                "easeinelastic" => Easing.EaseInElastic,
                "easeoutbounce" => Easing.EaseOutBounce,
                "easeinbounce" => Easing.EaseInBounce,
                "easeinoutbounce" => Easing.EaseInOutBounce,
                "easeoutsine" => Easing.EaseOutSine,
                "easeinsine" => Easing.EaseInSine,
                "easeinoutsine" => Easing.EaseInOutSine,
                _ => Easing.EaseInOutQuad
            };
        }
    }

    /// <summary>
    /// 动画参数构建器
    /// 用于链式调用创建复杂动画
    /// </summary>
    public class AnimationBuilder
    {
        private readonly AnimationSequence _animation;
        private readonly TrackGroup _currentGroup;

        public AnimationBuilder(string name)
        {
            _animation = new AnimationSequence(name);
            _currentGroup = new TrackGroup("Main");
            _animation.AddTrackGroup(_currentGroup);
        }

        /// <summary>
        /// 添加位置动画
        /// </summary>
        public AnimationBuilder AddPosition(float startX, float startY, float endX, float endY, double duration, string easing = "EaseInOutQuad")
        {
            var easingFunc = GetEasingByName(easing);
            var track = new VectorTrack("Position", new Vector2(startX, startY));
            track.AddKeyframe(0, new Vector2(startX, startY));
            track.AddKeyframe(duration, new Vector2(endX, endY), easingFunc);
            _currentGroup.AddTrack(track);
            return this;
        }

        /// <summary>
        /// 添加缩放动画
        /// </summary>
        public AnimationBuilder AddScale(float startX, float startY, float endX, float endY, double duration, string easing = "EaseInOutQuad")
        {
            var easingFunc = GetEasingByName(easing);
            var track = new VectorTrack("Scale", new Vector2(startX, startY));
            track.AddKeyframe(0, new Vector2(startX, startY));
            track.AddKeyframe(duration, new Vector2(endX, endY), easingFunc);
            _currentGroup.AddTrack(track);
            return this;
        }

        /// <summary>
        /// 添加透明度动画
        /// </summary>
        public AnimationBuilder AddFade(float startAlpha, float endAlpha, double duration, string easing = "EaseInOutSine")
        {
            var easingFunc = GetEasingByName(easing);
            var track = new FloatTrack("Alpha", startAlpha);
            track.AddKeyframe(0, startAlpha);
            track.AddKeyframe(duration, endAlpha, easingFunc);
            _currentGroup.AddTrack(track);
            return this;
        }

        /// <summary>
        /// 构建动画序列
        /// </summary>
        public AnimationSequence Build()
        {
            return _animation;
        }

        private EasingFunction GetEasingByName(string name)
        {
            return name.ToLower() switch
            {
                "linear" => Easing.Linear,
                "easeinout" or "easeinoutquad" => Easing.EaseInOutQuad,
                "easeinoutcubic" => Easing.EaseInOutCubic,
                "easeoutelastic" => Easing.EaseOutElastic,
                "easeoutbounce" => Easing.EaseOutBounce,
                "easeinoutsine" => Easing.EaseInOutSine,
                _ => Easing.EaseInOutQuad
            };
        }
    }
}
