using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using UIAnimationRuntime.Animation;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Groups;
using UIAnimationRuntime.Tracks;

namespace UIAnimationRuntime.Serialization
{
    public static class AnimationSerializer
    {
        public static AnimationSequenceDto ToDto(AnimationSequence sequence)
        {
            var dto = new AnimationSequenceDto
            {
                name = sequence.Name,
                isLooping = sequence.IsLooping,
                playbackSpeed = sequence.PlaybackSpeed,
                groups = new List<TrackGroupDto>()
            };

            foreach (var group in sequence.GetTrackGroups())
            {
                var g = new TrackGroupDto
                {
                    name = group.Name,
                    delay = group.Delay,
                    isLooping = group.IsLooping,
                    tracks = new List<TrackDto>()
                };

                foreach (var track in group.GetAllTracks())
                {
                    var t = new TrackDto
                    {
                        name = track.Name
                    };

                    if (track is ITrack<float> ft)
                    {
                        t.type = "float";
                        t.defaultValue = ft.DefaultValue;
                        t.keyframes = new List<KeyframeDto>();
                        foreach (var kf in ft.GetKeyframes())
                        {
                            t.keyframes.Add(new KeyframeDto
                            {
                                time = kf.Time,
                                value = ft.GetValue(kf.Time),
                                easing = null // easing delegate cannot be mapped back reliably
                            });
                        }
                    }
                    else if (track is ITrack<Vector2> vt)
                    {
                        t.type = "vector";
                        t.defaultValue = new { x = vt.DefaultValue.X, y = vt.DefaultValue.Y };
                        t.keyframes = new List<KeyframeDto>();
                        foreach (var kf in vt.GetKeyframes())
                        {
                            var v = vt.GetValue(kf.Time);
                            t.keyframes.Add(new KeyframeDto
                            {
                                time = kf.Time,
                                value = new { x = v.X, y = v.Y },
                                easing = null
                            });
                        }
                    }
                    else if (track is ITrack<Color> ct)
                    {
                        t.type = "color";
                        t.defaultValue = new { r = ct.DefaultValue.R, g = ct.DefaultValue.G, b = ct.DefaultValue.B, a = ct.DefaultValue.A };
                        t.keyframes = new List<KeyframeDto>();
                        foreach (var kf in ct.GetKeyframes())
                        {
                            var c = ct.GetValue(kf.Time);
                            t.keyframes.Add(new KeyframeDto
                            {
                                time = kf.Time,
                                value = new { r = c.R, g = c.G, b = c.B, a = c.A },
                                easing = null
                            });
                        }
                    }

                    g.tracks.Add(t);
                }

                dto.groups.Add(g);
            }

            return dto;
        }

        public static AnimationSequence FromDto(AnimationSequenceDto dto)
        {
            var sequence = new AnimationSequence(dto.name)
            {
                IsLooping = dto.isLooping,
                PlaybackSpeed = dto.playbackSpeed
            };

            foreach (var g in dto.groups)
            {
                var group = new TrackGroup(g.name)
                {
                    Delay = g.delay,
                    IsLooping = g.isLooping
                };

                foreach (var t in g.tracks)
                {
                    switch (t.type)
                    {
                        case "float":
                            {
                                var def = Convert.ToSingle(t.defaultValue ?? 0);
                                var track = new FloatTrack(t.name, def);
                                foreach (var k in t.keyframes)
                                {
                                    var val = Convert.ToSingle(k.value ?? def);
                                    track.AddKeyframe(k.time, val, MapEasing(k.easing));
                                }
                                group.AddTrack(track);
                                break;
                            }
                        case "vector":
                            {
                                var dv = ReadVector(t.defaultValue);
                                var track = new VectorTrack(t.name, dv);
                                foreach (var k in t.keyframes)
                                {
                                    var val = ReadVector(k.value);
                                    track.AddKeyframe(k.time, val, MapEasing(k.easing));
                                }
                                group.AddTrack(track);
                                break;
                            }
                        case "color":
                            {
                                var dc = ReadColor(t.defaultValue);
                                var track = new ColorTrack(t.name, dc);
                                foreach (var k in t.keyframes)
                                {
                                    var val = ReadColor(k.value);
                                    track.AddKeyframe(k.time, val, MapEasing(k.easing));
                                }
                                group.AddTrack(track);
                                break;
                            }
                    }
                }

                sequence.AddTrackGroup(group);
            }

            return sequence;
        }

