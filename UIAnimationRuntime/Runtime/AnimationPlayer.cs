using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using UIAnimationRuntime.Animation;
using UIAnimationRuntime.Groups;

namespace UIAnimationRuntime.Runtime
{
    /// <summary>
    /// 动画播放器
    /// 负责控制动画的播放、暂停、停止等操作
    /// </summary>
    public class AnimationPlayer
    {
        /// <summary>
        /// 当前播放的动画序列
        /// </summary>
        public AnimationSequence? CurrentAnimation { get; private set; }

        /// <summary>
        /// 播放状态
        /// </summary>
        public PlayState State { get; private set; }

        /// <summary>
        /// 当前播放时间（秒）
        /// </summary>
        public double CurrentTime { get; private set; }

        /// <summary>
        /// 播放速度倍数
        /// </summary>
        public float Speed { get; set; } = 1.0f;

        /// <summary>
        /// 是否循环播放
        /// </summary>
        public bool IsLooping { get; set; } = false;

        /// <summary>
        /// 播放完成回调
        /// </summary>
        public event EventHandler<AnimationCompleteEventArgs>? AnimationComplete;

        /// <summary>
        /// 关键帧回调
        /// </summary>
        public event EventHandler<KeyframeEventArgs>? KeyframeReached;

        private readonly Stopwatch _stopwatch = new();
        private readonly List<Action<Dictionary<string, Dictionary<string, object>>>> _valueChangedHandlers = new();
        private Dictionary<string, double> _lastKeyframeTimes = new();

        public AnimationPlayer()
        {
            State = PlayState.Stopped;
        }

        /// <summary>
        /// 加载动画序列
        /// </summary>
        public void Load(AnimationSequence animation)
        {
            Stop();
            CurrentAnimation = animation;
            CurrentTime = 0;
            Speed = animation.PlaybackSpeed;
            IsLooping = animation.IsLooping;
            _lastKeyframeTimes.Clear();
        }

        /// <summary>
        /// 开始播放
        /// </summary>
        public void Play()
        {
            if (CurrentAnimation == null)
                throw new InvalidOperationException("没有加载动画");

            if (State == PlayState.Playing)
                return;

            State = PlayState.Playing;
            _stopwatch.Restart();

            // 开始更新循环
            BeginUpdateLoop();
        }

        /// <summary>
        /// 暂停播放
        /// </summary>
        public void Pause()
        {
            if (State != PlayState.Playing)
                return;

            State = PlayState.Paused;
            _stopwatch.Stop();
        }

        /// <summary>
        /// 停止播放
        /// </summary>
        public void Stop()
        {
            State = PlayState.Stopped;
            _stopwatch.Stop();
            CurrentTime = 0;
        }

        /// <summary>
        /// 跳转到指定时间
        /// </summary>
        public void Seek(double time)
        {
            if (CurrentAnimation == null)
                return;

            CurrentTime = Math.Max(0, Math.Min(time, CurrentAnimation.Duration));
            UpdateValues();
        }

        /// <summary>
        /// 注册值变化回调
        /// </summary>
        public void RegisterValueChangedHandler(Action<Dictionary<string, Dictionary<string, object>>> handler)
        {
            _valueChangedHandlers.Add(handler);
        }

        /// <summary>
        /// 注销值变化回调
        /// </summary>
        public void UnregisterValueChangedHandler(Action<Dictionary<string, Dictionary<string, object>>> handler)
        {
            _valueChangedHandlers.Remove(handler);
        }

        private void BeginUpdateLoop()
        {
            // 在实际应用中，这里应该集成到游戏引擎或GUI框架的更新循环中
            // 这里提供一个模拟的更新循环
            Task.Run(async () =>
            {
                while (State == PlayState.Playing && CurrentAnimation != null)
                {
                    Update();
                    await Task.Delay(16); // ~60 FPS
                }
            });
        }

        private void Update()
        {
            if (CurrentAnimation == null || State != PlayState.Playing)
                return;

            // 更新时间
            var deltaTime = _stopwatch.Elapsed.TotalSeconds * Speed;
            _stopwatch.Restart();

            CurrentTime += deltaTime;

            // 处理循环
            if (CurrentTime >= CurrentAnimation.Duration)
            {
                if (IsLooping)
                {
                    CurrentTime = 0;
                    _lastKeyframeTimes.Clear();
                }
                else
                {
                    CurrentTime = CurrentAnimation.Duration;
                    State = PlayState.Completed;
                    AnimationComplete?.Invoke(this, new AnimationCompleteEventArgs(CurrentAnimation));
                    return;
                }
            }

            UpdateValues();
            CheckKeyframeEvents();
        }

        private void UpdateValues()
        {
            if (CurrentAnimation == null)
                return;

            var values = CurrentAnimation.GetValues(CurrentTime);

            // 触发值变化事件
            foreach (var handler in _valueChangedHandlers)
            {
                handler(values);
            }
        }

        private void CheckKeyframeEvents()
        {
            // 这里可以实现关键帧到达的检测逻辑
            // 用于触发特定的回调事件
        }

        public override string ToString()
        {
            return $"AnimationPlayer: {State}, Time: {CurrentTime:F2}s";
        }
    }

    /// <summary>
    /// 播放状态枚举
    /// </summary>
    public enum PlayState
    {
        Stopped,
        Playing,
        Paused,
        Completed
    }

    /// <summary>
    /// 动画完成事件参数
    /// </summary>
    public class AnimationCompleteEventArgs : EventArgs
    {
        public AnimationSequence Animation { get; }

        public AnimationCompleteEventArgs(AnimationSequence animation)
        {
            Animation = animation;
        }
    }

    /// <summary>
    /// 关键帧事件参数
    /// </summary>
    public class KeyframeEventArgs : EventArgs
    {
        public string TrackName { get; }
        public double Time { get; }
        public object Value { get; }

        public KeyframeEventArgs(string trackName, double time, object value)
        {
            TrackName = trackName;
            Time = time;
            Value = value;
        }
    }
}
