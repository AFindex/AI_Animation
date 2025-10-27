using System;
using System.Collections.Generic;
using UIAnimationRuntime.Animation;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Runtime;

namespace PreviewTool.Web.Services
{
    public class PreviewService
    {
        private readonly AnimationPlayer _player = new();

        public AnimationSequence? CurrentAnimation { get; private set; }
        public PlayState State => _player.State;
        public double CurrentTime => _player.CurrentTime;
        public float Speed { get => _player.Speed; set { _player.Speed = value; OnStateChanged?.Invoke(); } }
        public bool IsLooping { get => _player.IsLooping; set { _player.IsLooping = value; OnStateChanged?.Invoke(); } }

        public Vector2 Position { get; private set; } = new(400, 250);
        public Vector2 Scale { get; private set; } = new(1, 1);
        public float Alpha { get; private set; } = 1f;
        public float Rotation { get; private set; } = 0f;

        public event Action? OnStateChanged;

        public PreviewService()
        {
            _player.RegisterValueChangedHandler(ApplyValues);
        }

        public void Load(AnimationSequence animation)
        {
            CurrentAnimation = animation;
            _player.Load(animation);
            OnStateChanged?.Invoke();
        }

        public void Play() { _player.Play(); OnStateChanged?.Invoke(); }
        public void Pause() { _player.Pause(); OnStateChanged?.Invoke(); }
        public void Stop() { _player.Stop(); OnStateChanged?.Invoke(); }
        public void Seek(double t) { _player.Seek(t); OnStateChanged?.Invoke(); }

        private void ApplyValues(Dictionary<string, Dictionary<string, object>> values)
        {
            foreach (var group in values)
            {
                foreach (var property in group.Value)
                {
                    switch (property.Key)
                    {
                        case "Position":
                            if (property.Value is Vector2 p) Position = p; break;
                        case "Scale":
                            if (property.Value is Vector2 s) Scale = s; break;
                        case "Alpha":
                            if (property.Value is float a) Alpha = a; break;
                        case "Rotation":
                            if (property.Value is float r) Rotation = r; break;
                    }
                }
            }
            OnStateChanged?.Invoke();
        }
    }
}


