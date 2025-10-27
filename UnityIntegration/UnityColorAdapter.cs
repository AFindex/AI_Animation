using UnityEngine;

namespace UIAnimationRuntime.Unity
{
    /// <summary>
    /// Unity颜色适配器
    /// 将Runtime的Color转换为Unity的Color
    /// </summary>
    public static class UnityColorAdapter
    {
        /// <summary>
        /// 将Runtime Color转换为Unity Color
        /// </summary>
        public static Color ToUnityColor(Core.Color runtimeColor)
        {
            return new Color(runtimeColor.R, runtimeColor.G, runtimeColor.B, runtimeColor.A);
        }

        /// <summary>
        /// 将Unity Color转换为Runtime Color
        /// </summary>
        public static Core.Color ToRuntimeColor(Color unityColor)
        {
            return Core.Color.FromRGBA(unityColor.r, unityColor.g, unityColor.b, unityColor.a);
        }

        /// <summary>
        /// Unity预定义颜色到Runtime颜色
        /// </summary>
        public static Core.Color FromUnityColor(ColorType type)
        {
            return type switch
            {
                ColorType.White => Core.Color.White,
                ColorType.Black => Core.Color.Black,
                ColorType.Transparent => Core.Color.Transparent,
                _ => Core.Color.White
            };
        }
    }

    /// <summary>
    /// Unity颜色类型枚举
    /// </summary>
    public enum ColorType
    {
        White,
        Black,
        Transparent
    }
}
