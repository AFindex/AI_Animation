using System;
using System.Collections.Generic;
using UIAnimationRuntime.Core;

namespace UIAnimationRuntime.Tracks
{
    /// <summary>
    /// 非泛型轨道基接口
    /// </summary>
    public interface ITrack
    {
        string Name { get; }
        double Duration { get; }
    }

    /// <summary>
    /// 轨道接口 - 定义时间序列上的动画行为
    /// </summary>
    /// <typeparam name="T">动画值的类型</typeparam>
    public interface ITrack<T> : ITrack
    {
        /// <summary>
        /// 轨道名称，用于AI识别和组合
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 持续时间（秒）
        /// </summary>
        double Duration { get; }

        /// <summary>
        /// 添加关键帧
        /// </summary>
        /// <param name="time">时间点（秒）</param>
        /// <param name="value">值</param>
        /// <param name="easing">缓动函数</param>
        void AddKeyframe(double time, T value, EasingFunction? easing = null);

        /// <summary>
        /// 在指定时间获取插值后的值
        /// </summary>
        /// <param name="time">时间点</param>
        /// <returns>插值后的值</returns>
        T GetValue(double time);

        /// <summary>
        /// 获取所有关键帧
        /// </summary>
        IReadOnlyList<Keyframe<T>> GetKeyframes();

        /// <summary>
        /// 设置默认值（用于时间0之前的值）
        /// </summary>
        T DefaultValue { get; set; }
    }

    /// <summary>
    /// 关键帧结构
    /// </summary>
    /// <typeparam name="T">值类型</typeparam>
    public record Keyframe<T>(double Time, T Value, EasingFunction? Easing);

    /// <summary>
    /// 缓动函数类型
    /// </summary>
    public delegate double EasingFunction(double t);
}
