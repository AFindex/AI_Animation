using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Animation;

namespace UIAnimationRuntime.Runtime
{
    /// <summary>
    /// 动画引擎
    /// 全局动画管理器和控制器
    /// 支持播放多个动画实例
    /// </summary>
    public class AnimationEngine
    {
        /// <summary>
        /// 全局时间缩放因子
        /// </summary>
        public float GlobalTimeScale { get; set; } = 1.0f;

        /// <summary>
        /// 是否启用调试模式
        /// </summary>
        public bool DebugMode { get; set; } = false;

        /// <summary>
        /// 活动动画播放器列表
        /// </summary>
        private readonly List<AnimationPlayer> _activePlayers = new();

        /// <summary>
        /// 注册的动画定义
        /// </summary>
        private readonly Dictionary<string, AnimationSequence> _animations = new();

        /// <summary>
        /// 动画开始事件
        /// </summary>
        public event EventHandler<AnimationEventArgs>? AnimationStarted;

        /// <summary>
        /// 动画结束事件
        /// </summary>
        public event EventHandler<AnimationEventArgs>? AnimationEnded;

        /// <summary>
        /// 注册动画定义
        /// </summary>
        public void RegisterAnimation(AnimationSequence animation)
        {
            _animations[animation.Name] = animation;
        }

        /// <summary>
        /// 获取注册的动画
        /// </summary>
        public AnimationSequence? GetAnimation(string name)
        {
            _animations.TryGetValue(name, out var animation);
            return animation;
        }

        /// <summary>
        /// 创建并播放动画
        /// </summary>
        public AnimationPlayer Play(string animationName)
        {
            var animation = GetAnimation(animationName);
            if (animation == null)
                throw new ArgumentException($"未找到动画: {animationName}", nameof(animationName));

            var player = new AnimationPlayer();
            player.Load(animation);

            player.AnimationComplete += (sender, args) =>
            {
                if (sender is AnimationPlayer s)
                {
                    _activePlayers.Remove(s);
                }
                AnimationEnded?.Invoke(sender, new AnimationEventArgs(args.Animation));
            };

            _activePlayers.Add(player);
            player.Play();

            AnimationStarted?.Invoke(player, new AnimationEventArgs(animation));

            return player;
        }

        /// <summary>
        /// 创建动画播放器但不立即播放
        /// </summary>
        public AnimationPlayer CreatePlayer(string animationName)
        {
            var animation = GetAnimation(animationName);
            if (animation == null)
                throw new ArgumentException($"未找到动画: {animationName}", nameof(animationName));

            var player = new AnimationPlayer();
            player.Load(animation);

            player.AnimationComplete += (sender, args) =>
            {
                if (sender is AnimationPlayer s)
                {
                    _activePlayers.Remove(s);
                }
                AnimationEnded?.Invoke(sender, new AnimationEventArgs(args.Animation));
            };

            return player;
        }

        /// <summary>
        /// 停止指定动画
        /// </summary>
        public void Stop(string animationName)
        {
            var players = _activePlayers.Where(p => p.CurrentAnimation?.Name == animationName).ToList();
            foreach (var player in players)
            {
                player.Stop();
                _activePlayers.Remove(player);
            }
        }

        /// <summary>
        /// 停止所有动画
        /// </summary>
        public void StopAll()
        {
            foreach (var player in _activePlayers)
            {
                player.Stop();
            }
            _activePlayers.Clear();
        }

        /// <summary>
        /// 暂停指定动画
        /// </summary>
        public void Pause(string animationName)
        {
            foreach (var player in _activePlayers.Where(p => p.CurrentAnimation?.Name == animationName))
            {
                player.Pause();
            }
        }

        /// <summary>
        /// 恢复指定动画
        /// </summary>
        public void Resume(string animationName)
        {
            foreach (var player in _activePlayers.Where(p => p.CurrentAnimation?.Name == animationName && p.State == PlayState.Paused))
            {
                player.Play();
            }
        }

        /// <summary>
        /// 获取活动动画播放器
        /// </summary>
        public IEnumerable<AnimationPlayer> GetActivePlayers(string? animationName = null)
        {
            if (animationName == null)
                return _activePlayers.AsReadOnly();

            return _activePlayers.Where(p => p.CurrentAnimation?.Name == animationName);
        }

        /// <summary>
        /// 获取活动动画数量
        /// </summary>
        public int ActiveAnimationCount => _activePlayers.Count;

        /// <summary>
        /// 清理已完成的动画
        /// </summary>
        public void CleanupCompleted()
        {
            _activePlayers.RemoveAll(p => p.State == PlayState.Completed || p.State == PlayState.Stopped);
        }

        /// <summary>
        /// 获取所有注册的动画名称
        /// </summary>
        public IEnumerable<string> GetRegisteredAnimationNames()
        {
            return _animations.Keys.ToList();
        }

        /// <summary>
        /// 清除所有注册的动画
        /// </summary>
        public void ClearRegisteredAnimations()
        {
            _animations.Clear();
        }

        /// <summary>
        /// 全局更新时间（供游戏引擎调用）
        /// </summary>
        public void Update(double deltaTime)
        {
            deltaTime *= GlobalTimeScale;

            // 这里可以添加全局更新逻辑
            // 例如：统一的缓动时间、重力效果等

            if (DebugMode)
            {
                // 调试模式下输出信息
                Console.WriteLine($"AnimationEngine.Update: {ActiveAnimationCount} active animations");
            }
        }
    }

    /// <summary>
    /// 动画事件参数
    /// </summary>
    public class AnimationEventArgs : EventArgs
    {
        public AnimationSequence Animation { get; }

        public AnimationEventArgs(AnimationSequence animation)
        {
            Animation = animation;
        }
    }

    /// <summary>
    /// 动画引擎实例（单例）
    /// </summary>
    public static class AnimationEngineInstance
    {
        private static AnimationEngine? _instance;

        /// <summary>
        /// 获取动画引擎实例
        /// </summary>
        public static AnimationEngine Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new AnimationEngine();
                return _instance;
            }
        }

        /// <summary>
        /// 重置实例（用于测试）
        /// </summary>
        public static void Reset()
        {
            _instance = null;
        }
    }
}
