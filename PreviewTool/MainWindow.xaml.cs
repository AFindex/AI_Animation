using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using UIAnimationRuntime.AI;
using UIAnimationRuntime.Animation;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Runtime;

namespace UIAnimationRuntime.PreviewTool
{
    public partial class MainWindow : Window
    {
        private AnimationPlayer _player = new AnimationPlayer();
        private AnimationSequence? _currentAnimation;
        private readonly List<UIElement> _animatedElements = new();
        private readonly Dictionary<string, object> _elementStates = new();

        public MainWindow()
        {
            InitializeComponent();
            InitializePreview();
            _player.RegisterValueChangedHandler(ApplyAnimationValues);
        }

        private void InitializePreview()
        {
            // 创建预览对象
            var element = CreatePreviewElement();
            _animatedElements.Add(element);
            PreviewCanvas.Children.Add(element);

            // 初始化状态
            _elementStates["Position"] = new Vector2(400, 250);
            _elementStates["Scale"] = new Vector2(1, 1);
            _elementStates["Alpha"] = 1f;
            _elementStates["Rotation"] = 0f;
        }

        private UIElement CreatePreviewElement()
        {
            // 创建一个简单的矩形作为预览对象
            var rectangle = new Rectangle
            {
                Width = 100,
                Height = 100,
                Fill = Brushes.Blue,
                Stroke = Brushes.White,
                StrokeThickness = 2
            };

            Canvas.SetLeft(rectangle, 350);
            Canvas.SetTop(rectangle, 200);

            return rectangle;
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentAnimation != null)
            {
                _player.Play();
                PlayButton.IsEnabled = false;
                PauseButton.IsEnabled = true;
            }
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _player.Pause();
            PlayButton.IsEnabled = true;
            PauseButton.IsEnabled = false;
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _player.Stop();
            PlayButton.IsEnabled = true;
            PauseButton.IsEnabled = false;
            TimeSlider.Value = 0;
        }

        private void LoopCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (_player != null)
                _player.IsLooping = true;
        }

        private void LoopCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (_player != null)
                _player.IsLooping = false;
        }

        private void SpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_player != null)
            {
                _player.Speed = (float)e.NewValue;
                SpeedLabel.Text = $"{e.NewValue:F1}x";
            }
        }

        private void TimeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_player != null && _currentAnimation != null)
            {
                _player.Seek(e.NewValue);
                TimeLabel.Text = $"时间: {e.NewValue:F2}s";
            }
        }

        private void AnimationListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AnimationListBox.SelectedItem is string selectedName)
            {
                LoadAnimation(selectedName);
            }
        }

        private void LoadAnimation(string name)
        {
            var animation = AnimationEngineInstance.Instance.GetAnimation(name);
            if (animation != null)
            {
                _currentAnimation = animation;
                _player.Load(animation);

                AnimationNameLabel.Text = animation.Name;
                DurationLabel.Text = $"时长: {animation.Duration:F2}s";
                TimeSlider.Maximum = animation.Duration;
                TimeSlider.Value = 0;

                // 更新UI状态
                PlayButton.IsEnabled = true;
                PauseButton.IsEnabled = false;
            }
        }

        private void ApplyAnimationValues(Dictionary<string, Dictionary<string, object>> values)
        {
            Dispatcher.Invoke(() =>
            {
                foreach (var group in values)
                {
                    foreach (var property in group.Value)
                    {
                        _elementStates[property.Key] = property.Value;

                        // 应用到UI元素
                        switch (property.Key)
                        {
                            case "Position":
                                if (property.Value is Vector2 pos && _animatedElements[0] is Rectangle rect)
                                {
                                    Canvas.SetLeft(rect, pos.X - rect.Width / 2);
                                    Canvas.SetTop(rect, pos.Y - rect.Height / 2);
                                }
                                break;

                            case "Scale":
                                if (property.Value is Vector2 scale && _animatedElements[0] is Rectangle rect2)
                                {
                                    rect2.RenderTransform = new ScaleTransform(scale.X, scale.Y);
                                    rect2.RenderTransformOrigin = new Point(0.5, 0.5);
                                }
                                break;

                            case "Alpha":
                                if (property.Value is float alpha && _animatedElements[0] is Rectangle rect3)
                                {
                                    rect3.Opacity = alpha;
                                }
                                break;

                            case "Rotation":
                                if (property.Value is float rotation && _animatedElements[0] is Rectangle rect4)
                                {
                                    rect4.RenderTransform = new RotateTransform(rotation);
                                    rect4.RenderTransformOrigin = new Point(0.5, 0.5);
                                }
                                break;
                        }
                    }
                }
            });
        }

        private void CreateMoveButton_Click(object sender, RoutedEventArgs e)
        {
            var animation = AnimationFactory.CreateMove(
                "Move_Animation",
                100, 250,
                700, 250,
                2.0,
                "EaseInOutQuad"
            );

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
            AnimationListBox.Items.Add(animation.Name);
            LoadAnimation(animation.Name);
        }

        private void CreateFadeButton_Click(object sender, RoutedEventArgs e)
        {
            var animation = AnimationFactory.CreateFadeIn(
                "FadeIn_Animation",
                1.5,
                "EaseInSine"
            );

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
            AnimationListBox.Items.Add(animation.Name);
            LoadAnimation(animation.Name);
        }

        private void CreatePulseButton_Click(object sender, RoutedEventArgs e)
        {
            var animation = AnimationFactory.CreatePulse(
                "Pulse_Animation",
                1.0f,
                1.5f,
                1.0
            );

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
            AnimationListBox.Items.Add(animation.Name);
            LoadAnimation(animation.Name);
        }

        private void CreateBounceButton_Click(object sender, RoutedEventArgs e)
        {
            var animation = AnimationFactory.CreateBounce(
                "Bounce_Animation",
                100, 300,
                100,
                2.0,
                3
            );

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
            AnimationListBox.Items.Add(animation.Name);
            LoadAnimation(animation.Name);
        }

        private void CreateCompositeButton_Click(object sender, RoutedEventArgs e)
        {
            var animation = AnimationFactory.CreateComposite(
                "Composite_Animation",
                new Dictionary<string, object>
                {
                    { "Position", new Vector2(100, 250) },
                    { "Scale", new Vector2(1, 1) },
                    { "Alpha", 1f }
                },
                new Dictionary<string, object>
                {
                    { "Position", new Vector2(700, 250) },
                    { "Scale", new Vector2(1.5f, 1.5f) },
                    { "Alpha", 0.5f }
                },
                2.0,
                "EaseInOutQuad"
            );

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
            AnimationListBox.Items.Add(animation.Name);
            LoadAnimation(animation.Name);
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: 实现从文件加载动画的功能
            MessageBox.Show("加载动画功能待实现", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