        public static string Serialize(AnimationSequence sequence, bool indented = true)
        {
            var dto = ToDto(sequence);
            var options = new JsonSerializerOptions
            {
                WriteIndented = indented,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            return JsonSerializer.Serialize(dto, options);
        }

        public static AnimationSequence Deserialize(string json)
        {
            var dto = JsonSerializer.Deserialize<AnimationSequenceDto>(json);
            if (dto == null) throw new InvalidOperationException("Invalid animation JSON");
            return FromDto(dto);
        }

        private static Vector2 ReadVector(object? value)
        {
            if (value == null) return default;
            // value expected as JsonElement with properties x,y or anonymous object
            if (value is JsonElement je)
            {
                var x = je.TryGetProperty("x", out var jx) ? (float)jx.GetDouble() : 0f;
                var y = je.TryGetProperty("y", out var jy) ? (float)jy.GetDouble() : 0f;
                return new Vector2(x, y);
            }
            var dict = value as IDictionary<string, object>;
            if (dict != null)
            {
                var dx = dict.ContainsKey("x") ? dict["x"] : 0;
                var dy = dict.ContainsKey("y") ? dict["y"] : 0;
                return new Vector2(Convert.ToSingle(dx), Convert.ToSingle(dy));
            }
            return default;
        }

        private static Color ReadColor(object? value)
        {
            if (value == null) return default;
            if (value is JsonElement je)
            {
                float r = je.TryGetProperty("r", out var jr) ? (float)jr.GetDouble() : 0f;
                float g = je.TryGetProperty("g", out var jg) ? (float)jg.GetDouble() : 0f;
                float b = je.TryGetProperty("b", out var jb) ? (float)jb.GetDouble() : 0f;
                float a = je.TryGetProperty("a", out var ja) ? (float)ja.GetDouble() : 1f;
                return Color.FromRGBA(r, g, b, a);
            }
            var dict = value as IDictionary<string, object>;
            if (dict != null)
            {
                var dr = dict.ContainsKey("r") ? dict["r"] : 0;
                var dg = dict.ContainsKey("g") ? dict["g"] : 0;
                var db = dict.ContainsKey("b") ? dict["b"] : 0;
                var da = dict.ContainsKey("a") ? dict["a"] : 1;
                return Color.FromRGBA(
                    Convert.ToSingle(dr),
                    Convert.ToSingle(dg),
                    Convert.ToSingle(db),
                    Convert.ToSingle(da)
                );
            }
            return default;
        }

        private static EasingFunction? MapEasing(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            switch (name.Trim().ToLower())
            {
                case "linear": return Easing.Linear;
                case "easeinquad": return Easing.EaseInQuad;
                case "easeoutquad": return Easing.EaseOutQuad;
                case "easeinoutquad": return Easing.EaseInOutQuad;
                case "easeinoutcubic": return Easing.EaseInOutCubic;
                case "easeoutsine": return Easing.EaseOutSine;
                case "easeinsine": return Easing.EaseInSine;
                case "easeinoutsine": return Easing.EaseInOutSine;
                case "easeoutelastic": return Easing.EaseOutElastic;
                case "easeinelastic": return Easing.EaseInElastic;
                case "easeoutbounce": return Easing.EaseOutBounce;
                case "easeinbounce": return Easing.EaseInBounce;
                case "easeinoutbounce": return Easing.EaseInOutBounce;
                default: return null;
            }
        }
    }
}


