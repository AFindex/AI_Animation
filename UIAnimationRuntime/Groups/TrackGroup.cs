using System;
using System.Collections.Generic;
using System.Linq;
using UIAnimationRuntime.Tracks;
using UIAnimationRuntime.Core;

namespace UIAnimationRuntime.Groups
{
    /// <summary>
    /// 轨道组
    /// 将多个轨道组合在一起，形成完整的动画序列
    /// AI可以通过操作这个组来生成复合动画
    /// </summary>
    public class TrackGroup
    {
        /// <summary>
        /// 组名称
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// 总持续时间（所有轨道的最大持续时间）
        /// </summary>
        public double Duration { get; private set; }

        /// <summary>
        /// 是否循环播放
        /// </summary>
        public bool IsLooping { get; set; } = false;

        /// <summary>
        /// 是否启用延迟播放
        /// </summary>
        public double Delay { get; set; } = 0;

        private readonly List<ITrack> _tracks = new();

        public TrackGroup(string name)
        {
            Name = name;
            Duration = 0;
        }

        /// <summary>
        /// 添加轨道到组中
        /// </summary>
        public void AddTrack(ITrack track)
        {
            _tracks.Add(track);
            UpdateDuration();
        }

        /// <summary>
        /// 移除指定轨道
        /// </summary>
        public bool RemoveTrack(ITrack track)
        {
            var result = _tracks.Remove(track);
            if (result) UpdateDuration();
            return result;
        }

        /// <summary>
        /// 移除指定名称的轨道
        /// </summary>
        public bool RemoveTrack(string trackName)
        {
            var track = _tracks.FirstOrDefault(t => t.Name == trackName);
            if (track != null)
                return RemoveTrack(track);
            return false;
        }

        /// <summary>
        /// 根据名称获取轨道（非泛型）
        /// </summary>
        public ITrack? GetTrack(string trackName)
        {
            return _tracks.FirstOrDefault(t => t.Name == trackName);
        }

        /// <summary>
        /// 根据名称获取轨道
        /// </summary>
        public T? GetTrack<T>(string trackName) where T : class, ITrack
        {
            return _tracks.FirstOrDefault(t => t.Name == trackName && t is T) as T;
        }

        /// <summary>
        /// 获取指定类型的第一个轨道
        /// </summary>
        public T? GetFirstTrack<T>() where T : class, ITrack
        {
            return _tracks.FirstOrDefault(t => t is T) as T;
        }

        /// <summary>
        /// 获取所有指定类型的轨道
        /// </summary>
        public IEnumerable<T> GetTracks<T>() where T : class, ITrack
        {
            return _tracks.Where(t => t is T).Cast<T>();
        }

        /// <summary>
        /// 获取所有轨道
        /// </summary>
        public IReadOnlyList<ITrack> GetAllTracks() => _tracks;

        /// <summary>
        /// 清空所有轨道
        /// </summary>
        public void ClearTracks()
        {
            _tracks.Clear();
            Duration = 0;
        }

        /// <summary>
        /// 获取轨道的当前值（在指定时间）
        /// </summary>
        public Dictionary<string, object> GetValues(double time)
        {
            var result = new Dictionary<string, object>();

            foreach (var track in _tracks)
            {
                object value = track switch
                {
                    ITrack<float> ft => ft.GetValue(time),
                    ITrack<Vector2> vt => vt.GetValue(time),
                    ITrack<Color> ct => ct.GetValue(time),
                    _ => null!
                };

                if (value != null)
                    result[track.Name] = value;
            }

            return result;
        }

        /// <summary>
        /// 获取轨道的当前值（泛型版本）
        /// </summary>
        public T? GetTrackValue<T>(string trackName, double time)
        {
            var track = _tracks.FirstOrDefault(t => t.Name == trackName);
            if (track is ITrack<T> typedTrack)
                return typedTrack.GetValue(time);
            return default;
        }

        /// <summary>
        /// 复制轨道组
        /// </summary>
        public TrackGroup Clone(string? newName = null)
        {
            var clone = new TrackGroup(newName ?? $"{Name}_Clone");
            clone.IsLooping = IsLooping;
            clone.Delay = Delay;

            // 复制轨道数据（简化版本，实际可能需要更复杂的深拷贝）
            foreach (var track in _tracks)
            {
                // 这里需要实现具体的轨道拷贝逻辑
                // 暂时使用原轨道引用
                clone.AddTrack(track);
            }

            return clone;
        }

        /// <summary>
        /// 合并另一个轨道组
        /// </summary>
        public void Merge(TrackGroup other)
        {
            foreach (var track in other.GetAllTracks())
            {
                AddTrack(track);
            }
        }

        /// <summary>
        /// 按时间排序轨道
        /// </summary>
        public void SortTracksByDuration()
        {
            _tracks.Sort((a, b) => b.Duration.CompareTo(a.Duration));
        }

        private void UpdateDuration()
        {
            Duration = _tracks.Count > 0 ? _tracks.Max(t => t.Duration) : 0;
        }

        public override string ToString() => $"TrackGroup: {Name} ({_tracks.Count} tracks, {Duration:F2}s)";
    }
}
