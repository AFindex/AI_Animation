using System;
using System.Threading;
using UIAnimationRuntime.AI;
using UIAnimationRuntime.Runtime;

class InteractiveTest
{
    static void Main()
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║     UI动画运行时 - 交互式测试           ║");
        Console.WriteLine("╚════════════════════════════════════════╝\n");

        // 创建多种动画
        var animations = new (string name, string desc)[]
        {
            ("Move", "移动动画：从(0,0)到(100,100)"),
            ("FadeIn", "淡入动画：透明度从0到1"),
            ("Pulse", "脉冲动画：缩放从1到1.5再回到1"),
            ("Bounce", "弹跳动画：高度100，弹跳4次"),
            ("Wave", "波形动画：振幅0.5，频率2.0")
        };

        AnimationEngineInstance.Instance.RegisterAnimation(AnimationFactory.CreateMove("Move", 0, 0, 100, 100, 2.0, "EaseInOutQuad"));
        AnimationEngineInstance.Instance.RegisterAnimation(AnimationFactory.CreateFadeIn("FadeIn", 1.5, "EaseInSine"));
        AnimationEngineInstance.Instance.RegisterAnimation(AnimationFactory.CreatePulse("Pulse", 1.0f, 1.5f, 1.0));
        AnimationEngineInstance.Instance.RegisterAnimation(AnimationFactory.CreateBounce("Bounce", 0, 100, 100, 2.0, 4));
        AnimationEngineInstance.Instance.RegisterAnimation(AnimationFactory.CreateWave("Wave", "Scale", 0.5f, 2.0, 2.0f));

        while (true)
        {
            Console.WriteLine("\n可用的动画：");
            for (int i = 0; i < animations.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {animations[i].name} - {animations[i].desc}");
            }
            Console.WriteLine("  0. 退出\n");

            Console.Write("请选择要测试的动画 (0-5): ");
            var input = Console.ReadLine();

            if (input == "0" || input?.ToLower() == "q" || input?.ToLower() == "exit")
            {
                Console.WriteLine("\n再见！👋");
                break;
            }

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= animations.Length)
            {
                var animName = animations[choice - 1].name;
                Console.WriteLine($"\n▶ 播放动画: {animName}");
                Console.WriteLine("─".PadRight(50, '─'));

                var player = AnimationEngineInstance.Instance.Play(animName);
                var startTime = DateTime.Now;

                while (player.State == PlayState.Playing || player.State == PlayState.Paused)
                {
                    var elapsed = (DateTime.Now - startTime).TotalSeconds;
                    var progress = Math.Min(100, (elapsed / player.CurrentAnimation!.Duration) * 100);

                    // 绘制进度条
                    var barLength = 40;
                    var filled = (int)(barLength * progress / 100);
                    var bar = new string('█', filled).PadRight(barLength, '░');

                    Console.Write($"\r  [{bar}] {progress,5:F1}%  时间: {elapsed,5:F2}s/{player.CurrentAnimation.Duration:F2}s  状态: {player.State}");

                    Thread.Sleep(50);
                }

                Console.WriteLine("\n");
                Thread.Sleep(500);
            }
            else
            {
                Console.WriteLine("\n❌ 无效选择，请重试。");
            }
        }
    }
}
