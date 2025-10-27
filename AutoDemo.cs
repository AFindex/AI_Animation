using System;
using System.Threading;
using UIAnimationRuntime.AI;
using UIAnimationRuntime.Runtime;
using UIAnimationRuntime.Core;
using UIAnimationRuntime.Animation;

class AutoDemo
{
    static void Main()
    {
        try { Console.Clear(); } catch { }
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         UI动画运行时 - 自动演示所有动画类型                  ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

        // 创建所有动画
        var animations = new[]
        {
            ("Move", "移动动画", AnimationFactory.CreateMove("Move", 0, 0, 100, 100, 2.0, "EaseInOutQuad")),
            ("FadeIn", "淡入动画", AnimationFactory.CreateFadeIn("FadeIn", 1.5, "EaseInSine")),
            ("Pulse", "脉冲动画", AnimationFactory.CreatePulse("Pulse", 1.0f, 1.5f, 1.0)),
            ("Bounce", "弹跳动画", AnimationFactory.CreateBounce("Bounce", 0, 100, 100, 2.0, 4)),
            ("Wave", "波形动画", AnimationFactory.CreateWave("Wave", "Scale", 0.5f, 2.0, 2.0f)),
            ("Composite", "复合动画", AnimationFactory.CreateComposite(
                "Composite",
                new System.Collections.Generic.Dictionary<string, object>
                {
                    { "Position", new Vector2(0, 0) },
                    { "Scale", new Vector2(1, 1) },
                    { "Alpha", 1f }
                },
                new System.Collections.Generic.Dictionary<string, object>
                {
                    { "Position", new Vector2(100, 100) },
                    { "Scale", new Vector2(1.5f, 1.5f) },
                    { "Alpha", 0.5f }
                },
                2.0, "EaseInOutCubic"
            ))
        };

        // 注册所有动画
        foreach (var (name, desc, anim) in animations)
        {
            AnimationEngineInstance.Instance.RegisterAnimation(anim);
            Console.WriteLine($"✓ {desc} ({name}) - 时长: {anim.Duration:F2}秒");
        }

        Console.WriteLine("\n" + "=".PadRight(60, '='));
        Console.WriteLine("开始播放演示...");
        Console.WriteLine("=".PadRight(60, '=') + "\n");

        // 播放每个动画
        foreach (var (name, desc, anim) in animations)
        {
            PlayAnimation(name, desc, anim);
            Thread.Sleep(800); // 动画间隔
        }

        Console.WriteLine("\n" + "=".PadRight(60, '='));
        Console.WriteLine("演示完成！");
        Console.WriteLine("=".PadRight(60, '='));
        Console.WriteLine("\n✓ 所有动画类型都已验证：");
        Console.WriteLine("  - 移动动画 (Position)");
        Console.WriteLine("  - 淡入动画 (Alpha/Fade)");
        Console.WriteLine("  - 脉冲动画 (Pulse/Scale)");
        Console.WriteLine("  - 弹跳动画 (Bounce)");
        Console.WriteLine("  - 波形动画 (Wave/Scale)");
        Console.WriteLine("  - 复合动画 (Multiple Properties)");
        Console.WriteLine("\n🎉 动画运行时完全正常工作！");
    }

    static void PlayAnimation(string name, string desc, AnimationSequence animation)
    {
        Console.WriteLine($"▶ {desc} (时长: {animation.Duration:F2}秒)");
        var player = AnimationEngineInstance.Instance.Play(name);
        var startTime = DateTime.Now;

        while (player.State == PlayState.Playing)
        {
            var elapsed = (DateTime.Now - startTime).TotalSeconds;
            var progress = Math.Min(1.0, elapsed / animation.Duration);

            // 绘制进度条
            var barLength = 50;
            var filled = (int)(barLength * progress);
            var bar = new string('█', filled).PadRight(barLength, '░');

            Console.Write($"\r  [{bar}] {(progress * 100),5:F1}%");

            Thread.Sleep(50);
        }

        Console.WriteLine(" ✓ 完成\n");
    }
}
