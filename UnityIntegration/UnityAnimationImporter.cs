using System;
using System.IO;
using UnityEngine;
using UIAnimationRuntime.Animation;
using UIAnimationRuntime.Groups;
using UIAnimationRuntime.Tracks;
using UIAnimationRuntime.AI;

namespace UIAnimationRuntime.Unity
{
    /// <summary>
    /// Unity动画导入器
    /// 可以在Unity编辑器中将动画数据导入到游戏中
    /// </summary>
    [Serializable]
    public class UnityAnimationData
    {
        public string name;
        public double duration;
        public string description;
        public TrackGroupData[] trackGroups;

        [Serializable]
        public class TrackGroupData
        {
            public string name;
            public double duration;
            public ITrackData[] tracks;

            [Serializable]
            public class ITrackData
            {
                public string name;
                public string type; // "float", "vector2", "color"
                public KeyframeData[] keyframes;
            }

            [Serializable]
            public class KeyframeData
            {
                public double time;
                public string value; // JSON格式的值
                public string easing;
            }
        }
    }

    /// <summary>
    /// 动画导入器静态方法
    /// </summary>
    public static class AnimationImporter
    {
        /// <summary>
        /// 从JSON文件导入动画
        /// </summary>
        public static AnimationSequence ImportFromJson(string jsonPath)
        {
            try
            {
                string json = File.ReadAllText(jsonPath);
                var data = JsonUtility.FromJson<UnityAnimationData>(json);

                var animation = new AnimationSequence(data.name);
                if (!string.IsNullOrEmpty(data.description))
                    animation.Description = data.description;

                foreach (var groupData in data.trackGroups)
                {
                    var group = new TrackGroup(groupData.name);

                    foreach (var trackData in groupData.tracks)
                    {
                        var track = CreateTrackFromData(trackData);
                        if (track != null)
                            group.AddTrack(track);
                    }

                    animation.AddTrackGroup(group);
                }

                return animation;
            }
            catch (Exception e)
            {
                Debug.LogError($"导入动画失败: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// 从文件导入并注册到动画引擎
        /// </summary>
        public static bool ImportAndRegister(string jsonPath)
        {
            var animation = ImportFromJson(jsonPath);
            if (animation != null)
            {
                AnimationEngineInstance.Instance.RegisterAnimation(animation);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 导出动画为JSON文件
        /// </summary>
        public static bool ExportToJson(AnimationSequence animation, string outputPath)
        {
            try
            {
                var data = ConvertToUnityData(animation);
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(outputPath, json);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"导出动画失败: {e.Message}");
                return false;
            }
        }

        private static ITrack CreateTrackFromData(UnityAnimationData.TrackGroupData.ITrackData trackData)
        {
            return trackData.type switch
            {
                "float" => CreateFloatTrack(trackData),
                "vector2" => CreateVectorTrack(trackData),
                "color" => CreateColorTrack(trackData),
                _ => null
            };
        }

        private static ITrack<float> CreateFloatTrack(UnityAnimationData.TrackGroupData.ITrackData trackData)
        {
            var track = new FloatTrack(trackData.name);
            foreach (var keyframeData in trackData.keyframes)
            {
                float value = float.Parse(keyframeData.value);
                EasingFunction? easing = string.IsNullOrEmpty(keyframeData.easing)
                    ? null
                    : GetEasingByName(keyframeData.easing);
                track.AddKeyframe(keyframeData.time, value, easing);
            }
            return track;
        }

        private static ITrack<Core.Vector2> CreateVectorTrack(UnityAnimationData.TrackGroupData.ITrackData trackData)
        {
            var track = new VectorTrack(trackData.name);
            foreach (var keyframeData in trackData.keyframes)
            {
                // 这里需要解析JSON格式的Vector2
                // 简化处理，实际可能需要更复杂的解析
                EasingFunction? easing = string.IsNullOrEmpty(keyframeData.easing)
                    ? null
                    : GetEasingByName(keyframeData.easing);
                // TODO: 解析Vector2值
                track.AddKeyframe(keyframeData.time, Core.Vector2.Zero, easing);
            }
            return track;
        }

        private static ITrack<Core.Color> CreateColorTrack(UnityAnimationData.TrackGroupData.ITrackData trackData)
        {
            var track = new ColorTrack(trackData.name);
            foreach (var keyframeData in trackData.keyframes)
            {
                // 这里需要解析JSON格式的Color
                EasingFunction? easing = string.IsNullOrEmpty(keyframeData.easing)
                    ? null
                    : GetEasingByName(keyframeData.easing);
                // TODO: 解析Color值
                track.AddKeyframe(keyframeData.time, Core.Color.White, easing);
            }
            return track;
        }

        private static EasingFunction GetEasingByName(string name)
        {
            return name.ToLower() switch
            {
                "linear" => Core.Easing.Linear,
                "easeinout" => Core.Easing.EaseInOutQuad,
                "easeoutelastic" => Core.Easing.EaseOutElastic,
                "easeoutbounce" => Core.Easing.EaseOutBounce,
                _ => Core.Easing.Linear
            };
        }

        private static UnityAnimationData ConvertToUnityData(AnimationSequence animation)
        {
            var data = new UnityAnimationData
            {
                name = animation.Name,
                duration = animation.Duration,
                description = animation.Description ?? "",
                trackGroups = new UnityAnimationData.TrackGroupData[animation.GetTrackGroups().Count]
            };

            int groupIndex = 0;
            foreach (var group in animation.GetTrackGroups())
            {
                var groupData = new UnityAnimationData.TrackGroupData
                {
                    name = group.Name,
                    duration = group.Duration,
                    tracks = new UnityAnimationData.TrackGroupData.ITrackData[group.GetAllTracks().Count]
                };

                int trackIndex = 0;
                foreach (var track in group.GetAllTracks())
                {
                    var trackData = new UnityAnimationData.TrackGroupData.ITrackData
                    {
                        name = track.Name,
                        type = GetTrackType(track),
                        keyframes = ConvertKeyframes(track)
                    };
                    groupData.tracks[trackIndex++] = trackData;
                }

                data.trackGroups[groupIndex++] = groupData;
            }

            return data;
        }

        private static string GetTrackType(ITrack track)
        {
            return track switch
            {
                ITrack<float> => "float",
                ITrack<Core.Vector2> => "vector2",
                ITrack<Core.Color> => "color",
                _ => "unknown"
            };
        }

        private static UnityAnimationData.TrackGroupData.ITrackData.KeyframeData[] ConvertKeyframes(ITrack track)
        {
            var keyframes = track.GetKeyframes();
            var result = new UnityAnimationData.TrackGroupData.ITrackData.KeyframeData[keyframes.Count];

            int index = 0;
            foreach (var keyframe in keyframes)
            {
                result[index++] = new UnityAnimationData.TrackGroupData.ITrackData.KeyframeData
                {
                    time = keyframe.Time,
                    value = ConvertKeyframeValue(keyframe),
                    easing = keyframe.Easing?.Method.Name ?? ""
                };
            }

            return result;
        }

        private static string ConvertKeyframeValue<T>(Keyframe<T> keyframe)
        {
            return keyframe.Value switch
            {
                float f => f.ToString(),
                Core.Vector2 v => JsonUtility.ToJson(v),
                Core.Color c => JsonUtility.ToJson(c),
                _ => ""
            };
        }
    }
}
