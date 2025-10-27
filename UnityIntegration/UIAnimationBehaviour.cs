using System.Collections.Generic;
using UnityEngine;
using UIAnimationRuntime.Runtime;
using UIAnimationRuntime.Animation;

namespace UIAnimationRuntime.Unity
{
    /// <summary>
    /// UI动画行为组件
    /// 附加到GameObject上用于播放动画
    /// </summary>
    [RequireComponent(typeof(Transform))]
    public class UIAnimationBehaviour : MonoBehaviour
    {
        /// <summary>
        /// 动画播放器
        /// </summary>
        private AnimationPlayer _player = new AnimationPlayer();

        /// <summary>
        /// 动画名称
        /// </summary>
        [SerializeField]
        private string animationName = "";

        /// <summary>
        /// 是否自动播放
        /// </summary>
        [SerializeField]
        private bool autoPlay = false;

        /// <summary>
        /// 是否循环播放
        /// </summary>
        [SerializeField]
        private bool loop = false;

        /// <summary>
        /// 播放速度
        /// </summary>
        [SerializeField]
        private float speed = 1.0f;

        /// <summary>
        /// 动画开始时调用
        /// </summary>
        private void Start()
        {
            if (autoPlay && !string.IsNullOrEmpty(animationName))
            {
                Play();
            }
        }

        /// <summary>
        /// 每帧更新
        /// </summary>
        private void Update()
        {
            // 处理动画播放逻辑
            // 这里需要集成Unity的Update循环
        }

        /// <summary>
        /// 播放动画
        /// </summary>
        public void Play()
        {
            if (string.IsNullOrEmpty(animationName))
            {
                Debug.LogWarning("未指定动画名称");
                return;
            }

            var animation = AnimationEngineInstance.Instance.GetAnimation(animationName);
            if (animation == null)
            {
                Debug.LogWarning($"未找到动画: {animationName}");
                return;
            }

            _player.Load(animation);
            _player.IsLooping = loop;
            _player.Speed = speed;

            _player.RegisterValueChangedHandler(ApplyValues);
            _player.Play();
        }

        /// <summary>
        /// 暂停动画
        /// </summary>
        public void Pause()
        {
            _player.Pause();
        }

        /// <summary>
        /// 停止动画
        /// </summary>
        public void Stop()
        {
            _player.Stop();
            _player.UnregisterValueChangedHandler(ApplyValues);
        }

        /// <summary>
        /// 设置动画
        /// </summary>
        public void SetAnimation(string name)
        {
            animationName = name;
        }

        /// <summary>
        /// 应用动画值到Transform
        /// </summary>
        private void ApplyValues(Dictionary<string, Dictionary<string, object>> values)
        {
            foreach (var group in values)
            {
                foreach (var property in group.Value)
                {
                    switch (property.Key)
                    {
                        case "Position":
                            if (property.Value is Core.Vector2 position)
                            {
                                var vector3 = UnityVectorAdapter.ToVector3(position);
                                transform.position = new Vector3(vector3.x, vector3.y, transform.position.z);
                            }
                            break;

                        case "Scale":
                            if (property.Value is Core.Vector2 scale)
                            {
                                transform.localScale = new Vector3(scale.X, scale.Y, 1);
                            }
                            break;

                        case "Rotation":
                            if (property.Value is float rotation)
                            {
                                transform.rotation = Quaternion.Euler(0, 0, rotation);
                            }
                            break;

                        case "Alpha":
                            // Alpha通常用于UI元素的颜色，这里需要额外的组件来处理
                            break;

                        case "Color":
                            if (property.Value is Core.Color color)
                            {
                                // 如果GameObject有Renderer组件，可以应用颜色
                                var renderer = GetComponent<Renderer>();
                                if (renderer != null)
                                {
                                    var mat = renderer.material;
                                    mat.color = UnityColorAdapter.ToUnityColor(color);
                                }
                            }
                            break;
                    }
                }
            }
        }
    }
}
