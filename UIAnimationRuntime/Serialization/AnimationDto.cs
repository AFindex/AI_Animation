using System;
using System.Collections.Generic;

namespace UIAnimationRuntime.Serialization
{
    // DTOs for serialization
    public class AnimationSequenceDto
    {
        public string name { get; set; } = string.Empty;
        public bool isLooping { get; set; }
        public float playbackSpeed { get; set; } = 1.0f;
        public List<TrackGroupDto> groups { get; set; } = new();
    }

    public class TrackGroupDto
    {
        public string name { get; set; } = string.Empty;
        public double delay { get; set; }
        public bool isLooping { get; set; }
        public List<TrackDto> tracks { get; set; } = new();
    }

    public class TrackDto
    {
        public string type { get; set; } = string.Empty; // float | vector | color
        public string name { get; set; } = string.Empty;
        public object? defaultValue { get; set; }
        public List<KeyframeDto> keyframes { get; set; } = new();
    }

    public class KeyframeDto
    {
        public double time { get; set; }
        public object? value { get; set; }
        public string? easing { get; set; }
    }
}


