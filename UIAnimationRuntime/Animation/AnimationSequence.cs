using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Groups;

namespace UIAnimationRuntime.Animation
{
    /// <summary>
    /// 动画序列
    /// 包含多个轨道组的完整动画定义
    /// AI可以通过这个类来创建和组合复杂的动画
    /// </summary>
    public class AnimationSequence
    {
        /// <summary>
        /// 序列名称
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// 描述信息（供AI使用）
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 总持续时间
        /// </summary>
        public double Duration { get; private set; }

        /// <summary>
        /// 是否循环播放
        /// </summary>
        public bool IsLooping { get; set; } = false;

        /// <summary>
        /// 播放速度（1.0为正常速度）
        /// </summary>
        public float PlaybackSpeed { get; set; } = 1.0f;

        /// <summary>
        /// 是否反向播放
        /// </summary>
        public bool IsReversed { get; set; } = false;

        private readonly List<TrackGroup> _trackGroups = new();
        private readonly Dictionary<string, object> _metadata = new();

        public AnimationSequence(string name)
        {
            Name = name;
            Duration = 0;
        }

        /// <summary>
        /// 添加轨道组
        /// </summary>
        public void AddTrackGroup(TrackGroup group)
        {
            _trackGroups.Add(group);
            UpdateDuration();
        }

        /// <summary>
        /// 移除轨道组
        /// </summary>
        public bool RemoveTrackGroup(TrackGroup group)
        {
            var result = _trackGroups.Remove(group);
            if (result) UpdateDuration();
            return result;
        }

        /// <summary>
        /// 根据名称获取轨道组
        /// </summary>
        public TrackGroup? GetTrackGroup(string groupName)
        {
            return _trackGroups.FirstOrDefault(g => g.Name == groupName);
        }

        /// <summary>
        /// 获取所有轨道组
        /// </summary>
        public IReadOnlyList<TrackGroup> GetTrackGroups() => _trackGroups;

        /// <summary>
        /// 清空所有轨道组
        /// </summary>
        public void Clear()
        {
            _trackGroups.Clear();
            Duration = 0;
        }

        /// <summary>
        /// 在指定时间获取所有轨道组的值
        /// </summary>
        public Dictionary<string, Dictionary<string, object>> GetValues(double time)
        {
            var result = new Dictionary<string, Dictionary<string, object>>();

            foreach (var group in _trackGroups)
            {
                result[group.Name] = group.GetValues(time);
            }

            return result;
        }

        /// <summary>
        /// 合并另一个动画序列
        /// </summary>
        public void Merge(AnimationSequence other)
        {
            foreach (var group in other.GetTrackGroups())
            {
                AddTrackGroup(group);
            }
        }

        /// <summary>
        /// 复制动画序列
        /// </summary>
        public AnimationSequence Clone(string? newName = null)
        {
            var clone = new AnimationSequence(newName ?? $"{Name}_Clone");
            clone.Description = Description;
            clone.IsLooping = IsLooping;
            clone.PlaybackSpeed = PlaybackSpeed;
            clone.IsReversed = IsReversed;

            // 复制元数据
            foreach (var kvp in _metadata)
            {
                clone.AddMetadata(kvp.Key, kvp.Value);
            }

            foreach (var group in _trackGroups)
            {
                clone.AddTrackGroup(group.Clone());
            }

            return clone;
        }

        /// <summary>
        /// 添加元数据
        /// </summary>
        public void AddMetadata(string key, object value)
        {
            _metadata[key] = value;
        }

        /// <summary>
        /// 获取元数据
        /// </summary>
        public T? GetMetadata<T>(string key)
        {
            if (_metadata.TryGetValue(key, out var value) && value is T typedValue)
                return typedValue;
            return default;
        }

        private void UpdateDuration()
        {
            Duration = _trackGroups.Count > 0 ? _trackGroups.Max(g => g.Duration) : 0;
        }

        public override string ToString() => $"Animation: {Name} ({_trackGroups.Count} groups, {Duration:F2}s)";
    }
}
