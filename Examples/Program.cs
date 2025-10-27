using System;
using System.Threading;
using UIAnimationRuntime.AI;
using UIAnimationRuntime.Animation;
using UIAnimationRuntime.Components;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Groups;
using UIAnimationRuntime.Runtime;

namespace UIAnimationRuntime.Examples
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== UI动画运行时示例 ===\n");

            // 示例1：创建简单的移动动画
            Console.WriteLine("示例1：创建移动动画");
            CreateMoveAnimation();
            Thread.Sleep(3000);

            // 示例2：创建淡入淡出动画
            Console.WriteLine("\n示例2：创建淡入淡出动画");
            CreateFadeAnimation();
            Thread.Sleep(3000);

            // 示例3：创建组合动画
            Console.WriteLine("\n示例3：创建组合动画");
            CreateCompositeAnimation();
            Thread.Sleep(3000);

            // 示例4：创建弹跳球动画
            Console.WriteLine("\n示例4：创建弹跳球动画");
            CreateBounceBallAnimation();
            Thread.Sleep(3000);

            // 示例5：创建序列动画
            Console.WriteLine("\n示例5：创建序列动画");
            CreateSequenceAnimation();
            Thread.Sleep(3000);

            // 示例6：创建波形动画
            Console.WriteLine("\n示例6：创建波形动画");
            CreateWaveAnimation();
            Thread.Sleep(3000);

            Console.WriteLine("\n所有示例演示完成！按任意键退出...");
            Console.ReadKey();
        }

        static void CreateMoveAnimation()
        {
            // 使用AI友好的API创建移动动画
            var animation = AnimationFactory.CreateMove(
                "SimpleMove",
                0, 0,
                100, 100,
                2.0,
                "EaseInOutQuad"
            );

            Console.WriteLine($"动画名称: {animation.Name}");
            Console.WriteLine($"持续时间: {animation.Duration:F2}秒");
            Console.WriteLine($"轨道组数量: {animation.GetTrackGroups().Count}");

            // 注册到动画引擎
            AnimationEngineInstance.Instance.RegisterAnimation(animation);
            Console.WriteLine("动画已注册到引擎");
        }

        static void CreateFadeAnimation()
        {
            var fadeIn = AnimationFactory.CreateFadeIn(
                "FadeIn",
                1.0,
                "EaseInSine"
            );

            var fadeOut = AnimationFactory.CreateFadeOut(
                "FadeOut",
                1.0,
                "EaseOutSine"
            );

            Console.WriteLine($"淡入动画: {fadeIn.Duration:F2}秒");
            Console.WriteLine($"淡出动画: {fadeOut.Duration:F2}秒");

            AnimationEngineInstance.Instance.RegisterAnimation(fadeIn);
            AnimationEngineInstance.Instance.RegisterAnimation(fadeOut);
        }

        static void CreateCompositeAnimation()
        {
            var animation = AnimationFactory.CreateComposite(
                "CompositeMoveScale",
                new System.Collections.Generic.Dictionary<string, object>
                {
                    { "Position", new Vector2(0, 0) },
                    { "Scale", new Vector2(1, 1) },
                    { "Rotation", 0f }
                },
                new System.Collections.Generic.Dictionary<string, object>
                {
                    { "Position", new Vector2(200, 150) },
                    { "Scale", new Vector2(1.5f, 1.5f) },
                    { "Rotation", 180f }
                },
                2.5,
                "EaseInOutCubic"
            );

            Console.WriteLine($"组合动画: {animation.Name}");
            Console.WriteLine($"持续时间: {animation.Duration:F2}秒");

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
        }

        static void CreateBounceBallAnimation()
        {
            var animation = AnimationFactory.CreateBounce(
                "BouncingBall",
                0, 100,
                150,
                3.0,
                4
            );

            Console.WriteLine($"弹跳动画: {animation.Name}");
            Console.WriteLine($"弹跳次数: 4");
            Console.WriteLine($"持续时间: {animation.Duration:F2}秒");

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
        }

        static void CreateSequenceAnimation()
        {
            // 使用组件创建序列动画
            var move1 = new PositionAnimation(
                new Vector2(0, 0),
                new Vector2(100, 0),
                1.0,
                Easing.EaseInOutQuad
            );

            var scale = new ScaleAnimation(
                new Vector2(1, 1),
                new Vector2(1.5f, 1.5f),
                1.0,
                Easing.EaseOutElastic
            );

            var fadeOut = new FadeAnimation(
                1.0f,
                0.0f,
                1.0,
                Easing.EaseOutSine
            );

            var sequence = CompositeAnimation.CreateSequence(
                "SequenceAnimation",
                move1, scale, fadeOut
            );

            var group = sequence.CreateTrackGroup();
            var animation = new AnimationSequence("Sequence");
            animation.AddTrackGroup(group);

            Console.WriteLine($"序列动画: {animation.Name}");
            Console.WriteLine($"持续时间: {animation.Duration:F2}秒");

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
        }

        static void CreateWaveAnimation()
        {
            var animation = AnimationFactory.CreateWave(
                "WaveScale",
                "Scale",
                0.5f,
                2.0,
                2.0f
            );

            Console.WriteLine($"波形动画: {animation.Name}");
            Console.WriteLine($"振幅: 0.5");
            Console.WriteLine($"频率: 2.0");
            Console.WriteLine($"持续时间: {animation.Duration:F2}秒");

            AnimationEngineInstance.Instance.RegisterAnimation(animation);
        }
    }
}
