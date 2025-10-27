using UnityEngine;

namespace UIAnimationRuntime.Unity
{
    /// <summary>
    /// Unity向量适配器
    /// 将Runtime的Vector2转换为Unity的Vector3
    /// </summary>
    public static class UnityVectorAdapter
    {
        /// <summary>
        /// 将Runtime Vector2转换为Unity Vector3
        /// </summary>
        public static Vector3 ToVector3(Core.Vector2 vector2, float z = 0)
        {
            return new Vector3(vector2.X, vector2.Y, z);
        }

        /// <summary>
        /// 将Unity Vector3转换为Runtime Vector2
        /// </summary>
        public static Core.Vector2 ToRuntimeVector2(Vector3 vector3)
        {
            return new Core.Vector2(vector3.x, vector3.y);
        }

        /// <summary>
        /// 将Unity Vector2转换为Runtime Vector2
        /// </summary>
        public static Core.Vector2 ToRuntimeVector2(Vector2 vector2)
        {
            return new Core.Vector2(vector2.x, vector2.y);
        }
    }
}
