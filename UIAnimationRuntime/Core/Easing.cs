using System;
using UIAnimationRuntime.Tracks;

namespace UIAnimationRuntime.Core
{
    /// <summary>
    /// 缓动函数集合
    /// 提供各种常用缓动算法，用于AI生成更自然的动画
    /// </summary>
    public static class Easing
    {
        /// <summary>
        /// 线性插值（无缓动）
        /// </summary>
        public static double Linear(double t) => t;

        /// <summary>
        /// 二次缓入
        /// </summary>
        public static double EaseInQuad(double t) => t * t;

        /// <summary>
        /// 二次缓出
        /// </summary>
        public static double EaseOutQuad(double t) => t * (2 - t);

        /// <summary>
        /// 二次缓入缓出
        /// </summary>
        public static double EaseInOutQuad(double t) =>
            t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t;

        /// <summary>
        /// 三次缓入
        /// </summary>
        public static double EaseInCubic(double t) => t * t * t;

        /// <summary>
        /// 三次缓出
        /// </summary>
        public static double EaseOutCubic(double t)
        {
            t--;
            return t * t * t + 1;
        }

        /// <summary>
        /// 三次缓入缓出
        /// </summary>
        public static double EaseInOutCubic(double t) =>
            t < 0.5 ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1;

        /// <summary>
        /// 弹性缓出（带反弹效果）
        /// </summary>
        public static double EaseOutElastic(double t)
        {
            if (t == 0) return 0;
            if (t == 1) return 1;
            return Math.Pow(2, -10 * t) * Math.Sin((t * 10 - 0.75) * (2 * Math.PI / 3)) + 1;
        }

        /// <summary>
        /// 弹性缓入
        /// </summary>
        public static double EaseInElastic(double t)
        {
            if (t == 0) return 0;
            if (t == 1) return 1;
            return -Math.Pow(2, 10 * (t - 1)) * Math.Sin((t * 10 - 10.75) * (2 * Math.PI / 3));
        }

        /// <summary>
        /// 回弹缓出
        /// </summary>
        public static double EaseOutBounce(double t)
        {
            const double n1 = 7.5625;
            const double d1 = 2.75;

            if (t < 1 / d1)
                return n1 * t * t;
            else if (t < 2 / d1)
                return n1 * (t -= 1.5 / d1) * t + 0.75;
            else if (t < 2.5 / d1)
                return n1 * (t -= 2.25 / d1) * t + 0.9375;
            else
                return n1 * (t -= 2.625 / d1) * t + 0.984375;
        }

        /// <summary>
        /// 回弹缓入
        /// </summary>
        public static double EaseInBounce(double t) => 1 - EaseOutBounce(1 - t);

        /// <summary>
        /// 回弹缓入缓出
        /// </summary>
        public static double EaseInOutBounce(double t) =>
            t < 0.5 ? (1 - EaseOutBounce(1 - 2 * t)) / 2 : (1 + EaseOutBounce(2 * t - 1)) / 2;

        /// <summary>
        /// 指数缓出
        /// </summary>
        public static double EaseOutExpo(double t) =>
            t == 1 ? 1 : 1 - Math.Pow(2, -10 * t);

        /// <summary>
        /// 指数缓入
        /// </summary>
        public static double EaseInExpo(double t) =>
            t == 0 ? 0 : Math.Pow(2, 10 * (t - 1));

        /// <summary>
        /// 正弦缓入
        /// </summary>
        public static double EaseInSine(double t) =>
            1 - Math.Cos((t * Math.PI) / 2);

        /// <summary>
        /// 正弦缓出
        /// </summary>
        public static double EaseOutSine(double t) =>
            Math.Sin((t * Math.PI) / 2);

        /// <summary>
        /// 正弦缓入缓出（最自然的缓动）
        /// </summary>
        public static double EaseInOutSine(double t) =>
            -(Math.Cos(Math.PI * t) - 1) / 2;

        /// <summary>
        /// 创建自定义缓动（贝塞尔曲线）
        /// </summary>
        public static EasingFunction CreateBezier(double x1, double y1, double x2, double y2)
        {
            // 简化的贝塞尔曲线实现
            return t =>
            {
                // 这里使用简化的实现，实际项目中可能需要更精确的贝塞尔计算
                return t; // 默认返回线性
            };
        }

        /// <summary>
        /// 反转缓动函数
        /// </summary>
        public static EasingFunction Invert(EasingFunction easing)
        {
            return t => 1 - easing(1 - t);
        }

        /// <summary>
        /// 组合多个缓动函数
        /// </summary>
        public static EasingFunction Combine(params EasingFunction[] easings)
        {
            return t =>
            {
                double total = 0;
                foreach (var easing in easings)
                    total += easing(t);
                return total / easings.Length;
            };
        }
    }
}
